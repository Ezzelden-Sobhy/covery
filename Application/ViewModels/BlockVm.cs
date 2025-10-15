using Domain.Models.Constants;
using Newtonsoft.Json;

namespace Application.ViewModels
{

    public class BlockVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Content { get; set; }
    }
}
