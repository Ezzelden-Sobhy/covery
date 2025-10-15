using Application.Attribute;
using Domain.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Users;


public partial class UserInfoVM
{

    [Required(ErrorMessage = "This {0} field is required")]

    [Display(Name = "FullName")]
    public string? FullName { get; set; }

    [Display(Name = "Nationality")]
    public int? NationalityId { get; set; }

    [Display(Name = "Mobile")]
    [Required(ErrorMessage = "This {0} field is required")]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string Mobile { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    public UserType UserType { get; set; }

    [DefaultValue(false)]
    [Display(Name = "Enable Notification")]
    public bool EnableNotification { get; set; }

    [Display(Name = "Birth Day")]
    [BirthDay(ErrorMessage = "The date cannot be in the future.")]
    [UIHint("BirthDate")]
    public DateTime? BirthDay { get; set; }

    [Display(Name = "Gender")]
    public Gender? Gender { get; set; }

    public DeviceType DeviceType { get; set; }
    public bool ConfirmedMobile { get; set; } = false;


    //public string? GetFullName()
    //{
    //    return $"{FirstName} ";
    //}
}