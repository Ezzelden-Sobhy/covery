using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Models.Base;

namespace Application.ViewModels.City;

public class CityVM :EntityBase<int>{
       
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }

    [Display(Name = "Delivery Charge")]
    public double DeliveryCharge { get; set; }


    public string? State { get; set; }
    [Display(Name = "State")]
    public int? StateId { get; set; }
}
