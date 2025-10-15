using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Data.UnitOfWork;
using Domain.Models.Category;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Application.ViewModels.Invoices;
using System.Linq.Expressions;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using Data.Context;
using AutoMapper.QueryableExtensions;
using Application.ViewModels.HomePage;
using Application.ViewModels.Enums;
using Domain.Models.OdooVM;
using Application.Service.Implementation.Odoo;
using Domain.Models;
using System.Text.Json;
using Domain.Models.Warehouses;
using Application.ViewModels.Warehouse;

namespace Application.Service.Implementation
{
    public class WarehouseService : ServiceBase<Warehouse>, IWarehouseService
    {
        private readonly IMapper _mapper;
        private readonly IProductService  _productService;
        private readonly IOdooService   _odooService;
        private readonly UnitOfWork _UoW;
        public WarehouseService(IMapper mapper, UnitOfWork uoW, IProductService productService, IOdooService odooService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _productService = productService;
            _odooService = odooService;
        }

        #region Dashboard
        public async Task<IEnumerable<WarehouseVM>?> GetAllAsync()
        {
            var result =  await _UoW.WarehouseyRepository.GetProjectionAsync<WarehouseVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return result;
        }
        public async Task<WarehouseVM?> GetAsync(int id)
        {
            return await _UoW.WarehouseyRepository.GetFirstProjectionAsync<WarehouseVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(WarehouseVM warehouseVM)
        {
            try
            { 
                var result = _mapper.Map<Warehouse>(warehouseVM);
                await _UoW.WarehouseyRepository.AddAsync(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                   //var info = await GetByIdAsync(result.Id);
                   // if (info != null)
                   // {
                   //     var operationType = OperationType.AddWarehouse;
                   //     info.Id = result.OdooWarehouseId;
                   //     info.OperationType = operationType;
                   //     var message = JsonSerializer.Serialize(info);
                   //     await _odooService.SendSQS(message, operationType);
                   // }
                    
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
        public async Task<bool> UpdateAsync(WarehouseVM warehouseVM)
        {

            try
            {
                var result = _mapper.Map<Warehouse>(warehouseVM);
                _UoW.WarehouseyRepository.Update(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                    //var info = await GetByIdAsync(result.Id);
                    //if (info != null)
                    //{
                    //    var operationType = OperationType.EditWarehouse;
                    //    info.Id = result.OdooWarehouseId;
                    //    info.OperationType = operationType;
                    //    var message = JsonSerializer.Serialize(info);
                    //    await _odooService.SendSQS(message, operationType);
                    //}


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
                var result = await _UoW.WarehouseyRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.WarehouseyRepository.Update(result);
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
            return await _UoW.WarehouseyRepository.Any(e =>e.Id == id  );
        }
        #endregion










    }
}