using Domain.Models;
using Domain.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Product
{
    public class ProductReviewVM : EntityBase<int>
    {
        public int ProductId { get; set; }
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; }

        [Required(ErrorMessage = "Please write a review.")]
        public string Note { get; set; }

        public double Rate { get; set; }
        public bool IsApproved { get; set; }
    }
}
