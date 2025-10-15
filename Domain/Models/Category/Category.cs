using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using DocumentFormat.OpenXml.Drawing.Charts;
using Domain.Models.Product;
using Domain.Models.Sections;
using Domain.Models.Coupon;

namespace Domain.Models.Category;

public class Category : EntityBase<int>, ILocalizedName , ILocalizedDescription
{

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }
    [Display(Name = "English Web Picture")]
    public string? EnWebPicture { get; set; }

    [Display(Name = "English Mobile  Picture")]
    [UIHint("PicUploader")]
    public string? EnMobilePicture { get; set; }

    [Display(Name = "Arabic Web Picture")]
    public string? ArWebPicture { get; set; }

    [Display(Name = "Arabic Mobile  Picture")]
    [UIHint("PicUploader")]
    public string? ArMobilePicture { get; set; }


    [DisplayName("Arabic  Description")]
    [UIHint("Textarea")]
    public string? ArDescription { get; set; }

    [DisplayName("English  Description")]
    [UIHint("Textarea")]
    public string? EnDescription { get; set; }


    [Display(Name = "Arabic Meta Title")]
    public string? ArMetaTitle { get; set; }

    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Meta Title")]
    public string? EnMetaTitle { get; set; }


    [DisplayName("Arabic Meta Description")]
    [UIHint("Textarea")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
    public string? ArMetaDescription { get; set; }

    [DisplayName("English Meta Description")]
    [UIHint("Textarea")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
    public string? EnMetaDescription { get; set; }


    [DisplayName("Arabic Meta Keywords")]
    [UIHint("Tag")]
    public string? ArMetaKeywords { get; set; }

    [DisplayName("English Meta Keywords")]
    [UIHint("Tag")]
    public string? EnMetaKeywords { get; set; }
    [DisplayName("Include In Top Menu")]
    public bool IncludeInTopMenu { get; set; }

    [DisplayName("Include In Footer")]
    public bool IncludeInFooter { get; set; }

    [DisplayName("Include In Search")]
    public bool IncludeInSearch { get; set; }
    
    public int? OdooCategoryId { get; set; }
    

    [Display(Name = "Parent Category")]
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    
    
    public string? FilterData { get; set; }



    public ICollection<Category>? Subcategories { get; set; }
    public ICollection<ProductCategory>? ProductCategories { get; set; }
    public ICollection<SectionCategory>? SectionCategories { get; set; }
    public ICollection<CouponCodeWithCategory>? CouponCodeWithCategories { get; set; }


    #region User
    public string? UpdatedById { get; set; }
    public string? CreatedById { get; set; }

    public ApplicationUser?  UpdatedBy { get; set; }
    public  ApplicationUser?  CreatedBy { get; set; }

    #endregion


}