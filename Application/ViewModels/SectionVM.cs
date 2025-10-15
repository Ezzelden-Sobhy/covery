using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Sections;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels
{
    public class SectionVM : EntityBase<int>
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [DisplayName("Arabic Description")]
        [UIHint("Textarea")]
        public string? ArDescription { get; set; }

        public int Click { get; set; }

        [DisplayName("English Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [DisplayName("Section Type")]
        public SectionType SectionType { get; set; }
        [RequiredIf("SectionType == 0", ErrorMessage = "{0} is required")]
        [DisplayName("English Web  Picture")]
        [UIHint("PicUploader")]
        public string? EnPicture { get; set; }
        [RequiredIf("SectionType == 0", ErrorMessage = "{0} is required")]
        [DisplayName("English Mobile  Picture")]
        [UIHint("PicUploader")]
        public string? EnMobilePicture { get; set; }

        [RequiredIf("SectionType == 0", ErrorMessage = "{0} is required")]
        [DisplayName("Arabic Web  Picture")]
        [UIHint("PicUploader")]
        public string? ArPicture { get; set; }
        [RequiredIf("SectionType == 0", ErrorMessage = "{0} is required")]
        [DisplayName("Arabic Mobile  Picture")]
        [UIHint("PicUploader")]
        public string? ArMobilePicture { get; set; }

        [RequiredIf("SectionType == 0", ErrorMessage = "{0} is required")]
        public string? URL { get; set; }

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
