using Application.ViewModels.Product;
using AutoMapper;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class InventoryMapper : Profile
{

    public InventoryMapper()
    {
        CreateMap<Inventory, InventoryVM>();
        CreateMap<InventoryVM, Inventory>();

    }
}