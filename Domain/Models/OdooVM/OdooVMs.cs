using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM
{
    public class OdooVMs
    {
        [JsonPropertyName("jsonrpc")]
        public string? Jsonrpc { get; set; }
        [JsonPropertyName("params")]
        public object? Params { get; set; }
    }
    public class OdooLoginRequest
    {
        [JsonPropertyName("db")]
        public string DB { get; set; }
        [JsonPropertyName("login")]
        public string Login { get; set; }
        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
