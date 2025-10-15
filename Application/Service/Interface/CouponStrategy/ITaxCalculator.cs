using Domain.Models.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface.CouponStrategy
{
    public interface ITaxCalculator
    {
        decimal CalculateTax(decimal totalAfterDiscountNet, decimal taxRate);
    }
}
