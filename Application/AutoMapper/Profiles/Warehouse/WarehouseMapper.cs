using Application.ViewModels.Warehouse;
using AutoMapper;

namespace Application.AutoMapper.Profiles.Warehouse;

public class WarehouseMapper : Profile
{
    public WarehouseMapper()
    {
        CreateMap<Domain.Models.Warehouses.Warehouse, WarehouseVM>().ReverseMap();
    }
}