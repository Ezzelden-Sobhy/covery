using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ReviewTipVM : EntityBase<int>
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
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [UIHint("Textarea")]
        public string EnDescription { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        [UIHint("Textarea")]
        public string ArDescription { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [UIHint("FileUploader")]
        public string Picture { get; set; }

    }
}
