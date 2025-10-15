using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Application.ViewModels.Category;

public class CategoryVM : EntityBase<int> , ILocalizedName
{

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }
    [UIHint("PicUploader")]
    [Display(Name = "English Web Picture")]
    public string? EnWebPicture { get; set; }

    [Display(Name = "English Mobile  Picture")]
    [UIHint("PicUploader")]
    public string? EnMobilePicture { get; set; }


    [Display(Name = "Arabic Web Picture")]
    [UIHint("PicUploader")]
    public string? ArWebPicture { get; set; }

    [Display(Name = "Arabic Mobile  Picture")]
    [UIHint("PicUploader")]
    public string? ArMobilePicture { get; set; }

    [DisplayName("Include In Footer")]
    public bool IncludeInFooter { get; set; }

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

    public int? OdooCategoryId { get; set; }


    [DisplayName("Arabic Meta Keywords")]
    [UIHint("Tag")]
    public string? ArMetaKeywords { get; set; }

    [DisplayName("English Meta Keywords")]
    [UIHint("Tag")]
    public string? EnMetaKeywords { get; set; }
    [DisplayName("Include In Menu")]
    public bool IncludeInTopMenu { get; set; }

    [Display(Name = "Parent Category")]
    public int? ParentCategoryId { get; set; }

    [DisplayName("Include In Search")]
    public bool IncludeInSearch { get; set; }


    #region User
    public string? UpdatedById { get; set; }

    public string? CreatedById { get; set; }

    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }

    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }

    #endregion


}