using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public  class Brand : EntityBase<int> , ILocalizedName , ILocalizedDescription
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }

        [DisplayName("Arabic Meta Description")]
        [UIHint("Textarea")]
        public string? ArDescription { get; set; }

        [DisplayName("English Meta Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }


        [Required(ErrorMessage = "This {0} field is required")]
        [UIHint("PicUploader")]
        public string Picture { get; set; }



        [Display(Name = "Arabic Meta Title")]
        public string? ArMetaTitle { get; set; }

        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Meta Title")]
        public string? EnMetaTitle { get; set; }


        [DisplayName("Arabic Meta Description")]
        [UIHint("Textarea")]
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        public string? ArMetaDescription { get; set; }

        [DisplayName("English Meta Description")]
        [UIHint("Textarea")]
        [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
        public string? EnMetaDescription { get; set; }



        [DisplayName("Arabic Meta Keywords")]
        [UIHint("Tag")]
        public string? ArMetaKeywords { get; set; }

        [DisplayName("English Meta Keywords")]
        [UIHint("Tag")]
        public string? EnMetaKeywords { get; set; }

        public ICollection<Domain.Models.Product.Product>?  Products { get; set; }



    }
}
