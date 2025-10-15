using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.ManageUser;

public partial class UserInfo
{
    [Display(Name = "FullName")]
    public string? FullName { get; set; }

    [Display(Name = "National ID")]
    public string? NationalID { get; set; }

    [Display(Name = "Mobile")]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string? Mobile { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    public UserType UserType { get; set; }

    [DefaultValue(false)]
    [Display(Name = "Enable Notification")]
    public bool EnableNotification { get; set; }


    [Display(Name = "Birth Day")]
    public DateTime? BirthDay { get; set; }

    [Display(Name = "Gender")]
    public Gender? Gender { get; set; }

    public DeviceType DeviceType { get; set; }
    [Display(Name = "Nationality")]
    public int? NationalityId { get; set; }
    public Nationality?  Nationality { get; set; }

    [DefaultValue(false)]
    [Display(Name = "Confirmed Mobile")]
    public bool ConfirmedMobile { get; set; }

}
