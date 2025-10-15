using Domain.Models;
using Domain.Models.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace Application.ViewModels.Users;

public class UserAddressVM : EntityBase<int>
{
    [Required(ErrorMessage = "This {0} field is required")]
    [DisplayName("Name")]
    public string Name { get; set; }
    
    [DisplayName("Mobile Number")]
    [Required(ErrorMessage = "This {0} field is required")]
    [RegularExpression(@"^(01[0-2,5]{1}[0-9]{8})$", ErrorMessage = "Invalid Egyptian Mobile Number")]
    public string MobileNumber { get; set; }
   
    [Required(ErrorMessage = "This {0} field is required")]
    [DisplayName("Building")]
    public string Building { get; set; }

    [DisplayName("Area")]
    public string? Area { get; set; }
   
    [DisplayName("Pin Code")]
    public string? PinCode { get; set; }
    public string? Note { get; set; }
   
    [DisplayName("Default Address")]
    public bool DefaultAddress { get; set; }
    
    [UIHint("Time")]
    [DisplayName("Available From")]
    public DateTime? AvailableFrom { get; set; }
    [UIHint("Time")]
    [DisplayName("Available To")]
    public DateTime? AvailableTo { get; set; }

    public string? UserId { get; set; }
    [DisplayName("City")]
    [Required(ErrorMessage = "This {0} field is required")]

    public int CityId { get; set; }
    [DisplayName("State")]
    [Required(ErrorMessage = "This {0} field is required")]
    public int StateId { get; set; }


    [DisplayName("City")]
    public string? CityName { get; set; }

    [DisplayName("State")]
    public string? StateName { get; set; }
    public string? Language { get; set; }
    public bool IsCheckOut { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; }


    [DisplayName("Address Type")]
    public AddressType? AddressType { get; set; }
}
