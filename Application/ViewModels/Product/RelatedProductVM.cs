using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class RelatedProductVM : EntityBase<int>
    {
        [DisplayName("Parent Product")]
        public int ParentProductId { get; set; }
        [DisplayName("Related Product")]
        public int RelatedProductId { get; set; }
        [DisplayName("Name")]
        public string? RelatedProductName { get; set; }

    }
}
