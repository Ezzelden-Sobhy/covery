using Domain.Models.Order;

namespace Application.Service.Interface;

public interface IApplayFreeShippingService
{
    Task ApplyFreeShippingLogicAsync(Order order, decimal originalDeliveryCharge);


}
