using Application.Service.Interface.CouponStrategy;
using Domain.Models.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation.CouponStrategy
{
    public class TaxIncludedCalculator : ITaxCalculator
    {
        public decimal CalculateTax(decimal totalAfterDiscountNet, decimal taxRate)
        {
            // Extract the tax from the discounted net total
            decimal totalTax = totalAfterDiscountNet * (taxRate / (1 + taxRate));
            return totalTax;
        }
    }

}
