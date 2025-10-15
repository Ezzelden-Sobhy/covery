using Data.Context;
using Data.IRepository.Base;
using Data.Repository.Base;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Banner;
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
using Domain.Models.Product;
using Domain.Models.ProductAttributes;
using Domain.Models.Sections;
using Domain.Models.Warehouse;
using Domain.Models.Warehouses;


namespace Data.UnitOfWork
{
    public sealed class UnitOfWork : UnitOfWorkBase
    {
        private readonly ReadDBContext _readCtx;

        //private readonly ICacheInterface cache;
        private readonly WriteDbContext _writeCtx;

        public UnitOfWork(WriteDbContext writeCtx, ReadDBContext readCtx) : base(writeCtx)
        {
            _writeCtx = writeCtx;
            _readCtx = readCtx;
        }

        #region Block

        private IRepositoryBase<Block, int> _blockRepository;

        public IRepositoryBase<Block, int> BlockRepository
        {
            get
            {
                if (_blockRepository == null)
                    _blockRepository = new RepositoryBase<Block, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _blockRepository;
            }
        }

        #endregion

        #region Feedback

        private IRepositoryBase<Feedback, int> _feedbackRepository;

        public IRepositoryBase<Feedback, int> FeedbackRepository
        {
            get
            {
                if (_feedbackRepository == null)
                    _feedbackRepository = new RepositoryBase<Feedback, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _feedbackRepository;
            }
        }

        #endregion

        #region Configuration

        private IRepositoryBase<Configuration, int> _configurationRepository;

        public IRepositoryBase<Configuration, int> ConfigurationRepository
        {
            get
            {
                if (_configurationRepository == null)
                    _configurationRepository =
                        new RepositoryBase<Configuration, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _configurationRepository;
            }
        }

        #endregion

        #region ApiClient

        private IRepositoryBase<ApiClient, int> _apiClientRepository;

        public IRepositoryBase<ApiClient, int> ApiClientRepository
        {
            get
            {
                if (_apiClientRepository == null)
                    _apiClientRepository = new RepositoryBase<ApiClient, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _apiClientRepository;
            }
        }

        #endregion

        #region City

        private IRepositoryBase<City, int> _cityRepository;

        public IRepositoryBase<City, int> CityRepository
        {
            get
            {
                if (_cityRepository == null)
                    _cityRepository = new RepositoryBase<City, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _cityRepository;
            }
        }

        #endregion


        #region ProductAttributeCombination

        private IRepositoryBase<ProductAttributeCombination, int> _ProductAttributeCombinationRepository;

        public IRepositoryBase<ProductAttributeCombination, int> ProductAttributeCombinationRepository
        {
            get
            {
                if (_ProductAttributeCombinationRepository == null)
                    _ProductAttributeCombinationRepository =
                        new RepositoryBase<ProductAttributeCombination, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductAttributeCombinationRepository;
            }
        }


        private IRepositoryBase<ProductAttributeCombinationValue, int> _ProductAttributeCombinationValueRepository;

        public IRepositoryBase<ProductAttributeCombinationValue, int> ProductAttributeCombinationValueRepository
        {
            get
            {
                if (_ProductAttributeCombinationValueRepository == null)
                    _ProductAttributeCombinationValueRepository =
                        new RepositoryBase<ProductAttributeCombinationValue, int>(writeCtx: _writeCtx,
                            readCtx: _readCtx);
                return _ProductAttributeCombinationValueRepository;
            }
        }

        #endregion


        #region Nationality

        private IRepositoryBase<Nationality, int> _NationalityRepository;

        public IRepositoryBase<Nationality, int> NationalityRepository
        {
            get
            {
                if (_NationalityRepository == null)
                    _NationalityRepository =
                        new RepositoryBase<Nationality, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _NationalityRepository;
            }
        }

        #endregion


        #region State

        private IRepositoryBase<State, int> _stateRepository;

        public IRepositoryBase<State, int> StateRepository
        {
            get
            {
                if (_stateRepository == null)
                    _stateRepository = new RepositoryBase<State, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _stateRepository;
            }
        }

        #endregion

        #region Banner

        private IRepositoryBase<Banner, int> _bannerRepository;

