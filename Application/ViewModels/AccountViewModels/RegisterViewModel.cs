using Domain.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.AccountViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "This {0} field is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        
        [DisplayName("Mobile Number")]
        [Required(ErrorMessage = "This {0} field is required")]
        [RegularExpression(@"^(01[0-2,5]{1}[0-9]{8})$", ErrorMessage = "Invalid Egyptian Mobile Number")] public string MobileNumber { get; set; }
        public string? GoogleAccessToken { get; set; }
        public string? IdToken { get; set; }
        public Provider Provider { get; set; } = Provider.Web;

        public UserType UserType { get; set; } = UserType.User;

        [Required(ErrorMessage = "Password")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        public string? ReturnUrl { get; set; }
        public bool EnableVerification { get; set; }

    }

    public enum VerificationMethod
    {
        [Display(Name = "Mobile")]
        Mobile,
        [Display(Name = "Email")]
        Email,
    }

    public class SelectVerificationMethodViewModel
    {
        public VerificationMethod VerificationMethod { get; set; }
        public string Language { get; set; }
    }
}
