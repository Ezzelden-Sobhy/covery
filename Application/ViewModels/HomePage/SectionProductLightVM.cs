namespace Application.ViewModels.HomePage
{
    public class SectionProductLightVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public List< string>? CategoryName { get; set; }
        public decimal? ProductPrice { get; set; }
        public decimal? OldPrice { get; set; }
        public bool IsFavorite { get; set; }
        public bool AvailableInStock { get; set; }
        public bool IsInCart { get; set; }
        public bool HasProductAttributesCombine { get; set; }
        public double Rating { get; set; }
        public bool DisableBuyButton { get; set; }
        public bool DisableFavlistButton { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public int DisplayOrder { get; set; }
    }
}