        public IRepositoryBase<Banner, int> BannerRepository
        {
            get
            {
                if (_bannerRepository == null)
                    _bannerRepository = new RepositoryBase<Banner, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _bannerRepository;
            }
        }

        #endregion


        #region User Address

        private IRepositoryBase<UserAddress, int> _UserAddressRepository;

        public IRepositoryBase<UserAddress, int> UserAddressRepository
        {
            get
            {
                if (_UserAddressRepository == null)
                    _UserAddressRepository =
                        new RepositoryBase<UserAddress, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _UserAddressRepository;
            }
        }

        #endregion

        #region Custom Notification

        private IRepositoryBase<CustomNotification, int> _customNotificationRepository;

        public IRepositoryBase<CustomNotification, int> CustomNotificationRepository
        {
            get
            {
                if (_customNotificationRepository == null)
                    _customNotificationRepository =
                        new RepositoryBase<CustomNotification, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _customNotificationRepository;
            }
        }

        #endregion


        #region Brand

        private IRepositoryBase<Brand, int> _brandRepository;

        public IRepositoryBase<Brand, int> BrandRepository
        {
            get
            {
                if (_brandRepository == null)
                    _brandRepository = new RepositoryBase<Brand, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _brandRepository;
            }
        }

        #endregion


        #region Tag

        private IRepositoryBase<Tag, int> _TagRepository;

        public IRepositoryBase<Tag, int> TagRepository
        {
            get
            {
                if (_TagRepository == null)
                    _TagRepository = new RepositoryBase<Tag, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _TagRepository;
            }
        }

        #endregion


        #region Custom Notification

        private IRepositoryBase<UserNotification, int> _userNotificationRepository;

        public IRepositoryBase<UserNotification, int> UserNotificationRepository
        {
            get
            {
                if (_userNotificationRepository == null)
                    _userNotificationRepository =
                        new RepositoryBase<UserNotification, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _userNotificationRepository;
            }
        }

        #endregion


        #region Product

        private IRepositoryBase<Product, int> _productRepository;

        public IRepositoryBase<Product, int> ProductRepository
        {
            get
            {
                if (_productRepository == null)
                    _productRepository = new RepositoryBase<Product, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productRepository;
            }
        }

        #endregion


        #region Cart

        private IRepositoryBase<Cart, int> _CartRepository;

        public IRepositoryBase<Cart, int> CartRepository
        {
            get
            {
                if (_CartRepository == null)
                    _CartRepository = new RepositoryBase<Cart, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CartRepository;
            }
        }


        private IRepositoryBase<CartItem, int> _CartItemRepository;

        public IRepositoryBase<CartItem, int> CartItemRepository
        {
            get
            {
                if (_CartItemRepository == null)
                    _CartItemRepository = new RepositoryBase<CartItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CartItemRepository;
            }
        }

        private IRepositoryBase<CartItemAttribute, int> _CartItemAttributeRepository;

        public IRepositoryBase<CartItemAttribute, int> CartItemAttributeRepository
        {
            get
            {
                if (_CartItemAttributeRepository == null)
                    _CartItemAttributeRepository =
                        new RepositoryBase<CartItemAttribute, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CartItemAttributeRepository;
            }
        }

        #endregion


        #region Product Reviews

        private IRepositoryBase<ProductReview, int> _productReviewRepository;

        public IRepositoryBase<ProductReview, int> ProductReviewRepository
        {
            get
            {
                if (_productReviewRepository == null)
                    _productReviewRepository =
                        new RepositoryBase<ProductReview, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productReviewRepository;
            }
        }

        #endregion


        #region Product Rating

        private IRepositoryBase<ProductRating, int> _productRatingRepository;

        public IRepositoryBase<ProductRating, int> ProductRatingRepository
        {
            get
            {
                if (_productRatingRepository == null)
                    _productRatingRepository =
                        new RepositoryBase<ProductRating, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productRatingRepository;
            }
        }

        #endregion


        #region Product Tag

        private IRepositoryBase<ProductTag, int> _ProductTagRepository;

        public IRepositoryBase<ProductTag, int> ProductTagRepository
        {
            get
            {
                if (_ProductTagRepository == null)
                    _ProductTagRepository = new RepositoryBase<ProductTag, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductTagRepository;
            }
        }

