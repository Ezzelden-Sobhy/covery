using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Category
{
    public class TaxCategoryVM : EntityBase<int>, ILocalizedName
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
        [Display(Name = "Tax Rate")]
        public decimal Rate { get; set; }



    }
}
