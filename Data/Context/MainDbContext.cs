using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Banner;
using Domain.Models.Base.Extentions;
using Domain.Models.Cart;
using Domain.Models.Category;
using Domain.Models.City;
using Domain.Models.Country;
using Domain.Models.Coupon;
using Domain.Models.Error;
using Domain.Models.Logins;
using Domain.Models.LoginsHistory;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.ShippingMethods;
using Domain.Models.OdooVM.Transaction;
using Domain.Models.Order;
using Domain.Models.Order.Return;
using Domain.Models.Paymob;
using Domain.Models.Product;
using Domain.Models.ProductAttributes;
using Domain.Models.Sections;
using Domain.Models.Warehouse;
using Domain.Models.Warehouses;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using System.Text.Json;

namespace Data.Context;

public class DbContext : IdentityDbContext<
    ApplicationUser, ApplicationRole, string,
    IdentityUserClaim<string>, ApplicationUserRole, IdentityUserLogin<string>,
    IdentityRoleClaim<string>, IdentityUserToken<string>>
{
    public DbContext()
    {

    }
    public DbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<ApiClient> ApiClient { get; set; }
    public DbSet<Configuration> Configuration { get; set; }
    public DbSet<ErrorMessage> ErrorMessages { get; set; }
    public DbSet<Banner> Banners { get; set; }
    public DbSet<Log> Log { get; set; }
    public DbSet<AboutUs> AboutUs { get; set; }
    public DbSet<SNSSubscription> SNSSubscription { get; set; }
    public DbSet<Block> Blocks { get; set; }
    public DbSet<HomeBanner> HomeBanners { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }
    public DbSet<UserDevice> UserDevice { get; set; }
    public DbSet<CustomNotification> CustomNotifications { get; set; }
    public DbSet<UserNotification> UserNotification { get; set; }
    public DbSet<UserOTP> UserOTPs { get; set; }
    public DbSet<City> City { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<Error> Error { get; set; }
    public DbSet<LoginHistory> LoginsHistory { get; set; }
    public DbSet<LoginTrack> LoginTrack { get; set; }
    public DbSet<ErrorMessage> ErrorMessage { get; set; }
    public DbSet<Brand>  Brands { get; set; }
    public DbSet<TaxCategory>   TaxCategories { get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<UserAddress>    UserAddresses { get; set; }
    public DbSet<State>   States { get; set; }
    public DbSet<Subscriber>    Subscribers { get; set; }
    public DbSet<ReviewTip>      ReviewTips { get; set; }
    public DbSet<UserFavorite>       UserFavorites { get; set; }


    // Sections
    public DbSet<Domain.Models.Sections.Section> Sections { get; set; }
    public DbSet<SectionProduct> SectionProduct { get; set; }
    public DbSet<SectionCategory> SectionCategories { get; set; }



    // Product
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductTip> ProductTips { get; set; }
    public DbSet<ProductTag> ProductTags { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<ProductGallery> ProductGalleries { get; set; }
    public DbSet<RelatedProducts> RelatedProducts { get; set; }
    public DbSet<ProductReview> ProductReviews { get; set; }
    public DbSet<ProductRating> ProductRating { get; set; }
    public DbSet<ProductReviewTip> ProductReviewTips { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Tip> Tips { get; set; }
    public DbSet<SQSNotification>  SQSNotifications { get; set; }



    //Attributes
    public DbSet<ProductAttribute>   ProductAttributes { get; set; }
    public DbSet<PredefinedProductAttributeValue>  PredefinedProductAttributeValues { get; set; }

    //ProductAttributes
    public DbSet<ProductAttributeMapping>  ProductAttributeMappings { get; set; }
    public DbSet<ProductAttributeValue>  ProductAttributeValues { get; set; }
    public DbSet<ProductAttributeCombination>   ProductAttributeCombinations { get; set; }
    public DbSet<ProductAttributeCombinationValue>   ProductAttributeCombinationValues { get; set; }



    // Cart
    public DbSet<Cart>   Carts { get; set; }
    public DbSet<CartItem>    CartItems { get; set; }
    public DbSet<CartItemAttribute>    CartItemAttributes { get; set; }



    // Coupon
    public DbSet<CouponCode>     CouponCodes { get; set; }
    public DbSet<CouponCodeWithCategory>      CouponCodeWithCategories { get; set; }
    public DbSet<CouponCodeWithProduct> CouponCodeWithProducts { get; set; }

    // WareHouse

    public DbSet<Warehouse>  Warehouses { get; set; }
    public DbSet<WarehouseStock> WarehouseStock { get; set; }
    public DbSet<WarehouseTransaction> WarehouseTransactions { get; set; }


    // Order

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderItemAttribute> OrderItemAttributes { get; set; }
    public DbSet<OrderTransaction> OrderTransactions { get; set; }
    public DbSet<ReturnOrder> ReturnOrder { get; set; }
    public DbSet<ReturnOrderItem> ReturnOrderItem { get; set; }

    public DbSet<PaymobCallback> PaymobCallbacks { get; set; }

    #region Odoo Entities

    public DbSet<OdooProductAttribute> OdooProductAttribute { get; set; }
    public DbSet<OdooProductAttributeValue> OdooProductAttributeValue { get; set; }

     public DbSet<OdooProduct> OdooProduct { get; set; }
    public DbSet<OdooProductVariant> OdooProductVariant { get; set; }
    public DbSet<OdooProductVariantLine> OdooProductVariantLine { get; set; }
   
    
    public DbSet<OdooCategory> OdooCategory { get; set; }
    public DbSet<OdooTransaction> OdooTransaction { get; set; }

    
    public DbSet<OdooShippingMethod> OdooShippingMethod { get; set; }

    

    #endregion








    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.UseIdentityColumns();


        foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            relationship.DeleteBehavior = DeleteBehavior.Restrict;

        #region Global Deleted Filter

        Expression<Func<IModifyable, bool>> predicate = e => !e.Deleted; //non deleted shall only be retrived
        foreach (var modelType in builder.Model.GetEntityTypes())
        {
            if (!typeof(IModifyable).IsAssignableFrom(modelType.ClrType)) // the entity doesn't interface from IModifyable thus shall not adhere to soft deleting
                continue;

            var parameter = Expression.Parameter(modelType.ClrType); //converts the model into a type parameter
            var replacedExpression = ReplacingExpressionVisitor.Replace(predicate.Parameters.First(), parameter, predicate.Body); // replaces the IModifyable with the model implementation
            var lambdaExpression = Expression.Lambda(replacedExpression, parameter); //used for constructing an expression tree when the delegate type isn't known at the runtime. 

            modelType.SetQueryFilter(lambdaExpression);
        }
        #endregion


        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.CreatedBy)// ApplicationUser has one CreatedBy
            .WithMany()// ApplicationUser.CreatedBy has one ApplicationUser
            .HasForeignKey(u => u.CreatedById)// FK property in ApplicationUser
            .IsRequired(false);// This relationship is optional

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.UpdatedBy)// ApplicationUser has one UpdatedBy
            .WithMany()// ApplicationUser.UpdatedBy has one ApplicationUser
            .HasForeignKey(u => u.UpdatedById)// FK property in ApplicationUser
            .IsRequired(false);// This relationship is optional

        builder.Entity<ApplicationUser>(b =>
        {
            // Each User can have many UserClaims
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();
        });

        builder.Entity<RelatedProducts>()
            .HasOne(rp => rp.ParentProduct)
            .WithMany(p => p.ParentProduct)
            .HasForeignKey(rp => rp.ParentProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RelatedProducts>()
                    .HasOne(rp => rp.RelatedProduct)
                    .WithMany(p => p.RelatedProduct)
                    .HasForeignKey(rp => rp.RelatedProductId)
                    .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<ApplicationRole>(b =>
        {
            // Each Role can have many entries in the UserRole join table
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();
        });

        builder.Entity<ApplicationUser>()
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.UserInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.LoginInfo);


        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.BankInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.MediaInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.OtherInfo);


        builder.Entity<Product>()
         .OwnsOne(a => a.ProductSEO);

         builder.Entity<Product>()
         .OwnsOne(a => a.Price);

            builder.Entity<Product>()
         .OwnsOne(a => a.Inventory);


        builder.Entity<Cart>().HasQueryFilter(c => !c.Deleted);
        builder.Entity<CartItem>().HasQueryFilter(ci => !ci.Deleted);
        builder.Entity<CartItemAttribute>().HasQueryFilter(cia => !cia.Deleted);

        builder.Entity<PaymobCallback>()
           .Property(e => e.obj)
           .HasColumnType("jsonb") // This attribute is specific for PostgreSQL. For other databases, use appropriate type mapping.
            .HasConversion(
                v => JsonSerializer.Serialize(v, new JsonSerializerOptions { IgnoreNullValues = true }), // Example of specifying JsonSerializerOptions
            v => JsonSerializer.Deserialize<Obj>(v, new JsonSerializerOptions { IgnoreNullValues = true })!
            );

        builder.Entity<PaymobCallback>()
       .Property(e => e.issuer_bank)
       .HasColumnType("jsonb") // This attribute is specific for PostgreSQL. For other databases, use appropriate type mapping.
        .HasConversion(
            v => JsonSerializer.Serialize(v, new JsonSerializerOptions { IgnoreNullValues = true }), // Example of specifying JsonSerializerOptions
        v => JsonSerializer.Deserialize<object>(v, new JsonSerializerOptions { IgnoreNullValues = true })!
        );
    }

}

public class WriteDbContext : DbContext
{
    public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
    {

    }
    public WriteDbContext()
    {

    }
}
public class ReadDBContext : DbContext
{
    public ReadDBContext()
    {

    }
    public ReadDBContext(DbContextOptions<ReadDBContext> options) : base(options)
    {

    }
    [Obsolete("This context is read-only", true)]
    public new int SaveChanges()
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new int SaveChanges(bool acceptAll)
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new Task<int> SaveChangesAsync(CancellationToken token = default)
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new Task<int> SaveChangesAsync(bool acceptAll, CancellationToken token = default)
    {
        throw new InvalidOperationException("This context is read-only.");
    }
}
