using Application.Service.Interface.Base;
using Domain.Models.OdooVM.Transaction;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IOdooTransactionService : IService
    {
        Task<JqueryDataTablesPagedResults<OdooTransactionViewModel>> GetOdooTransactions(JqueryDataTablesParameters table);
        Task AddOdooTransactionAsync(OdooTransactionAddViewModel OdooTransactionAddViewModel);
        

    }
}
