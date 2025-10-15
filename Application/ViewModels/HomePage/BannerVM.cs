using Domain.Models;
using Domain.Models.Base;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.HomePage
{
    public class BannerVM : EntityBase<int>
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }

        [Display(Name = "Web English Picture")]
        [UIHint("PicUploader")]
        [Required(ErrorMessage = "This {0} field is required")]
        public string EnPicture { get; set; }
        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Web Arabic Picture")]
        [UIHint("PicUploader")]
        public string ArPicture { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Mobile English Picture")]
        [UIHint("PicUploader")]
        public string MobileEnPicture { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Mobile Arabic Picture")]
        [UIHint("PicUploader")]
        public string MobileArPicture { get; set; }

        [DisplayName("URL")]
        public string? WebsiteURL { get; set; }





    }
}

