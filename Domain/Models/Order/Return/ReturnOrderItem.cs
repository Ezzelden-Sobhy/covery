using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Domain.Models.Order.Return;

public class ReturnOrderItem : EntityBase<int>
{
    public int ReturnOrderId { get; set; }
    
    public int OrderItemId { get; set; }           // FK to order line
    public int Quantity { get; set; }
    public int QuantityRequested { get; set; }
    public int QuantityApproved { get; set; }
    public decimal UnitPrice { get; set; }         // snapshot
    public string? Reason { get; set; }
    
    public ReturnOrder? ReturnOrder { get; set; }
    public OrderItem? OrderItem { get; set; }
}


public class ReturnOrderItemVM
{
    public int Id { get; set; }
    
    public int ReturnOrderId { get; set; }
    
    public int OrderItemId { get; set; }           // FK to order line
    
    public int Quantity { get; set; }
    
    public int QuantityRequested { get; set; }
    
    public int QuantityApproved { get; set; }
    
    public decimal UnitPrice { get; set; }         // snapshot
    
    public string? Reason { get; set; }
    
    public string? Picture { get; set; }
    
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public List<string>? CategoryName { get; set; }
    public decimal Price { get; set; }
        
    public decimal Tax { get; set; }
    [Display(Name = "Total Price")]
    public decimal TotalItemPrice { get; set; }

    [Display(Name="Combination Values Names")]
    public string? CombinationValuesNames { get; set; }
}