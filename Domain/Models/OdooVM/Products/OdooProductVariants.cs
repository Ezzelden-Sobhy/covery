using Domain.Models.Base;

namespace Domain.Models.OdooVM;

public class OdooProductVariant : EntityBase<int>
{
    public int OdooProductId { get; set; }
    public int VariantId { get; set; }
  
    public string? SKU { get; set; }
    
    public decimal? Price { get; set; }
    
    public double? QTY { get; set; }
    
    public string? Description { get; set; }
    
    public List<OdooProductVariantLine>? Lines { get; set; }
    public OdooProduct? OdooProduct { get; set; }

}