using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM;

public class OdooReturnOrderRequest
{
    public string token { get; set; }
    
    public string order_id { get; set; }
    public List<OdooReturnOrderProductRequest>? products { get; set; }
}


public class OdooReturnOrderProductRequest
{
    public int product_id { get; set; }
    public int quantity { get; set; }
}

public class OdooReturnOrderResponseData
{
    [JsonPropertyName("data")]
    public OdooReturnOrderResponse? Data { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}

public class OdooReturnOrderResponse
{
    [JsonPropertyName("credit_note_id")]
    public int? CreditNoteId { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}