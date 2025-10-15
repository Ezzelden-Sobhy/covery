using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Tag : EntityBase<int> , ILocalizedName
    {
        public string EnName { get; set; }
        public string ArName { get; set; }

        public ICollection<ProductTag>? Tags { get; set; }
    }
}
