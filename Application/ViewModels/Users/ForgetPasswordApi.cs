using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Users
{
    public class ForgetPasswordApi
    {
        [Required(ErrorMessage = "This {0} field is required")]
        public string Email { get; set; }

    }
}
