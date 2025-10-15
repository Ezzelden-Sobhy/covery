using Application.Service.Interface.CouponStrategy;
using Domain.Models.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation.CouponStrategy
{
    public class TaxExcludedCalculator : ITaxCalculator
    {
        public decimal CalculateTax(decimal totalAfterDiscountNet, decimal taxRate)
        {
            // Calculate tax on the discounted net total
            decimal totalTax = totalAfterDiscountNet * taxRate;
            return totalTax;
        }
    }


}
