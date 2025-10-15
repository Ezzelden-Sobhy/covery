using Domain.Models.Sections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.HomePage
{
    public class SectionLightVM
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public string? MobilePicture { get; set; }
        public string? URL { get; set; }
        public int DisplayOrder { get; set; }
        public SectionType SectionType { get; set; }
        public ICollection<SectionProductLightVM>? SectionProducts { get; set; }
        public ICollection<SectionCategoryLightVM>? SectionCategories { get; set; }
    }
}
