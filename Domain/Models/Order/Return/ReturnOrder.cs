using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Domain.Models.Order.Return;

public class ReturnOrder : EntityBase<int>
{

    public int OrderId { get; set; }
    
    public int? OdooCreditNoteId { get; set; }
    
    public string? OdooOrderId { get; set; }

    
    public Order? Order { get; set; }
    
    public double? ReturnedAmount { get; set; }
    public string Email { get; set; }
    
    public string UserId { get; set; }
    
    public string Mobile { get; set; }
    
    public string? Address { get; set; }
    public ReturnStatus Status { get; set; }
    
    public OdooReturnStatus OdooReturnStatus { get; set; }
    
    public string? Note { get; set; }
    
    public ICollection<ReturnOrderItem>? Items { get; set; }

}


public class ReturnOrderVM
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public double? ReturnedAmount { get; set; }

    
    public int? OdooCreditNoteId { get; set; }
    
    public string? OdooOrderId { get; set; }
    
    public ReturnStatus Status { get; set; }
    
    public OdooReturnStatus OdooReturnStatus { get; set; }
    
    public string? Note { get; set; }
    
    public ICollection<ReturnOrderItemVM>? Items { get; set; }
    
    public DateTime CreatedOnUtc { get; set; } 

        

}


public class ReturnOrderDatatable
{

    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "Odoo CreditNoteId")]
    public int? OdooCreditNoteId { get; set; }
    
    [SearchableString]
    [Sortable]
    [Display(Name = "OrderId")]
    public int? OrderId { get; set; }
    
    [SearchableString]
    [Sortable]
    [Display(Name = "Odoo OrderId")]
    public string? OdooOrderId { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "Status")]
    public ReturnStatus Status { get; set; }
    
    [SearchableString]
    [Sortable]
    [Display(Name = "Odoo Status")]
    public OdooReturnStatus OdooReturnStatus { get; set; }

    
    [SearchableString]
    [Sortable]
    [Display(Name = "Return Item Count")]
    public int ReturnItemCount { get; set; }
    
    
    [SearchableString]
    [Sortable]
    [Display(Name = "Email")]
    public string Email { get; set; }
    
    [SearchableString]
    [Sortable]
    [Display(Name = "UserId")]
    public string UserId { get; set; }
    
    
    [SearchableString]
    [Sortable]
    [Display(Name = "Mobile")]
    public string Mobile { get; set; }
    
    
    [SearchableString]
    [Sortable]
    [Display(Name = "Mobile")]
    public string? Address { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "Note")]
    public string? Note { get; set; }

    [Display(Name = "Created Date")]
    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }
    
    [Display(Name = "Updated Date")]
    [SearchableDateTime]
    [Sortable]
    public DateTime UpdatedOnUtc { get; set; }
}

