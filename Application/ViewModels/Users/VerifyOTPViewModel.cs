using Application.ViewModels.AccountViewModels;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Users;

public class VerifyOTPViewModel
{
    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string OTP { get; set; }
    public string? ReturnUrl { get; set; }
    public string? Language { get; set; }
    public VerificationMethod? VerificationMethod { get; set; }
    //public string? Token { get; set; }
}
