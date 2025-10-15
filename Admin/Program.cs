using System.Reflection;
using System.Text.Json.Serialization;
using System.Web;
using Imageflow.Fluent;
using Imageflow.Server;
using IoC;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);


DependencyContainer.RegisterServices(builder.Services, builder.Environment, builder.Configuration);

builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddCookieTempDataProvider()
    .AddXmlSerializerFormatters()
    .AddRazorRuntimeCompilation()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix,
        opts => { opts.ResourcesPath = ""; })
    .AddDataAnnotationsLocalization(options =>
    {
        //    options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource));
        options.DataAnnotationLocalizerProvider = (type, factory) =>
        {
            var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
            return factory.Create("SharedResource", assemblyName.Name);
        };

    });

builder.Services.Configure<CookieTempDataProviderOptions>(options =>
{
    options.Cookie.IsEssential = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{

    options.Cookie.HttpOnly = false;
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.SlidingExpiration = true;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.Events = new CookieAuthenticationEvents()
    {
        OnRedirectToLogin = async (ctx) =>
        {
            ctx.Response.Redirect("/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));

        },
        OnRedirectToAccessDenied = async (ctx) =>
        {
            ctx.Response.Redirect("/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
        }

    };

});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


DependencyContainer.RegisterConfigure(app, builder.Environment);


app.UseImageflow(new ImageflowMiddlewareOptions()
    .SetMapWebRoot(true)
    .SetAllowDiskCaching(true)
    .SetAllowCaching(true)
    .SetDefaultCacheControlString("public, max-age=2592000")
    .AddCommandDefault("down.filter", "mitchell")
    .AddCommandDefault("f.sharpen", "15")
    .AddCommandDefault("webp.quality", "100")
    .AddCommandDefault("jpg.quality", "100")
    .AddCommandDefault("jpeg.quality", "100")
    .AddCommandDefault("png.quality", "100")
    .AddCommandDefault("ignore_icc_errors", "true")
    .SetUsePresetsExclusively(false)
    .AddPreset(new PresetOptions("large", PresetPriority.DefaultValues)
        .SetCommand("width", "1024")
        .SetCommand("height", "1024")
        .SetCommand("mode", "max"))
    .SetJobSecurityOptions(new SecurityOptions()
        .SetMaxDecodeSize(new FrameSizeLimit(100000, 100000, 1000))
        .SetMaxFrameSize(new FrameSizeLimit(100000, 100000, 1000))
        .SetMaxEncodeSize(new FrameSizeLimit(100000, 100000, 1000)))
);
app.UseFileServer();
app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        const int durationInSeconds = 60 * 60 * 24 * 7;
        ctx.Context.Response.Headers[HeaderNames.CacheControl] =
            "public,max-age=" + durationInSeconds;
    }
});

if (!builder.Environment.IsDevelopment())
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @".well-known")),
        RequestPath = new PathString("/.well-known"),
        ServeUnknownFileTypes = true// serve extensionless file
    });
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GlobalAuthorizationMiddleware>();




app.MapControllerRoute(
    name: "PredefinedProductAttributeValues",
    pattern: "PredefinedProductAttributeValues/{action}/{productAttributeId}/{id?}",
    defaults: new { controller = "PredefinedProductAttributeValues", action = "Index" });

app.MapControllerRoute(
    name: "ProductAttributeCombination",
    pattern: "ProductAttributeCombination/{action}/{productId}/{id?}",
    defaults: new { controller = "ProductAttributeCombination", action = "Index" });

app.MapControllerRoute(
    name: "ProductAttributeMappings",
    pattern: "ProductAttributeMappings/{action}/{ProductId}/{id?}",
    defaults: new { controller = "ProductAttributeMappings", action = "Index" });

app.MapControllerRoute(
    name: "ProductAttributeValues",
    pattern: "ProductAttributeValues/{action}/{productAttributeMappingId}/{id?}",
    defaults: new { controller = "ProductAttributeValues", action = "Index" });

app.MapControllerRoute(
    name: "ProductTags",
    pattern: "ProductTags/{action}/{ProductId}/{id?}",
    defaults: new { controller = "ProductTags", action = "Index" });

app.MapControllerRoute(
    name: "ProductReviewTips",
    pattern: "ProductReviewTips/{action}/{ProductId}/{id?}",
    defaults: new { controller = "ProductReviewTips", action = "Index" });

app.MapControllerRoute(
    name: "UserAddresses",
    pattern: "UserAddresses/{action}/{userId}/{id?}",
    defaults: new { controller = "UserAddresses", action = "Index" });


app.MapControllerRoute(
    name: "ProductTips",
    pattern: "ProductTips/{action}/{ProductId}/{id?}",
    defaults: new { controller = "ProductTips", action = "Index" });

app.MapControllerRoute(
    name: "ProductGalleries",
    pattern: "ProductGalleries/{action}/{ProductId}/{id?}",
    defaults: new { controller = "ProductGalleries", action = "Index" });






app.MapControllerRoute(
    name: "Blocks",
    pattern: "Blocks/{action}/{blockType}/{id?}",
    defaults: new { controller = "Blocks", action = "Index" });

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" });


app.Run();