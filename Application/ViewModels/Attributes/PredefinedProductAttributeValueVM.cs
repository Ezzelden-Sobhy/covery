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
    public class PredefinedProductAttributeValueVM : EntityBase<int>
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        public decimal Price { get; set; }
        [Display(Name = "Is PreSelected")]
        public bool IsPreSelected { get; set; }
        public bool UsePercentage { get; set; }

        public string? Picture { get; set; }


        [Required(ErrorMessage = "This {0} field is required")]
        public int ProductAttributeId { get; set; }
        public int? OdooProductAttributeOdooValueId { get; set; }



        [UIHint("Color")]
        [Display(Name = "Color")]
        public string? Color { get; set; }

    }
}
