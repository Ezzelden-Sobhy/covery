using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using AutoMapper;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class ProductGalleryService : ServiceBase<ProductGalleryService>, IProductGalleryService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;
        public ProductGalleryService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }



        public async Task<JqueryDataTablesPagedResults<ProductMediaVM>> GetAllDataTable(JqueryDataTablesParameters table, int id)
        {
            return await _UoW.ProductGalleryRepository.GetDataTableProjectionAsync<ProductMediaVM>(
                query: query => query.Where(e => !e.Deleted && e.ProductId == id),
                table: table,
                config: _mapper.ConfigurationProvider
            );
        }

        public async Task<bool> Add(ProductMediaVM model)
        {
            try
            {
                await _UoW.ProductGalleryRepository.AddAsync(new ProductGallery
                {
                    Picture = model.Picture,
                    DisplayOrder = 10,
                    ProductId = model.ProductId,
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                    CreatedOnUtc = Extantion.AddUtcTime()
                });
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            PushLog(Message(CommandResultType.CreationFailed));
            return false;

        }

        public async Task<bool> Update(ProductMediaVM model)
        {
            try
            {
                var gallery = await _UoW.ProductGalleryRepository.GetQuery().Where(e => model.Id == e.Id).FirstOrDefaultAsync();
                if (gallery != null)
                {

                    gallery.DisplayOrder = model.DisplayOrder;
                    gallery.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.ProductGalleryRepository.Update(gallery);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }

        public async Task<bool> Delete(int PostId)
        {
            try
            {
                var Gallery = await _UoW.ProductGalleryRepository.GetFirstAsync(e => e.Id == PostId);
                if (Gallery == null)
                    return false;

                Gallery.Deleted = true;
                _UoW.ProductGalleryRepository.Update(Gallery);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<ProductGallery?> Get(int id)
        {
            return await _UoW.ProductGalleryRepository.GetFirstAsync(e => e.Id == id);
        }






    }
}
