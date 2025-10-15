using System.ComponentModel.DataAnnotations;
using Domain.Models;

namespace Application.ViewModels.Logins;

public class LoginApiViewModel
{
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]

    public string Password { get; set; }

    public string? MobileAppId { get; set; }
    public DeviceType DeviceType { get; set; } = DeviceType.WEB;
}