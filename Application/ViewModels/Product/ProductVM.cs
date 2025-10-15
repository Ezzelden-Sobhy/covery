using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Application.ViewModels.Product
{
    public class ProductVM : EntityBase<int>
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }
        [DisplayName("Arabic Short Description")]
        [UIHint("Editor")]
        public string? ArShortDescription { get; set; }
        [DisplayName("English Short Description")]
        [UIHint("Editor")]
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

        [Required(ErrorMessage = "This {0} field is required")]
        [UIHint("PicUploader")]
        public string Picture { get; set; }

        public string? SKU { get; set; }

           [DisplayName("Disable Buy Button")]
        public bool DisableBuyButton { get; set; }
        [DisplayName("Disable Fav list Button")]
        public bool DisableFavlistButton { get; set; }
 
        [DisplayName("Not Returnable")]
        public bool NotReturnable { get; set; }

        [DisplayName("Brand")]
        public int? BrandId { get; set; }
        
        [DisplayName("Tax Category")]
        public int? TaxCategoryId { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Categories")]
        public IEnumerable<int> Categories { get; set; }

        public IEnumerable<int>? Tags { get; set; }

        public int? OdooProductId { get; set; }

        public PriceVM? Price { get; set; }
        public InventoryVM? Inventory { get; set; }
        public ProductSEOVM? ProductSEO { get; set; }

        public bool NoOdooPicture { get; set; }

    }
}
