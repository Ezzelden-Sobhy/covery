using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Domain.Models.Base;

namespace Application.ViewModels.Invoices;

public class CategoryDatatableVM : EntityBase<int>
{

    public string? EnName { get; set; }

    public string? ArName { get; set; }

    [UIHint("PicUploader")]
    [Display(Name = "English Web Picture")]
    public string EnWebPicture { get; set; }

    [Display(Name = "English Mobile  Picture")]
    [UIHint("PicUploader")]
    public string EnMobilePicture { get; set; }

    [Display(Name = "Arabic Web Picture")]
    [UIHint("PicUploader")]
    public string ArWebPicture { get; set; }

    [Display(Name = "Arabic Mobile  Picture")]
    [UIHint("PicUploader")]
    public string ArMobilePicture { get; set; }


    [Display(Name = "Parent Category")]
    public string? ParentCategoryName { get; set; }

    [DisplayName("Include In Menu And Footer")]
    public bool IncludeInTopMenu { get; set; }
    [DisplayName("Include In Footer")]
    public bool IncludeInFooter { get; set; }
    [DisplayName("Include In Search")]
    public bool IncludeInSearch{ get; set; }

    [DisplayName("Odoo Category Id")]
    public int? OdooCategoryId { get; set; }

    public Domain.Models.Category.Category? ParentCategory { get; set; }

}
