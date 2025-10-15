using System.Text.Json.Serialization;
using Domain.Models.Base;

namespace Domain.Models.OdooVM;

public class OdooProductAttribute: EntityBase<int>
{
    public int OdooId { get; set; }
    public string Name { get; set; }
    public string? ArName { get; set; }
    
    [JsonPropertyName("values")]
    public ICollection<OdooProductAttributeValue>? Values { get; set; }
}

public class OdooProductAttributeValue: EntityBase<int>
{
    public int OdooProductAttributeId { get; set; }
    public int OdooValueId { get; set; }
    public string Name { get; set; }
    public string? ArName { get; set; }

    public OdooProductAttribute? OdooProductAttribute { get; set; }
}

