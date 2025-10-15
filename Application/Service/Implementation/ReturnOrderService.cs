using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.Service.Interface.Base;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.Transaction;
using Domain.Models.Order;
using Domain.Models.Order.Return;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Application.Service.Implementation;

public class ReturnOrderService : ServiceBase<ReturnOrder>, IReturnOrderService
{
    private readonly UnitOfWork _UoW;
    private readonly IMapper _mapper;
    private readonly IOdooService _odooService;
    private readonly IOdooTransactionService _odooTransaction;

    public ReturnOrderService(UnitOfWork uoW, IMapper mapper, IOdooService odooService, IOdooTransactionService odooTransaction)
    {
        _UoW = uoW;
        _mapper = mapper;
        _odooService = odooService;
        _odooTransaction = odooTransaction;
    }

    public async Task<bool> ReturnRequest(int orderId, string? userId, ReturnOrder returnOrder)
    {
        try
        {
            var transactionStart = new OrderTransaction
            {
                UserId = userId,
                OrderId = orderId,

                Message = $"start Return Order request {JsonConvert.SerializeObject(returnOrder)}",
                CreatedOnUtc = DateTime.UtcNow
            };
            await _UoW.OrderTransactionRepository.AddAsync(transactionStart);
            await _UoW.SaveChangesAsync(isTransaction: false);
            var itemIds = returnOrder?.Items?.Select(e => e.OrderItemId).Distinct().ToHashSet();

            // ──────────────────── 1 . Defensive guards ────────────────────
            if (itemIds is null || !itemIds.Any())
                throw new ArgumentException("No order-item IDs specified.", nameof(itemIds));

            if (returnOrder?.Items is null || !returnOrder.Items.Any())
                throw new ArgumentException("Return-order payload is empty.", nameof(returnOrder));

            // ──────────────────── 2 . Load the aggregate once ──────────────
            //             We track it because we’ll be modifying it.
            var order = await _UoW.OrderRepository.GetQuery()
                .Where(o => o.Id == orderId && o.CreatedById == userId && itemIds != null &&
                            o.OrderItems.Any(d => itemIds.Contains(d.Id)))
                .Include(o => o.CreatedBy)
                .ThenInclude(u => u.UserInfo)
                .Include(o => o.UserAddress) // we only need the flat address
                .Include(e => e.UserAddress.State)
                .Include(e => e.UserAddress.City)
                .Include(o => o.OrderItems)
                .AsTracking() // important: we will UPDATE
                .FirstOrDefaultAsync();

            if (order is null)
                throw new Exception("Order not exist in the order.");

            // make sure the caller didn’t sneak in items that do not belong to the order
            var selectableItems = order.OrderItems
                .Where(i => itemIds.Contains(i.Id))
                .ToDictionary(i => i.Id);

            if (selectableItems.Count != itemIds.Distinct().Count())
                throw new Exception("One or more selected items do not exist in the order.");


            if (order == null || returnOrder?.Items == null || !returnOrder.Items.Any())
            {
                throw new Exception("order not found");
            }

            returnOrder.OdooOrderId = order.OdooOrderId;
            returnOrder.Email = order.CreatedBy?.Email ?? "non";
            returnOrder.Mobile = order.CreatedBy?.UserInfo?.Mobile ?? "non";
            returnOrder.UserId = order.CreatedById ?? "non";
            returnOrder.Address = order.UserAddress?.GetAddressDetails();

            foreach (var item in returnOrder.Items)
            {
                var orderItem = order.OrderItems.FirstOrDefault(d => d.Id == item.OrderItemId);
                if (orderItem == null)
                {
                    throw new Exception("order item not found");
                }

                if (!selectableItems.TryGetValue(item.OrderItemId, out var oItem))
                    throw new Exception($"Order item #{item.OrderItemId} not found.");

                // reflect the unit price that was actually paid
                item.UnitPrice = oItem.Price;
                item.Quantity = oItem.Quantity;

                oItem.PendingReturnable += item.QuantityRequested;
                oItem.Returnable = oItem.Quantity - oItem.PendingReturnable;
                oItem.AllowToReturn = oItem.Returnable > 0;
            }

            var transaction = new OrderTransaction
            {
                UserId = userId,
                OrderId = orderId,
                Message = $"Return Order request {JsonConvert.SerializeObject(returnOrder)}",
                CreatedOnUtc = DateTime.UtcNow
            };


            var saved = false;
            var executionStrategy = _UoW.StartExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                using var trx = _UoW.BeginTransaction();
                try
                {
                    await _UoW.OrderTransactionRepository.AddAsync(transaction);
                    await _UoW.ReturnOrderRepository.AddAsync(returnOrder);

                    order.UpdatedOnUtc = DateTime.UtcNow;
                    _UoW.OrderItemRepository.UpdateRange(order.OrderItems);
                    _UoW.OrderRepository.Update(order);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        trx.Commit();
                        saved = true;
                        return saved;
                    }
                }
                catch (Exception ex)
                {
                    var transaction = new OrderTransaction
                    {
                        UserId = userId,
                        OrderId = orderId,

                        Message = $"Failed save Order request {JsonConvert.SerializeObject(returnOrder)}",
                        CreatedOnUtc = DateTime.UtcNow
                    };
                    await _UoW.OrderTransactionRepository.AddAsync(transaction);
                    await _UoW.SaveChangesAsync(isTransaction: false);
                }

                return false;
            });
            return saved;
        }
        catch (Exception e)
        {
            var transaction = new OrderTransaction
            {
                UserId = userId,
                OrderId = orderId,

                Message = $"Failed Return Order request {JsonConvert.SerializeObject(returnOrder)}",
                CreatedOnUtc = DateTime.UtcNow
            };
            await _UoW.OrderTransactionRepository.AddAsync(transaction);
            await _UoW.SaveChangesAsync(isTransaction: false);
        }

        return false;
    }

    public async Task<(bool, string?)> ConfirmAndSendToOdoo(int orderId, string userId)
    {
        try
        {
            var transaction = new OrderTransaction
            {
                UserId = userId,
                Message = "start Return Order request ConfirmAndSendToOdoo",
                CreatedOnUtc = DateTime.UtcNow
            };
            await _UoW.OrderTransactionRepository.AddAsync(transaction);
            await _UoW.SaveChangesAsync(isTransaction: false);

            var returnOrder = await _UoW.ReturnOrderRepository.GetQuery()
                .Where(e => e.Id == orderId && e.Status == ReturnStatus.Submitted)
                .Include(e => e.Items)
                .FirstOrDefaultAsync();

            if (returnOrder is { Items: not null } && returnOrder.Items.Any())
            {
                var selectedOrderItemId = returnOrder.Items.Select(e => e.OrderItemId).Distinct().ToHashSet();
                var orderItems = await _UoW.OrderItemRepository.GetQuery()
                    .Where(e => e.VariantId > 0 && selectedOrderItemId.Contains(e.Id)).ToListAsync();
                if (returnOrder.OdooOrderId != null)
                {
                    var result = await _odooService.ReturnOrderInOdoo(returnOrder.OdooOrderId,
                        returnOrder.Items.ToList(), orderItems);
                    if (result is { Item1: true, Item2: > 0 })
                    {
                        returnOrder.OdooCreditNoteId = result.Item2;
                        returnOrder.Status = ReturnStatus.InProcess;


                        _UoW.ReturnOrderRepository.Update(returnOrder);

                        await _UoW.SaveChangesAsync(false);
                        var transaction2 = new OrderTransaction
                        {
                            UserId = userId,
                            OrderId = returnOrder.OrderId,

                            Message = "Success Return Order request ConfirmAndSendToOdoo",
                            CreatedOnUtc = DateTime.UtcNow
                        };
                        await _UoW.OrderTransactionRepository.AddAsync(transaction2);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                        return (true, result.Item3);
                    }
                    
                    var transaction2_2 = new OrderTransaction
                    {
                        UserId = userId,
                        OrderId = returnOrder.OrderId,

                        Message =
                            "failed Return Order request ConfirmAndSendToOdoo (result.Item1 && result.Item2 != null && result.Item2 > 0) not true",
                        CreatedOnUtc = DateTime.UtcNow
                    };
                    await _UoW.OrderTransactionRepository.AddAsync(transaction2_2);
                    await _UoW.SaveChangesAsync(isTransaction: false);
                    return (false, result.Item3);

                }

                var transaction3 = new OrderTransaction
                {
                    UserId = userId,
                    OrderId = returnOrder.OrderId,

                    Message =
                        "failed Return Order request ConfirmAndSendToOdoo (result.Item1 && result.Item2 != null && result.Item2 > 0) not true",
                    CreatedOnUtc = DateTime.UtcNow
                };
                await _UoW.OrderTransactionRepository.AddAsync(transaction3);
                await _UoW.SaveChangesAsync(isTransaction: false);
            }

            var transaction4 = new OrderTransaction
            {
                UserId = userId,

                Message =
                    "failed Return Order request ConfirmAndSendToOdoo (returnOrder != null && returnOrder.Items != null && returnOrder.Items.Any()) not true",
                CreatedOnUtc = DateTime.UtcNow
            };
            await _UoW.OrderTransactionRepository.AddAsync(transaction4);
            await _UoW.SaveChangesAsync(isTransaction: false);
        }
        catch (Exception e)
        {
            var transaction = new OrderTransaction
            {
                UserId = userId,
                Message = $"Failed Return Order request ConfirmAndSendToOdoo {e.Message}",
                CreatedOnUtc = DateTime.UtcNow
            };
            await _UoW.OrderTransactionRepository.AddAsync(transaction);
            await _UoW.SaveChangesAsync(isTransaction: false);
            
            return (false, e.Message);

        }

        return (false, null);
    }

    public async Task<bool> CancelRequest(int orderId)
    {
        try
        {
            var order = await _UoW.ReturnOrderRepository.GetQuery()
                .Where(o => o.Id == orderId)
                .Include(o => o.Items)!
                .ThenInclude(o => o.OrderItem)
                .FirstOrDefaultAsync();

            if (order == null)
                return false;

            if (order.Items != null)
                foreach (var item in order.Items)
                {
                    if (item.OrderItem != null)
                    {
                        item.OrderItem.PendingReturnable -= item.QuantityRequested;
                        item.OrderItem.Returnable = item.OrderItem.Quantity - item.OrderItem.PendingReturnable;
                        item.OrderItem.AllowToReturn = item.OrderItem.Returnable > 0;

                        item.OrderItem.UpdatedOnUtc = Extantion.AddUtcTime();
                        _UoW.OrderItemRepository.Update(item.OrderItem);
                    }
                }

            order.Status = ReturnStatus.Rejected;
            order.UpdatedOnUtc = Extantion.AddUtcTime();
            _UoW.ReturnOrderRepository.Update(order);
            await _UoW.SaveChangesAsync(false);
        }
        catch (Exception e)
        {
        }

        return false;
    }

    public async Task<List<ReturnOrderVM>?> GetReturnOrderLineDetailsAsync(int orderId, int itemId, string userId, string? language = "en")
    {
        return await _UoW.ReturnOrderRepository.GetQuery()
            .Where(o => o.OrderId == orderId && o.UserId == userId && o.Items != null && o.Items.Any(e=>e.OrderItemId == itemId))
            .ProjectTo<ReturnOrderVM>(_mapper.ConfigurationProvider, new { itemId,userId,language })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> UpdateOrderCreditNoteStatus_API(OdooUpdateReturnOrderCreditLineVM model, string userId,
        string? ip = null)
    {
        try
        {
            await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
            {
                IpAddress = ip,
                UserId = userId,
                Message = $"Enter UpdateOrderCreditNoteStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                Type = "Info",
            });


            var creditNoteId = model?.CreditNoteId;
            var orderByOdooOrder = await _UoW.ReturnOrderRepository.GetQuery()
                .Where(e => creditNoteId == e.OdooCreditNoteId)
                .Include(e=>e.Items)
                .ThenInclude(e=>e.OrderItem)
                .FirstOrDefaultAsync();

            if (orderByOdooOrder != null && model != null)
            {
                orderByOdooOrder.OdooReturnStatus = model.OdooReturnStatus;
                orderByOdooOrder.Status = ReturnStatus.Completed;
                orderByOdooOrder.ReturnedAmount = model.Amount;
                orderByOdooOrder.Note = $"Return Status: {model.OdooReturnStatus.DisplayName()} - Amount {model.Amount}";
                if (orderByOdooOrder.Items != null)
                {
                    foreach (var item in orderByOdooOrder.Items)
                    {
                        item.QuantityApproved = item.QuantityRequested;
                        if (item.OrderItem != null)
                        {
                            item.OrderItem.Returned += item.QuantityApproved;
                            item.OrderItem.PendingReturnable -= item.QuantityApproved;
                            item.OrderItem.Returnable = item.OrderItem.Quantity - item.QuantityApproved;
                            item.OrderItem.AllowToReturn = item.OrderItem.Returnable > 0;
                            item.OrderItem.UpdatedOnUtc = Extantion.AddUtcTime();
                            _UoW.OrderItemRepository.Update(item.OrderItem);
                        }
                    }
                    _UoW.ReturnOrderItemRepository.UpdateRange(orderByOdooOrder.Items);

                }
                
              
                _UoW.ReturnOrderRepository.Update(orderByOdooOrder);
                await _UoW.SaveChangesAsync(false);
                
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ip,
                    UserId = userId,
                    Message = $"Update UpdateOrderCreditNoteStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                    Type = "Success",
                });
                return true;
            }
        }
        catch (Exception e)
        {
            await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
            {
                IpAddress = ip,
                UserId = userId,
                Message = $"Failed UpdateOrderCreditNoteStatus_API:\n  {e.Message}",
                Type = "Error",
            });
        }

        return false;
    }

    public async Task<JqueryDataTablesPagedResults<ReturnOrderDatatable>?> GetReturnRequests(
        JqueryDataTablesParameters table)
    {
        try
        {
            var searchTxt = table.Search.Value;
            return await _UoW.ReturnOrderRepository
                .GetDataTableProjectionAsync<ReturnOrderDatatable>(
                    query: query => query.Where(e =>
                        (
                            e.OrderId!.ToString().ToLower().Contains(searchTxt) ||
                            e.Note!.ToLower().Contains(searchTxt) ||
                            e.Email!.ToLower().Contains(searchTxt) ||
                            e.Mobile!.ToLower().Contains(searchTxt) ||
                            (e.Address == null || e.Address.ToLower().Contains(searchTxt)) ||
                            e.OdooOrderId!.ToLower().Contains(searchTxt))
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

    public event ServiceLoggerEventHandler? ServiceLogger;
}