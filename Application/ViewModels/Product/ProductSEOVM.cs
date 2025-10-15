using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductSEOVM
    {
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
    }
}
