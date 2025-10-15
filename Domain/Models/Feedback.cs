using Domain.Models.Base;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Feedback : EntityBase<int>
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        public string? Email { get; set; }

        [Display(Name = "Mobile")]
        [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")] 
        public string? Mobile { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Subject")]
        public string Subject { get; set; }
        
        
        [Display(Name = "Product Number")]
        public string? ProductNumber { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [Display(Name = "Message")]
        public string Message { get; set; }


    }

    public class FeedbackVM
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        public string? Email { get; set; }

        [Display(Name = "Mobile")]
        [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")] 
        public string? Mobile { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Subject")]
        public string Subject { get; set; }
        
        
        [Display(Name = "Product Number")]
        public string? ProductNumber { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [Display(Name = "Message")]
        public string Message { get; set; }
        
        
        [JsonProperty("g-recaptcha-response")]
        public string? g_recaptcha_response { get; set; }

    }


    public class FeedbackDataTable
    {

        [SearchableInt]
        [Sortable(Default = false)]
        public int Id { get; set; }


        [SearchableString]
        [Sortable]
        public string? Name { get; set; }

        [SearchableString]
        [Sortable]
        public string? Email { get; set; }

        [SearchableString]
        [Sortable]
        public string? Mobile { get; set; }

        [SearchableString]
        [Sortable]
        public string? Subject { get; set; }
        
        [SearchableString]
        [Sortable]
        public string? ProductNumber { get; set; }

        [SearchableString]
        [Sortable]
        public string? Message { get; set; }

        [SearchableDateTime]
        [Sortable]
        public DateTime? CreatedOnUtc { get; set; }
    }
}
