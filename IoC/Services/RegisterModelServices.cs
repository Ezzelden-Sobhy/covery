
using Application.Helper;
using Application.NotificationHandler;
using Application.Service.Implementation;
using Application.Service.Implementation.Odoo;
using Application.Service.Interface;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.NotificationHandlerVM.User;
using Domain.Models.Sections;
using MediatR;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.Design;
using Application.Service.Implementation.Cache;
using Application.Service.Interface.Cache;
using Application.Service.Implementation.PaymentStrategy;
using Application.Service.Interface.PaymentStrategy;

namespace IoC.Services;

public class RegisterModelsServices
{

    public static void RegisterModelServices(IServiceCollection services)
    {
        services.AddScoped<IBlockService, BlockService>();
        services.AddScoped<IFeedbackService, FeedbackService>();
        services.AddScoped<IConfigurationService, ConfigurationService>();
        services.AddScoped<IApiClientService, ApiClientService>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ILogService, LogService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ICustomNotificationService, CustomNotificationService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IHomeBannerService, HomeBannerService>();
        services.AddScoped<IAboutUsService, AboutUsService>();
        services.AddScoped<IErrorService, ErrorService>();
        services.AddScoped<ILoginHistoryService, LoginHistoryService>();
        services.AddScoped<ILoginTrackService, LoginTrackService>();
        services.AddScoped<IErrorMessageService, ErrorMessageService>();
        services.AddScoped<ITaxCategoryService, TaxCategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductTipService, ProductTipService>();
        services.AddScoped<IProductTagService, ProductTagService>();
        services.AddScoped<IProductGalleryService, ProductGalleryService>();
        services.AddScoped<IRelatedProductService, RelatedProductService>();
        services.AddScoped<ISectionService, SectionService>();
        services.AddScoped<ISectionProductService, SectionProductService>();
        services.AddScoped<ISectionCategoryService, SectionCategoryService>();
        services.AddScoped<IProductReviewService, ProductReviewService>();
        services.AddScoped<IUserAddressService, UserAddressService>();
        services.AddScoped<IStateService, StateService>();
        services.AddScoped<ISubscriberService, SubscriberService>();
        services.AddScoped<IProductReviewTipService, ProductReviewTipService>();
        services.AddScoped<IReviewTipService, ReviewTipService>();
        services.AddScoped<IHomePageService, HomePageService>();
        services.AddScoped<IProductPageService, ProductPageService>();
        services.AddScoped<IUserFavoriteService, UserFavoriteService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IProductAttributeService, ProductAttributeService>();
        services.AddScoped<IPredefinedProductAttributeValueService, PredefinedProductAttributeValueService>();
        services.AddScoped<IProductAttributeMappingService, ProductAttributeMappingService>();
        services.AddScoped<IProductAttributeValueService, ProductAttributeValueService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<INationalityService, NationalityService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<ITipService, TipService>();
        services.AddScoped<ICouponCodeService, CouponCodeService>();
        services.AddScoped<ICouponProductService, CouponProductService>();
        services.AddScoped<ICouponCategoryService, CouponCategoryService>();
        services.AddScoped<IOdooService, OdooService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<IProductAttributeCombinationService, ProductAttributeCombinationService>();
        services.AddScoped<IWarehouseStockService, WarehouseStockService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOdooTransactionService, OdooTransactionService>();
        services.AddScoped<IReturnOrderService, ReturnOrderService>();
        services.AddScoped<ICacheService, MemoryCacheService>();
        services.AddScoped<IOTPService, OTPService>();
        services.AddScoped<IApplayFreeShippingService, ApplayFreeShippingService>();
        services.AddScoped<IGuestUserService, GuestUserService>();
        services.AddScoped<ISMSMisrService, SMSMisrServise>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IPaymobService, paymobService>();
        services.AddScoped<IPaymentStrategyFactory, PaymentStrategyFactory>();
        services.AddScoped<CashPaymentStrategy>();
        services.AddScoped<CreditCardPaymentStrategy>();
        services.AddScoped<MobileWalletPaymentStrategy>();
        services.AddScoped<VaLUPaymentStrategy>();
        services.AddScoped<ApplePayPaymentStrategy>();

        services.AddScoped<GetHeaders>();
        services.AddTransient<UnitOfWork>();








        services.AddScoped<INotificationHandler<LogAddViewModel>, Log_N>();



    }

}

