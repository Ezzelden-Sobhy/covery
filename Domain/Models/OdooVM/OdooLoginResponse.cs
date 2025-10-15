using System.Text.Json.Serialization;

namespace Domain.Models.OdooVM
{
 
    public class LoginData
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = null!;
    }
    public class OdooLoginResponse
    {
        [JsonPropertyName("data")]
        public LoginData Data { get; set; } = null!;

        [JsonIgnore]
        public string Token => Data.Token;
    }
}
