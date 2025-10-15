using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Category
{
    public class TaxCategory : EntityBase<int> , ILocalizedName
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Tax %")]
        public decimal Rate { get; set; }

        public ICollection<Domain.Models.Product.Product>?   Products { get; set; }


    }
}
