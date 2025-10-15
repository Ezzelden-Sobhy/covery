using Domain.Models.AttributeCombination;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Category;
using Domain.Models.Coupon;
using Domain.Models.ProductAttributes;
using Domain.Models.Sections;
using Domain.Models.Warehouse;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Product
{
    public class Product : EntityBase<int> , ILocalizedName
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        public ICollection<WarehouseStock>? WarehouseStock { get; set; }
        public ICollection<ProductAttributeCombination>? ProductAttributeCombinations { get; set; }
        public ICollection<ProductAttributeMapping>? ProductAttributeMappings { get; set; }



        [DisplayName("Arabic Short Description")]
        [UIHint("Textarea")]
        public string? ArShortDescription { get; set; }

        [DisplayName("English Short Description")]
        [UIHint("Textarea")]
        public string? EnShortDescription { get; set; }


        [DisplayName("Arabic Full Description")]
        [UIHint("Editor")]
        public string? ArFullDescription { get; set; }

        [DisplayName("English Full Description")]
        [UIHint("Editor")]
        public string? EnFullDescription { get; set; }
        public bool Published { get; set; }
        [DisplayName("Show On Home Page")]
        public bool ShowOnHomePage { get; set; }
        [DisplayName("Allow Customer Reviews")]
        public bool AllowCustomerReviews { get; set; }

        public string? SKU { get; set; }
        public int? OdooProductId { get; set; }

        public Price? Price { get; set; }
        public Inventory? Inventory { get; set; }
        public ProductSEO? ProductSEO { get; set; }

        public bool DisableBuyButton { get; set; }
        public bool DisableFavlistButton { get; set; }
        public bool NotReturnable { get; set; }

        public int? BrandId { get; set; }
        public Brand?  Brand { get; set; }

        [Display(Name = "Tax Category")]
        public int? TaxCategoryId { get; set; }
        public TaxCategory? TaxCategory { get; set; }
        
        public ProductRating? ProductRating { get; set; }


        public ICollection<ProductReview>? ProductReviews { get; set; }

        public ICollection<ProductCategory>? ProductCategories { get; set; }
        public ICollection<ProductTag>?  ProductTags { get; set; }
        public ICollection<ProductTip>? ProductTips { get; set; }
        public ICollection<SectionProduct>? SectionProducts { get; set; }
        public ICollection<ProductGallery>?   ProductGalleries { get; set; }
        public ICollection<RelatedProducts>? ParentProduct { get; set; }
        public ICollection<RelatedProducts>? RelatedProduct { get; set; }
        public ICollection<ProductReviewTip>?  ProductReviewTips { get; set; }
        public ICollection<UserFavorite>? UserFavorites { get; set; }
        public ICollection<CouponCodeWithProduct>? CouponCodeWithProducts { get; set; }
        
        
        public string? Picture { get; set; }
        
        public bool NoOdooPicture { get; set; }
        
        public DateTime? UpdateOdooPictureDate { get; set; }
        


    }
}