        #endregion


        #region Product Tip

        private IRepositoryBase<ProductTip, int> _ProductTipRepository;

        public IRepositoryBase<ProductTip, int> ProductTipRepository
        {
            get
            {
                if (_ProductTipRepository == null)
                    _ProductTipRepository = new RepositoryBase<ProductTip, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductTipRepository;
            }
        }

        #endregion

        #region Tip

        private IRepositoryBase<Tip, int> _TipRepository;

        public IRepositoryBase<Tip, int> TipRepository
        {
            get
            {
                if (_TipRepository == null)
                    _TipRepository = new RepositoryBase<Tip, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _TipRepository;
            }
        }

        #endregion


        #region User Favorite

        private IRepositoryBase<UserFavorite, int> _UserFavoriteRepository;

        public IRepositoryBase<UserFavorite, int> UserFavoriteRepository
        {
            get
            {
                if (_UserFavoriteRepository == null)
                    _UserFavoriteRepository =
                        new RepositoryBase<UserFavorite, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _UserFavoriteRepository;
            }
        }

        #endregion

        #region Review Tips

        private IRepositoryBase<ReviewTip, int> _reviewTipRepository;

        public IRepositoryBase<ReviewTip, int> ReviewTipRepository
        {
            get
            {
                if (_reviewTipRepository == null)
                    _reviewTipRepository = new RepositoryBase<ReviewTip, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _reviewTipRepository;
            }
        }

        #endregion


        #region Product Review Tips

        private IRepositoryBase<ProductReviewTip, int> _ProductReviewTippRepository;

        public IRepositoryBase<ProductReviewTip, int> ProductReviewTipRepository
        {
            get
            {
                if (_ProductReviewTippRepository == null)
                    _ProductReviewTippRepository =
                        new RepositoryBase<ProductReviewTip, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductReviewTippRepository;
            }
        }

        #endregion


        #region ProductCategories

        private IRepositoryBase<ProductCategory, int> _ProductCategoryRepository;

        public IRepositoryBase<ProductCategory, int> ProductCategoryRepository
        {
            get
            {
                if (_ProductCategoryRepository == null)
                    _ProductCategoryRepository =
                        new RepositoryBase<ProductCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductCategoryRepository;
            }
        }

        #endregion


        #region Product Gallery

        private IRepositoryBase<ProductGallery, int> _ProductGalleryRepository;

        public IRepositoryBase<ProductGallery, int> ProductGalleryRepository
        {
            get
            {
                if (_ProductGalleryRepository == null)
                    _ProductGalleryRepository =
                        new RepositoryBase<ProductGallery, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductGalleryRepository;
            }
        }

        #endregion


        #region Log

        private IRepositoryBase<Log, int> _logRepository;

        public IRepositoryBase<Log, int> LogRepository
        {
            get
            {
                if (_logRepository == null)
                    _logRepository = new RepositoryBase<Log, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _logRepository;
            }
        }

        #endregion


        #region Log

        private IRepositoryBase<SQSNotification, int> _SQSNotificationRepository;

        public IRepositoryBase<SQSNotification, int> SQSNotificationRepository
        {
            get
            {
                if (_SQSNotificationRepository == null)
                    _SQSNotificationRepository =
                        new RepositoryBase<SQSNotification, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _SQSNotificationRepository;
            }
        }

        #endregion


        #region Related Product

        private IRepositoryBase<RelatedProducts, int> _RelatedProductRepository;

        public IRepositoryBase<RelatedProducts, int> RelatedProductRepository
        {
            get
            {
                if (_RelatedProductRepository == null)
                    _RelatedProductRepository =
                        new RepositoryBase<RelatedProducts, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _RelatedProductRepository;
            }
        }

        #endregion


        #region Section Product

        private IRepositoryBase<SectionProduct, int> _SectionProductRepository;

        public IRepositoryBase<SectionProduct, int> SectionProductRepository
        {
            get
            {
                if (_SectionProductRepository == null)
                    _SectionProductRepository =
                        new RepositoryBase<SectionProduct, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _SectionProductRepository;
            }
        }

        #endregion

        #region Section Category

        private IRepositoryBase<SectionCategory, int> _SectionCategoryRepository;

