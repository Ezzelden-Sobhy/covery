using Application.Service.Interface.CouponStrategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation.CouponStrategy
{
    public class TaxCalculatorFactory
    {
        public ITaxCalculator GetTaxCalculator(bool isTaxIncluded)
        {
            return isTaxIncluded ? new TaxIncludedCalculator() : new TaxExcludedCalculator();
        }
    }

}
