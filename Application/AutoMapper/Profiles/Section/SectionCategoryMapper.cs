using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Domain.Models.Sections;

namespace Application.AutoMapper.Profiles.Section;

public class SectionCategoryMapper : Profile
{
    public SectionCategoryMapper()
    {
        string language = "en";

        CreateMap<SectionCategoryVM, SectionCategory>();

        CreateMap<SectionCategory, SectionCategoryVM>()
            .ForMember(e => e.CategoryName, s => s.MapFrom(s => s.Category != null ? s.Category.EnName : null));


        CreateMap<SectionCategory, SectionCategoryLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.Category, language)))
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Category.Id))
            .ForMember(e => e.Picture,
                s => s.MapFrom(e =>
                    e.Category != null
                        ? language == "ar"
                            ? (!string.IsNullOrWhiteSpace(e.Category.ArWebPicture)? Config.ImageflowS3Key + e.Category.ArWebPicture : null)
                            :  (!string.IsNullOrWhiteSpace(e.Category.EnWebPicture) ? Config.ImageflowS3Key + e.Category.EnWebPicture : null)
                        : null))
            .ForMember(e => e.MobilePicture,
                s => s.MapFrom(e =>
                    e.Category != null
                        ? language == "ar"
                                ? (!string.IsNullOrWhiteSpace(e.Category.ArMobilePicture)  ? Config.ImageflowS3Key + e.Category.ArMobilePicture : null)
                                :  (!string.IsNullOrWhiteSpace(e.Category.EnMobilePicture) ? Config.ImageflowS3Key + e.Category.EnMobilePicture : null)
                        : null));
    }
}