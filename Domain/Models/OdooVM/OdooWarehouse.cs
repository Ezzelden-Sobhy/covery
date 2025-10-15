
using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM
{
    public class OdooWarehouse
    {
        [JsonPropertyName("token")]
        public string? Token { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("covery_id")]
        public int? CoveryId { get; set; }

        [JsonPropertyName("id")]
        public int? Id { get; set; }
        [JsonPropertyName("type")]
        public OperationType OperationType { get; set; }
    }
}