        public IRepositoryBase<SectionCategory, int> SectionCategoryRepository
        {
            get
            {
                if (_SectionCategoryRepository == null)
                    _SectionCategoryRepository =
                        new RepositoryBase<SectionCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _SectionCategoryRepository;
            }
        }

        #endregion


        #region Country

        private IRepositoryBase<Country, int> _countryRepository;

        public IRepositoryBase<Country, int> CountryRepository
        {
            get
            {
                if (_countryRepository == null)
                    _countryRepository = new RepositoryBase<Country, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _countryRepository;
            }
        }


        private IRepositoryBase<AboutUs, int> _AboutUsRepository;

        public IRepositoryBase<AboutUs, int> AboutUsRepository
        {
            get
            {
                if (_AboutUsRepository == null)
                    _AboutUsRepository = new RepositoryBase<AboutUs, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _AboutUsRepository;
            }
        }

        #endregion

        #region Subscriber

        private IRepositoryBase<Subscriber, int> _subscriberRepository;

        public IRepositoryBase<Subscriber, int> SubscriberRepository
        {
            get
            {
                if (_subscriberRepository == null)
                    _subscriberRepository = new RepositoryBase<Subscriber, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _subscriberRepository;
            }
        }

        #endregion

        #region Category

        private IRepositoryBase<Category, int> _categoryRepository;

        public IRepositoryBase<Category, int> CategoryRepository
        {
            get
            {
                if (_categoryRepository == null)
                    _categoryRepository = new RepositoryBase<Category, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _categoryRepository;
            }
        }

        #endregion


        #region CouponCode

        private IRepositoryBase<CouponCode, int> _CouponCodeRepository;

        public IRepositoryBase<CouponCode, int> CouponCodeRepository
        {
            get
            {
                if (_CouponCodeRepository == null)
                    _CouponCodeRepository = new RepositoryBase<CouponCode, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CouponCodeRepository;
            }
        }


        private IRepositoryBase<CouponCodeWithCategory, int> _CouponCodeWithCategoryRepository;

        public IRepositoryBase<CouponCodeWithCategory, int> CouponCodeWithCategoryRepository
        {
            get
            {
                if (_CouponCodeWithCategoryRepository == null)
                    _CouponCodeWithCategoryRepository =
                        new RepositoryBase<CouponCodeWithCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CouponCodeWithCategoryRepository;
            }
        }


        private IRepositoryBase<CouponCodeWithProduct, int> _CouponCodeWithProductRepository;

        public IRepositoryBase<CouponCodeWithProduct, int> CouponCodeWithProductRepository
        {
            get
            {
                if (_CouponCodeWithProductRepository == null)
                    _CouponCodeWithProductRepository =
                        new RepositoryBase<CouponCodeWithProduct, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _CouponCodeWithProductRepository;
            }
        }

        #endregion


        #region Warehouse

        private IRepositoryBase<Warehouse, int> _WarehouseRepository;

        public IRepositoryBase<Warehouse, int> WarehouseyRepository
        {
            get
            {
                if (_WarehouseRepository == null)
                    _WarehouseRepository = new RepositoryBase<Warehouse, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseRepository;
            }
        }

        private IRepositoryBase<WarehouseStock, int> _WarehouseStockRepository;

        public IRepositoryBase<WarehouseStock, int> WarehouseStockRepository
        {
            get
            {
                if (_WarehouseStockRepository == null)
                    _WarehouseStockRepository =
                        new RepositoryBase<WarehouseStock, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseStockRepository;
            }
        }


        private IRepositoryBase<WarehouseTransaction, int> _WarehouseTransactionRepository;

        public IRepositoryBase<WarehouseTransaction, int> WarehouseTransactionRepository
        {
            get
            {
                if (_WarehouseTransactionRepository == null)
                    _WarehouseTransactionRepository =
                        new RepositoryBase<WarehouseTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseTransactionRepository;
            }
        }

        #endregion


        #region Order

        private IRepositoryBase<Order, int> _OrderRepository;

        public IRepositoryBase<Order, int> OrderRepository
        {
            get
            {
                if (_OrderRepository == null)
                    _OrderRepository = new RepositoryBase<Order, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _OrderRepository;
            }
        }

        
        private IRepositoryBase<OrderItem, int> _OrderItemRepository;

