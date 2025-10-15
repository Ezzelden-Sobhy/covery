using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM
{
    public class OdooUser
    {

        [JsonPropertyName("customer_id")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("covery_id")]
        public int? CoveryId { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone")]
        public string? Mobile { get; set; }

        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("type")]
        public OperationType OperationType { get; set; }
    }
}
