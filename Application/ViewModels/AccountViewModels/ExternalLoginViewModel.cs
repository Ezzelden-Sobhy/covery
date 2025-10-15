using Domain.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace Application.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {

        [Required]
        public string IdToken { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }
        public Provider Provider { get; set; }
        
        public string? MobileAppId { get; set; }
        public string? GoogleAccessToken { get; set; }
        
        
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "Mobile Number")]
        [Required(ErrorMessage = "This {0} field is required")]
        [RegularExpression(@"^(01[0-2,5]{1}[0-9]{8})$", ErrorMessage = "Invalid Egyptian Mobile Number")]
        public string MobileNumber { get; set; }
       
        [DisplayName("Verification Method")]
        public VerificationMethod? VerificationMethod { get; set; }
        public bool EnableVerification { get; set; }

    }
    public class CheckGoogleVM
    {
        public string IdToken { get; set; }
        public string Provider { get; set; }
    }
}