        public IRepositoryBase<OrderItem, int> OrderItemRepository
        {
            get
            {
                if (_OrderItemRepository == null)
                    _OrderItemRepository = new RepositoryBase<OrderItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _OrderItemRepository;
            }
        }


        private IRepositoryBase<OrderTransaction, int> _OrderTransactionRepository;

        public IRepositoryBase<OrderTransaction, int> OrderTransactionRepository
        {
            get
            {
                if (_OrderTransactionRepository == null)
                    _OrderTransactionRepository =
                        new RepositoryBase<OrderTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _OrderTransactionRepository;
            }
        }


        private IRepositoryBase<ReturnOrder, int> _returnOrderRepository;

        public IRepositoryBase<ReturnOrder, int> ReturnOrderRepository
        {
            get
            {
                if (_returnOrderRepository == null)
                    _returnOrderRepository =
                        new RepositoryBase<ReturnOrder, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _returnOrderRepository;
            }
        }


        private IRepositoryBase<ReturnOrderItem, int> _returnOrderItemRepository;

        public IRepositoryBase<ReturnOrderItem, int> ReturnOrderItemRepository
        {
            get
            {
                if (_returnOrderItemRepository == null)
                    _returnOrderItemRepository =
                        new RepositoryBase<ReturnOrderItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _returnOrderItemRepository;
            }
        }

        #endregion

      


        #region Section

        private IRepositoryBase<Domain.Models.Sections.Section, int> _SectionRepository;

        public IRepositoryBase<Domain.Models.Sections.Section, int> SectionRepository
        {
            get
            {
                if (_SectionRepository == null)
                    _SectionRepository =
                        new RepositoryBase<Domain.Models.Sections.Section, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _SectionRepository;
            }
        }

        #endregion

        #region TaxCategory

        private IRepositoryBase<TaxCategory, int> _taxCategoryRepository;

        public IRepositoryBase<TaxCategory, int> TaxCategoryRepository
        {
            get
            {
                if (_taxCategoryRepository == null)
                    _taxCategoryRepository =
                        new RepositoryBase<TaxCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _taxCategoryRepository;
            }
        }

        #endregion


        #region Product Attribute

        private IRepositoryBase<ProductAttribute, int> _ProductAttributeRepository;

        public IRepositoryBase<ProductAttribute, int> ProductAttributeRepository
        {
            get
            {
                if (_ProductAttributeRepository == null)
                    _ProductAttributeRepository =
                        new RepositoryBase<ProductAttribute, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductAttributeRepository;
            }
        }


        private IRepositoryBase<PredefinedProductAttributeValue, int> _PredefinedProductAttributeValueRepository;

        public IRepositoryBase<PredefinedProductAttributeValue, int> PredefinedProductAttributeValueRepository
        {
            get
            {
                if (_PredefinedProductAttributeValueRepository == null)
                    _PredefinedProductAttributeValueRepository =
                        new RepositoryBase<PredefinedProductAttributeValue, int>(writeCtx: _writeCtx,
                            readCtx: _readCtx);
                return _PredefinedProductAttributeValueRepository;
            }
        }


        private IRepositoryBase<ProductAttributeMapping, int> _ProductAttributeMappingRepository;

        public IRepositoryBase<ProductAttributeMapping, int> ProductAttributeMappingRepository
        {
            get
            {
                if (_ProductAttributeMappingRepository == null)
                    _ProductAttributeMappingRepository =
                        new RepositoryBase<ProductAttributeMapping, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductAttributeMappingRepository;
            }
        }


        private IRepositoryBase<ProductAttributeValue, int> _ProductAttributeValueRepository;

        public IRepositoryBase<ProductAttributeValue, int> ProductAttributeValueRepository
        {
            get
            {
                if (_ProductAttributeValueRepository == null)
                    _ProductAttributeValueRepository =
                        new RepositoryBase<ProductAttributeValue, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _ProductAttributeValueRepository;
            }
        }

        #endregion


        #region Error

        private IRepositoryBase<Error, int> _errorRepository;

