using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM;

public class OdooCancelOrderRequest
{
    public string token { get; set; }
    
    public string order_id { get; set; }
}

public class OdooCancelOrderResponseData
{
    [JsonPropertyName("data")]
    public OdooCancelOrderResponse? Data { get; set; }
    

}
public class OdooCancelOrderResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}