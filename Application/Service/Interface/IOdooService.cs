using Domain.Models;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.ShippingMethods;
using Domain.Models.Order;
using Domain.Models.Order.Return;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IOdooService
    {
        public Task SendSQS(string message, OperationType type);
        public Task PushSQSNotification(OperationType type);
        public Task<bool> CancelOrderInOdoo(string odooOrderId);
        public Task<(bool, int?, string?)> ReturnOrderInOdoo(string odooOrderId, List<ReturnOrderItem> returnOrderItems, List<OrderItem> orderItems);
        public Task<string?> Login();
        public Task<List<OdooProductAttributeVM>?> GetAttributesFromOdoo();
        public Task<List<OdooProductVM>?> GetProductsFromOdoo();
        public Task<List<OdooCategoryVM>?> GetCategoriesFromOdoo();
        
        public Task<bool> GetShippingMethods_API(string? userId, string? ipAddress);

        
        public Task<bool> UpdateAttributesFromOdooInDB();
        public Task<bool> UpdateProductsFromOdooInDB();
        public Task<bool> UpdateCategoryFromOdooInDB();
        
        
        public Task<(bool result, OdooCustomerResponse? data)> SendCustomerToOdoo(ApplicationUser user);
        public Task<(bool result, OdooOrderResponse? data)> SendOrderToOdoo(int orderId);
        Task<(bool result, OdooCustomerResponse? data)> SendCustomerOrEditToOdoo(string userId, int sateId);



        public Task<bool> UpdateCategoriesFromOdooInDB_API(List<OdooCategoryVM>? model, string? userId, string? ipAddress);
        public Task<bool> UpdateProductsFromOdooInDB_API(List<OdooProductVM>? model, string? userId, string? ipAddress);
        public Task<bool> UpdateOrderStatus_API(OdooUpdateOrderVM model,string? userId, string? ipAddress);
        public Task<bool> UpdateWarehouseProductVariantsFromOdooInDB_API(List<OdooWarehouseProductVariantVM>? model, string? userId, string? ipAddress);
        public Task<List<OdooWarehouseProductVariantWithQuantityResponseVM>> CheckWarehouseProductVariantWithQuantities_API(List<OdooWarehouseProductVariantWithQuantityVM>? model, string? userId, string? ipAddress);
        public Task<bool> UpdateAttributesFromOdooInDB_API(List<OdooProductAttributeVM>? model, string? userId, string? ipAddress);
        
        public Task<bool> UpdateProductVariantsFromOdooInDB_API(List<OdooProductVariantVM>? model, string? userId, string? ipAddress);
        
        
        
        
        
        public Task<JqueryDataTablesPagedResults<OdooProductAttributeDTVM>> GetAttributesDataTableAsync(JqueryDataTablesParameters table);
        public Task<JqueryDataTablesPagedResults<OdooProductAttributeValueDTVM>> GetAttributeValuesDataTableAsync(JqueryDataTablesParameters table, int id) ;
        
        
        public Task<JqueryDataTablesPagedResults<OdooProductDTVM>> GetProductsDataTableAsync(JqueryDataTablesParameters table);
        public Task<JqueryDataTablesPagedResults<OdooProductVariantDTVM>> GetProductVariantsDataTableAsync(JqueryDataTablesParameters table, int odooProductId);
        public Task<JqueryDataTablesPagedResults<OdooProductVariantLineDTVM>> GetProductVariantLinesDataTableAsync(JqueryDataTablesParameters table, int odooProductId, int variantId);


        
        public Task<JqueryDataTablesPagedResults<OdooCategoryDTVM>> GetCategoriesDataTableAsync(JqueryDataTablesParameters table);
        public Task<JqueryDataTablesPagedResults<OdooShippingMethodDTVM>> GetShippingMethodsDataTableAsync(JqueryDataTablesParameters table);
        
        
        public Task<bool> UpdateProductsPictureFromOdooInDB_API(string? userId, string? ipAddress, int? odooProductId = null);
        
        
        public Task<bool> UpdateShippingMethodFromOdooInDB_API(OdooShippingMethodVM model, string? userId, string? ipAddress);




    }
}
