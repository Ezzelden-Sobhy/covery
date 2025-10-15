using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Product
{
    public class ProductTip : EntityBase<int>
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [DisplayName("Arabic  Description")]
        [UIHint("Textarea")]
        public string? ArDescription { get; set; }

        [DisplayName("English  Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }

        [UIHint("PicUploader")]
        public string Picture { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

    }
}
