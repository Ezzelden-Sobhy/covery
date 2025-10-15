using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class SubscriberVM
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(80, ErrorMessage = "Maximum characters is 80 character")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Enter a valid e-mail address")]
        public string Email { get; set; }
    }
}
