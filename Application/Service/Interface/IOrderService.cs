using Application.DTO.Order;
using Application.Helper;
using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Order;
using Domain.Models.Order;
using Domain.Models.Order.Return;
using Domain.Models.Paymob;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IOrderService : IService
    {
         public  Task<ResponseModel> ConfirmOrderAsync(int orderId, int addressId, PaymentType paymentType, string language, string userId);
         public Task<ResponseModel> CreateOrderFromCartAsync(string userId , int cartId);
        public Task<OrderDto> GetOrderAsync(string userId, string? language = null);
        public Task<ServiceResult> AddAddressToOrderAsync(int orderId, int userAddressId, string userId);
        public Task<Order?> GetUserOrderAsync(string userId, int orderId);
        public Task<JqueryDataTablesPagedResults<OrderDataTable>> GetDataTableAsync(JqueryDataTablesParameters table, OrderFilterVM? filterVM);
        public Task<Order> GetByIdAndClient(int orderId, string userId);
        public Task<OrderVM> GetOrderDetailsAsync(int Id, string language = "en", string? userId = null);
        public Task<OrderVM> GetOrderDetailsForReturnAsync(int Id, string language = "en", string? userId = null);
        public Task<IEnumerable<UserOrdersVM>> GetMyOrdersAsync(string userId, string? language = null);

        public Task UpdateByOdooIdAndOdooCancelStatus(string odooOrderId, bool cancelStatus);
        
        public Task<bool> UpdateStatusAsync(int orderId, string? userId, OrderStatus orderStatus);
        Task<bool> ProcessSuccessfulPayment(Order order, PaymobCallback callback);
        Task ProcessFailedPayment(Order order, PaymobCallback callback);
        Task<Order?> GetOrderForCallback(int orderId);

    }
}
