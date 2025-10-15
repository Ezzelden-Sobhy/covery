using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;

namespace Application.AutoMapper.Profiles.Section;

public class SectionMapper : Profile
{
    public SectionMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Sections.Section, SectionVM>().ReverseMap();

        CreateMap<Domain.Models.Sections.Section, SectionLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.Picture,
                s => s.MapFrom(e =>  language == "ar" 
                    ? (!string.IsNullOrWhiteSpace(e.ArPicture) ? Config.ImageflowS3Key + e.ArPicture : null) 
                    : (!string.IsNullOrWhiteSpace(e.EnPicture )? Config.ImageflowS3Key + e.EnPicture : null) 
                     ))
            .ForMember(e => e.MobilePicture,
                s => s.MapFrom(e =>
                    language == "ar"
                            ? (!string.IsNullOrWhiteSpace(e.ArPicture)? Config.ImageflowS3Key + e.ArMobilePicture : null) 
                            : (!string.IsNullOrWhiteSpace(e.EnPicture ) ? Config.ImageflowS3Key + e.EnMobilePicture : null) 
                        ))
            .ForMember(e => e.SectionCategories,
                s => s.MapFrom(s =>
                    s.SectionCategories.Where(e => !e.Category.Deleted && !e.Category.Hidden)
                        .OrderBy(e => e.DisplayOrder)))
            .ForMember(e => e.SectionProducts,
                s => s.MapFrom(s =>
                    s.SectionProducts.Where(e => e.Product.Published && !e.Product.Hidden)
                        .OrderBy(e => e.Product.DisplayOrder).Take(10)));
    }
}