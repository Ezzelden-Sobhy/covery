using Domain.Models.Base;

namespace Domain.Models.Product
{
    public class ProductRating : EntityBase<int>
    {
        public int ProductId { get; set; }
        
        
        public Product? Product { get; set; }

        public double Star1Rate { get; set; }

        public double Star2Rate { get; set; }

        public double Star3Rate { get; set; }

        public double Star4Rate { get; set; }

        public double Star5Rate { get; set; }
    }
}