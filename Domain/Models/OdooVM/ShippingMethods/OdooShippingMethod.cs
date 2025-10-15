using System.Text.Json.Serialization;
using Domain.Models.Base;

namespace Domain.Models.OdooVM.ShippingMethods;

public class OdooShippingMethod :  EntityBase<int>
{
    [JsonPropertyName("id")]
    public int OdooShippingId { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("ArName")]
    public string? ArName { get; set; }
    [JsonPropertyName("fixed_price")]
    public double FixedPrice { get; set; }
}

