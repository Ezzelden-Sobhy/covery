using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Sections
{
    public class Section : EntityBase<int> , ILocalizedName , ILocalizedDescription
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

        [DisplayName("English Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        public SectionType  SectionType { get; set; }


        [UIHint("PicUploader")]
        public string? EnPicture { get; set; }

        [UIHint("PicUploader")]
        public string? EnMobilePicture { get; set; }


        [UIHint("PicUploader")]
        public string? ArPicture { get; set; }

        [UIHint("PicUploader")]
        public string? ArMobilePicture { get; set; }

        public string? URL { get; set; }

        public int Click { get; set; } = 0;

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
        
        public string? FilterData { get; set; }

        public ICollection<SectionCategory>? SectionCategories { get; set; }
        public ICollection<SectionProduct>? SectionProducts { get; set; }



    }



    public enum SectionType
    {
        Ads ,
        Products,
        Categories,
    }
}
