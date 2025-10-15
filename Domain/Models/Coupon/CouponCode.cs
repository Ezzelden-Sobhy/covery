using Domain.Models.Base;
using Domain.Models.Cart;
using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Domain.Models.Coupon
{
    public class CouponCode : EntityBase<int>
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Coupon Type")]
        [Required(ErrorMessage = "This {0} field is required")]
        public CouponType CouponType { get; set; }

        [Display(Name = "Use Max Discount")]
        public bool UseMaxDiscount { get; set; }

        [DisplayName("Discount Percentage")]
        [Required(ErrorMessage = "This {0} field is required")]
        [RegularExpression(@"^\s*(?=.*[1-9])\d*(?:\.\d{1,2})?\s*$", ErrorMessage = "The field {0} must be a number.")]
        public double DiscountPercentage { get; set; }

        [Display(Name = "Maximum Discount Amount")]
        [RequiredIf("UseMaxDiscount == true", ErrorMessage = "*")]
        [RegularExpression(@"^\s*(?=.*[1-9])\d*(?:\.\d{1,2})?\s*$", ErrorMessage = "The field {0} must be a number.")]
        public decimal? MaximumDiscountAmount { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Code")]
        public string Code { get; set; }

        [Display(Name = "Start Date")]
        [UIHint("Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        [UIHint("Date")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Times Used")]
        [DefaultValue(0)]
        public int TimesUsed { get; set; }

        [Display(Name = "Active")]
        public bool Active { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [Display(Name = "Limitation Type")]
        public LimitationType LimitationType { get; set; }

        [Display(Name = "Times")]
        [RequiredIf("LimitationType == 1 || LimitationType == 2", ErrorMessage = "*")]
        public int? Times { get; set; }

        public ICollection<CouponCodeWithCategory>? CouponCodeWithCategories { get; set; }
        public ICollection<CouponCodeWithProduct>?  CouponCodeWithProducts { get; set; }
        public ICollection<Domain.Models.Cart.Cart>? Carts { get; set; }
        public ICollection<Domain.Models.Order.Order>? Orders { get; set; }



    }






    public enum CouponType
    {
        [Display(Name = "Assigned To Order")]
        AssignedToOrder,
        [Display(Name = "Assigned To Category")]
        AssignedToCategory,
        [Display(Name = "Assigned To Product")]
        AssignedToProduct 
    }



    public enum LimitationType
    {
        [Display(Name = "Unlimited")]
        Unlimited ,
        [Display(Name = "Number of times only")]
        NTimesOnly,
        [Display(Name = "Number of times Per Customer")]
        NTimesPerCustomer,
    }




}
