using Application.ViewModels.HomePage;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class HomePageDto
    {
        public IEnumerable<BannerLightVM>? HomeBanners { get; set; }
        public IEnumerable<SectionLightVM>? Sections { get; set; }
    }
}
