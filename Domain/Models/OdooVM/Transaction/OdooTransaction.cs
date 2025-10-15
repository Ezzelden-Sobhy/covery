using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Domain.Models.OdooVM.Transaction;

public class OdooTransaction : EntityBase<int>
{
    public string? UserId { get; set; }
    
    public int? WarehouseId { get; set; }
    
    public int? ProductId { get; set; }
    
    public int? VariantId { get; set; }
    
    public int? Quantity { get; set; }
       
    public string? IpAddress { get; set; }
    public string? Message { get; set; }
    public string? Type { get; set; }

    public ApplicationUser? User { get; set; }
}

public class OdooTransactionViewModel
{

    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "WarehouseId")]
    public string? WarehouseId { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "ProductId")]
    public string? ProductId { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "VariantId")]
    public string? VariantId { get; set; }

    [SearchableString]
    [Display(Name = "Quantity")]
    [Sortable]
    public string? Quantity { get; set; }

    [SearchableString]
    [Display(Name = "Message")]
    [Sortable]
    public string? Message { get; set; }
    
    [SearchableString]
    [Display(Name = "Email")]
    [Sortable]
    public string? Email { get; set; }
    
    [SearchableString]
    [Display(Name = "Email")]
    [Sortable]
    public string? FullName { get; set; }
    
    [SearchableString]
    [Display(Name = "Email")]
    [Sortable]
    public string? Type { get; set; }
    
    [SearchableString]
    [Display(Name = "Email")]
    [Sortable]
    public string? IpAddress { get; set; }

    [Display(Name = "Created Date")]
    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }
}


public class OdooTransactionAddViewModel {

    public string? Type { get; set; }
    public string? UserId { get; set; }
    
    public string? IpAddress { get; set; }
    
    public int? WarehouseId { get; set; }
    
    public int? ProductId { get; set; }
    
    public int? VariantId { get; set; }
    
    public int? Quantity { get; set; }
       
    public string? Message { get; set; }
   

}
