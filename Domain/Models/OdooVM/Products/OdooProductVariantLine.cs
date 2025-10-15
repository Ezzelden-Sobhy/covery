using Domain.Models.Base;

namespace Domain.Models.OdooVM;

public class OdooProductVariantLine : EntityBase<int>
{
    public int OdooProductVariantId { get; set; }
    public int LineId { get; set; }
  
    public string? AttributeName { get; set; }
    
    public string? ValueName { get; set; }
    
    public int? ValueIds { get; set; }
    
    public double? Lines { get; set; }
    public OdooProductVariant? OdooProductVariant { get; set; }
}