        public IRepositoryBase<Error, int> ErrorRepository
        {
            get
            {
                if (_errorRepository == null)
                    _errorRepository = new RepositoryBase<Error, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _errorRepository;
            }
        }

        #endregion


        #region LoginHistory

        private IRepositoryBase<LoginHistory, int> _loginHistory;

        public IRepositoryBase<LoginHistory, int> LoginHistory
        {
            get
            {
                if (_loginHistory == null)
                    _loginHistory = new RepositoryBase<LoginHistory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _loginHistory;
            }
        }

        #endregion

        #region LoginTracks

        private IRepositoryBase<LoginTrack, int> _logintrack;

        public IRepositoryBase<LoginTrack, int> LoginTracks
        {
            get
            {
                if (_logintrack == null)
                    _logintrack = new RepositoryBase<LoginTrack, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _logintrack;
            }
        }

        #endregion


        #region OdooAttribute

        private IRepositoryBase<OdooProductAttribute, int> _odooAttributeRepository;

        public IRepositoryBase<OdooProductAttribute, int> OdooAttributeRepository
        {
            get
            {
                if (_odooAttributeRepository == null)
                    _odooAttributeRepository =
                        new RepositoryBase<OdooProductAttribute, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooAttributeRepository;
            }
        }


        private IRepositoryBase<OdooProductAttributeValue, int> _odooAttributeValueRepository;

        public IRepositoryBase<OdooProductAttributeValue, int> OdooAttributeValueRepository
        {
            get
            {
                if (_odooAttributeValueRepository == null)
                    _odooAttributeValueRepository =
                        new RepositoryBase<OdooProductAttributeValue, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooAttributeValueRepository;
            }
        }


        private IRepositoryBase<OdooProduct, int> _odooProductRepository;

        public IRepositoryBase<OdooProduct, int> OdooProductRepository
        {
            get
            {
                if (_odooProductRepository == null)
                    _odooProductRepository =
                        new RepositoryBase<OdooProduct, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooProductRepository;
            }
        }


        private IRepositoryBase<OdooProductVariant, int> _odooProductVariantRepository;

        public IRepositoryBase<OdooProductVariant, int> OdooProductVariantRepository
        {
            get
            {
                if (_odooProductVariantRepository == null)
                    _odooProductVariantRepository =
                        new RepositoryBase<OdooProductVariant, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooProductVariantRepository;
            }
        }


        private IRepositoryBase<OdooProductVariantLine, int> _odooProductVariantLineRepository;

        public IRepositoryBase<OdooProductVariantLine, int> OdooProductVariantLineRepository
        {
            get
            {
                if (_odooProductVariantLineRepository == null)
                    _odooProductVariantLineRepository =
                        new RepositoryBase<OdooProductVariantLine, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooProductVariantLineRepository;
            }
        }


        private IRepositoryBase<OdooCategory, int> _odooCategoryRepository;

        public IRepositoryBase<OdooCategory, int> OdooCategoryRepository
        {
            get
            {
                if (_odooCategoryRepository == null)
                    _odooCategoryRepository =
                        new RepositoryBase<OdooCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooCategoryRepository;
            }
        }


        private IRepositoryBase<OdooTransaction, int> _odooTransactionRepository;

        public IRepositoryBase<OdooTransaction, int> OdooTransactionRepository
        {
            get
            {
                if (_odooTransactionRepository == null)
                    _odooTransactionRepository =
                        new RepositoryBase<OdooTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooTransactionRepository;
            }
        }
        
        
        private IRepositoryBase<OdooShippingMethod, int> _odooShippingMethodRepository;

        public IRepositoryBase<OdooShippingMethod, int> OdooShippingMethodRepository
        {
            get
            {
                if (_odooShippingMethodRepository == null)
                    _odooShippingMethodRepository =
                        new RepositoryBase<OdooShippingMethod, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _odooShippingMethodRepository;
            }
        }

        #endregion


        #region UserOTP
        private IRepositoryBase<UserOTP, int> _userOTPRepository;
        public IRepositoryBase<UserOTP, int> UserOTPRepository
        {
            get
            {
                if (_userOTPRepository == null)
                    _userOTPRepository = new RepositoryBase<UserOTP, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _userOTPRepository;
            }
        }
        #endregion

    }
}