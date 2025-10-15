using Application.Service.Interface.Base;
using Domain.Models.OdooVM;
using Domain.Models.Order.Return;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface IReturnOrderService : IService
{
    public Task<bool> ReturnRequest(int orderId, string? userId, ReturnOrder returnOrder);
    public Task<(bool, string?)> ConfirmAndSendToOdoo(int orderId, string userId);
    public Task<bool> CancelRequest(int orderId);
    public Task<List<ReturnOrderVM>?> GetReturnOrderLineDetailsAsync(int orderId, int itemId, string userId, string? language = "en");

    public Task<bool> UpdateOrderCreditNoteStatus_API(OdooUpdateReturnOrderCreditLineVM model, string userId,
        string? ip = null);
    public Task<JqueryDataTablesPagedResults<ReturnOrderDatatable>?> GetReturnRequests(JqueryDataTablesParameters table);
    

}