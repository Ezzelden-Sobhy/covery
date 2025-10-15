using Application.Service.Interface;
using Data.UnitOfWork;
using Domain.Models.Order;

namespace Application.Service.Implementation;

public class ApplayFreeShippingService : IApplayFreeShippingService
{
    private readonly IConfigurationService _configurationService;
    private readonly UnitOfWork _UoW;

    public ApplayFreeShippingService(IConfigurationService configurationService, UnitOfWork unitOfWork)
    {
        _configurationService = configurationService;
        _UoW = unitOfWork;
    }
    public async Task ApplyFreeShippingLogicAsync(Order order, decimal originalDeliveryCharge)
    {
        var (enableFreeShipping, orderTotalExceed) = await _configurationService.GetFreeShippingConfigAsync();

        if (enableFreeShipping && order.Subtotal > orderTotalExceed)
        {
            order.DeliveryPrice = 0;
            order.IsFreeShipping = true;
        }
        else
        {
            order.DeliveryPrice = originalDeliveryCharge;
            order.IsFreeShipping = false;
        }
    }

    //public async Task ApplyFreeShippingLogicAsync(string userId, int orderId, decimal originalDeliveryCharge)
    //{
    //    var order = await _UoW.OrderRepository.GetQuery()
    //        .Where(c => c.Id == orderId && c.CreatedById == userId && !c.Deleted)
    //        .FirstOrDefaultAsync();

    //    if (order == null) return;

    //    var (enableFreeShipping, orderTotalExceed) = await _configurationService.GetFreeShippingConfigAsync();

    //    if (enableFreeShipping && order.Subtotal > orderTotalExceed)
    //    {
    //        order.DeliveryPrice = 0;
    //        order.IsFreeShipping = true;
    //    }
    //    else
    //    {
    //        order.DeliveryPrice = originalDeliveryCharge;
    //    }

    //    order.GrandTotal = order.TotalPriceAfterDiscount + order.VAT + order.DeliveryPrice;

    //    _UoW.OrderRepository.Update(order);
    //}
}
