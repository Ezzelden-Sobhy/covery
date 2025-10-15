using Imageflow.Fluent;
using Imageflow.Server;
using IoC;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
     .AddJsonOptions(opts =>
     {
         opts.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
         opts.JsonSerializerOptions.PropertyNamingPolicy = null;
     });

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Covery V1", Version = "v1.0" });
    c.SwaggerDoc("v2", new OpenApiInfo { Title = "Covery V2", Version = "v2.0" });
    // Custom headers (api-key style, *without* scheme)
    foreach (var header in new[] { "language", "clientId", "clientToken", "ticketMXAccessToken" })
    {
        c.AddSecurityDefinition(header, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = header,
            In = ParameterLocation.Header
        });
    }

    // JWT bearer
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });

    // Apply requirements (you can combine them into one dictionary if you like)
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Id = "Bearer", Type = ReferenceType.SecurityScheme } }] =
            Array.Empty<string>()
    });
});


DependencyContainer.RegisterServices(builder.Services, builder.Environment, builder.Configuration);

builder.Services.Configure<ApiBehaviorOptions>(apiBehaviorOptions =>
{
    apiBehaviorOptions.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


if (builder.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Covery v1.0");
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "Covery v2.0");
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.UseClientSecurity();


app.MapControllers();

app.Run();