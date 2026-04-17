namespace PR17.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int DiscountPercent { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public double Rating { get; set; }
        public ProductType ProductType { get; set; }
        public bool IsFrozen { get; set; }
        public string ImagePath { get; set; }

        public decimal FinalPrice
        {
            get { return Price - (Price * DiscountPercent / 100m); }
        }
    }
}
