using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Attributes
{
    public class PriceCalculationRequest
    {
        public int ProductId { get; set; }
        public List<int>? SelectedAttributeValueIds { get; set; }

        public string? language { get; set; }

    }
}
