namespace Domain.Models.Product
{
    public class Price 
    {
        public decimal? ProductPrice { get; set; }
        public decimal? LowestProductAttributesCombinePrice { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal? ProductCost { get; set; }
        public  bool DisableBuyButton { get; set; }
        public  bool DisableFavlistButton { get; set; }
    }
}
