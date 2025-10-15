using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum LanguageType
{
    [Display(Name = "English")]
    English,
    [Display(Name = "Arabic")]
    Arabic
}