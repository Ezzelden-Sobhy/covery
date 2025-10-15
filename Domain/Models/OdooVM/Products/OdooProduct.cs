
using System.Text.Json.Serialization;
using Domain.Models.Base;

namespace Domain.Models.OdooVM
{
    public class OdooProduct :  EntityBase<int>
    {
        
        [JsonPropertyName("template_id")]
        public int OdooProductId { get; set; } 
        
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("ArName")]
        public string? ArName { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("category")]
        public string? CategoryName { get; set; }
        
        [JsonPropertyName("category_id")]
        public int? CategoryId { get; set; }

        public ICollection<OdooProductVariant>? Variants { get; set; }

    }
}
