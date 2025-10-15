using Domain.Models.Base;
using Domain.Models.ProductAttributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Attributes
{
    public class ProductAttributeVM : EntityBase<int>
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [Display(Name = "English Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [Display(Name = "Arabic Description")]
        [UIHint("Textarea")]
        public string? ArDescription { get; set; }
        public AttributeType AttributeType { get; set; }

    }
}
