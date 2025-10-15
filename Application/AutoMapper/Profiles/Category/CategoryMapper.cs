using Application.AutoMapper.Localization;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using Application.ViewModels.Invoices;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Data.Service;

namespace Application.AutoMapper.Profiles.Category;

public class CategoryMapper : Profile
{
    public CategoryMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Category.Category, CategoryVM>()
            .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
            .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null));


        CreateMap<CategoryVM, Domain.Models.Category.Category>();
        CreateMap<Domain.Models.Category.Category, SelectListVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.ParentCategoryName, s => s.MapFrom(s => s.ParentCategory.EnName));


        CreateMap<Domain.Models.Category.Category, CategoryLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

        CreateMap<Domain.Models.Category.Category, CategoryFilterVM>();


        CreateMap<Domain.Models.Category.Category, WarehouseCategoryVM>()
            .ForMember(e => e.Picture, s =>
                s.MapFrom(e => !string.IsNullOrWhiteSpace(e.ArWebPicture) ? Config.ImageflowS3Key + e.ArWebPicture : null))
            .ForMember(e => e.Name, s => s.MapFrom(e => e.EnName))
            .ForMember(e => e.ParentCategoryName, s => s.MapFrom(e => e.ParentCategory.EnName))
            ;


        CreateMap<Domain.Models.Category.Category, SectionCategoryLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.Picture,
                s => s.MapFrom(e =>
                    language == "ar"
                        ? (!string.IsNullOrWhiteSpace(e.ArWebPicture)  ? Config.ImageflowS3Key + e.ArWebPicture : null)
                        : (!string.IsNullOrWhiteSpace(e.EnWebPicture) ? Config.ImageflowS3Key + e.EnWebPicture : null)
                ))
            .ForMember(e => e.MobilePicture,
                s => s.MapFrom(e =>
                    language == "ar"
                        ? (!string.IsNullOrWhiteSpace(e.ArMobilePicture) ? Config.ImageflowS3Key + e.ArMobilePicture : null)
                        : (!string.IsNullOrWhiteSpace(e.EnMobilePicture) ? Config.ImageflowS3Key + e.EnMobilePicture : null)
                ));


        CreateMap<Domain.Models.Category.Category, CategoryDatatableVM>()
            .ForMember(e => e.ParentCategoryName,
                s => s.MapFrom(s => s.ParentCategory != null ? s.ParentCategory.EnName : null))
            .ReverseMap();
    }
}