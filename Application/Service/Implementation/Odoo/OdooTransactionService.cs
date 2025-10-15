using Application.Service.Implementation.Base;
using Application.Service.Interface;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.OdooVM.Transaction;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Implementation.Odoo
{
    public class OdooTransactionService : ServiceBase, IOdooTransactionService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;

        public OdooTransactionService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<JqueryDataTablesPagedResults<OdooTransactionViewModel>> GetOdooTransactions(
            JqueryDataTablesParameters table)
        {
            try
            {
                var searchTxt = table.Search.Value;
                return await _UoW.OdooTransactionRepository
                    .GetDataTableProjectionAsync<OdooTransactionViewModel>(
                        query: query => query.Where(e =>
                            (
                                e.Message!.ToLower().Contains(searchTxt) ||
                                (e.Quantity.HasValue && e.Quantity!.ToString().ToLower().Contains(searchTxt)) ||
                                (e.VariantId.HasValue && e.VariantId!.ToString().ToLower().Contains(searchTxt)) ||
                                (e.ProductId.HasValue && e.ProductId!.ToString().ToLower().Contains(searchTxt)) ||
                                (e.WarehouseId.HasValue && e.WarehouseId!.ToString().ToLower().Contains(searchTxt)) ||
                                e.User.UserInfo.FullName!.ToLower().Contains(searchTxt) ||
                                e.User.Email!.ToLower().Contains(searchTxt))
                        )
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task AddOdooTransactionAsync(OdooTransactionAddViewModel OdooTransactionAddViewModel)
        {
            try
            {
                var remoteAddress = string.IsNullOrWhiteSpace(OdooTransactionAddViewModel.IpAddress)
                    ? ""
                    : OdooTransactionAddViewModel.IpAddress.Split(",")[0];
                var OdooTransaction = new OdooTransaction()
                {
                    IpAddress = remoteAddress,
                    UserId = OdooTransactionAddViewModel.UserId,
                    WarehouseId = OdooTransactionAddViewModel.WarehouseId,
                    ProductId = OdooTransactionAddViewModel.ProductId,
                    VariantId = OdooTransactionAddViewModel.VariantId,
                    Quantity = OdooTransactionAddViewModel.Quantity,
                    Message = OdooTransactionAddViewModel.Message,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                    DisplayOrder = 10,
                    Hidden = false,
                    
                };
                await _UoW.OdooTransactionRepository.AddAsync(OdooTransaction);
                await _UoW.SaveChangesAsync(isTransaction: false);
            }
            catch (Exception ex)
            {
            }
        }
    }
}