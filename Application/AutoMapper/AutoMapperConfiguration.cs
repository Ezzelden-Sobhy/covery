using Application.AutoMapper.Profiles.AboutUs;
using Application.AutoMapper.Profiles.Block;
using Application.AutoMapper.Profiles.Brand;
using Application.AutoMapper.Profiles.Cart;
using Application.AutoMapper.Profiles.City;
using Application.AutoMapper.Profiles.Configuration;
using Application.AutoMapper.Profiles.CouponCode;
using Application.AutoMapper.Profiles.Feedback;
using Application.AutoMapper.Profiles.HomeBanner;
using Application.AutoMapper.Profiles.Log;
using Application.AutoMapper.Profiles.Nationality;
using Application.AutoMapper.Profiles.Notifications;
using Application.AutoMapper.Profiles.Oddo;
using Application.AutoMapper.Profiles.Order;
using Application.AutoMapper.Profiles.Product;
using Application.AutoMapper.Profiles.Section;
using Application.AutoMapper.Profiles.SQS;
using Application.AutoMapper.Profiles.State;
using Application.AutoMapper.Profiles.Subscribe;
using Application.AutoMapper.Profiles.Tag;
using Application.AutoMapper.Profiles.Tax;
using Application.AutoMapper.Profiles.Tip;
using Application.AutoMapper.Profiles.User;
using Application.AutoMapper.Profiles.Warehouse;
using AutoMapper;

namespace Application.AutoMapper
{
    public class AutoMapperConfiguration
    {
        public static MapperConfiguration RegisterMapping()
        {
            return new MapperConfiguration(cfg =>
            {
                cfg.AllowNullCollections = true;

                cfg.AddProfile(new AutoMapperProfile());

                #region Product

                cfg.AddProfile(new ProductMapper());
                cfg.AddProfile(new PriceMapper());
                cfg.AddProfile(new InventoryMapper());
                cfg.AddProfile(new ProductCategoryMapper());
                cfg.AddProfile(new ProductTipMapper());
                cfg.AddProfile(new ProductReviewMapper());
                cfg.AddProfile(new RelatedProductsMapper());
                cfg.AddProfile(new ProductAttributeCombinationMapper());
                cfg.AddProfile(new RelatedProductMapper());

                #endregion

                #region Cart

                cfg.AddProfile(new CartMapper());

                #endregion

                #region Odoo

                cfg.AddProfile(new OdooAttributesMapper());
                cfg.AddProfile(new OdooProductMapper());
                cfg.AddProfile(new OdooCategoryMapper());
                cfg.AddProfile(new OdooShippingMethodMapper());
                cfg.AddProfile(new OdooTransactionMapper());

                #endregion

                #region Order

                cfg.AddProfile(new OrderMapper());
                cfg.AddProfile(new ReturnOrderMapper());

                #endregion

                #region Warehouse

                cfg.AddProfile(new WarehouseMapper());
                cfg.AddProfile(new WarehouseStockMapper());

                #endregion

                #region Tip

                cfg.AddProfile(new TipMapper());

                #endregion

                #region SQS

                cfg.AddProfile(new SQSMapper());

                #endregion

                #region Log

                cfg.AddProfile(new LogMapper());

                #endregion

                #region Feedback

                cfg.AddProfile(new FeedbackMapper());

                #endregion
                
                #region Brand

                cfg.AddProfile(new BrandMapper());

                #endregion
                
                #region Tag

                cfg.AddProfile(new TagMapper());

                #endregion
                
                #region Coupon

                cfg.AddProfile(new CouponMapper());

                #endregion
                
                #region AboutUs

                cfg.AddProfile(new AboutUsMapper());

                #endregion
                
                #region City

                cfg.AddProfile(new CityMapper());

                #endregion
                
                #region Subscribe

                cfg.AddProfile(new SubscribeMapper());

                #endregion
                
                #region Nationality

                cfg.AddProfile(new NationalityMapper());

                #endregion
                
                #region State

                cfg.AddProfile(new StateMapper());

                #endregion
                
                #region HomeBanner

                cfg.AddProfile(new HomeBannerMapper());

                #endregion
                
                #region Configuration

                cfg.AddProfile(new ConfigurationMapper());

                #endregion
                 
                #region Block

                cfg.AddProfile(new BlockMapper());

                #endregion
                
                #region Tax

                cfg.AddProfile(new TaxCategoryMapper());

                #endregion
                
                #region User

                cfg.AddProfile(new UserMapper());
                cfg.AddProfile(new RoleMapper());
                cfg.AddProfile(new UserAddressMapper());
                cfg.AddProfile(new LoginHistoryMapper());

                #endregion
                
                #region Notification

                cfg.AddProfile(new NotificationMapper());

                #endregion
                
                #region Section

                cfg.AddProfile(new SectionMapper());
                cfg.AddProfile(new SectionProductMapper());
                cfg.AddProfile(new SectionCategoryMapper());
                cfg.AddProfile(new ProductAttributeMapper());
                cfg.AddProfile(new ProductGalleryMapper());

                #endregion
                
                
            });
        }
    }
}