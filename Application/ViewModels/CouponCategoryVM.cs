using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class CouponCategoryVM : EntityBase<int>
    {
        public int CategoryId { get; set; }

        public int CouponId { get; set; }
        public string? CategoryName { get; set; }
    }
}
