using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.UnitOfWork;
using Data.Context;
using Domain.Models.ProductAttributes;
using Application.ViewModels.Attributes;

namespace Application.Service.Implementation
{
    public class PredefinedProductAttributeValueService : ServiceBase<PredefinedProductAttributeValue> , IPredefinedProductAttributeValueService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;
        public PredefinedProductAttributeValueService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }

        #region Dashboard

        public async Task<IEnumerable<PredefinedProductAttributeValueVM>?> GetAllAsync(int productAttributeId)
        {
            return await _UoW.PredefinedProductAttributeValueRepository.GetProjectionAsync<PredefinedProductAttributeValueVM>(config: _mapper.ConfigurationProvider,
               predicate: e=>e.ProductAttributeId == productAttributeId && !e.Deleted, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }
        public async Task<PredefinedProductAttributeValueVM?> GetAsync(int id)
        {
            return await _UoW.PredefinedProductAttributeValueRepository.GetFirstProjectionAsync<PredefinedProductAttributeValueVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(PredefinedProductAttributeValueVM model)
        {
            try
            { 
                var result = _mapper.Map<PredefinedProductAttributeValue>(model);


                if (model.IsPreSelected)
                {
                    var existingValues = await _UoW.PredefinedProductAttributeValueRepository.GetAsync(predicate: p => p.ProductAttributeId == model.ProductAttributeId && p.IsPreSelected);
                    foreach (var value in existingValues)
                    {
                        value.IsPreSelected = false;
                        _UoW.PredefinedProductAttributeValueRepository.Update(value);
                    }
                }



                await _UoW.PredefinedProductAttributeValueRepository.AddAsync(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }
        public async Task<bool> UpdateAsync(PredefinedProductAttributeValueVM model)
        {

            try
            {
                var result = _mapper.Map<PredefinedProductAttributeValue>(model);

                if (model.IsPreSelected)
                {
                    var existingValues = await _UoW.PredefinedProductAttributeValueRepository.GetAsync(predicate: p => p.ProductAttributeId == model.ProductAttributeId && p.IsPreSelected&& p.Id != model.Id);
                    foreach (var value in existingValues)
                    {
                        value.IsPreSelected = false;
                        _UoW.PredefinedProductAttributeValueRepository.Update(value);
                    }
                }

                _UoW.PredefinedProductAttributeValueRepository.Update(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.PredefinedProductAttributeValueRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.PredefinedProductAttributeValueRepository.Update(result);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }
        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.PredefinedProductAttributeValueRepository.Any(e =>e.Id == id  );
        }

        #endregion







    }
}