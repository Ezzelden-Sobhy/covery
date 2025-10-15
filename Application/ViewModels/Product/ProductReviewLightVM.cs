using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductReviewLightVM
    {
        public string?  FullName { get; set; }
        public string? Picture { get; set; }
        public string? Note { get; set; }
        public double Rate { get; set; }
        public string CreatedOnUtc { get; set; } 
    }
}
