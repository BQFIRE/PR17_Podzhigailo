namespace PR17.Models
{
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Total
        {
            get { return Product.FinalPrice * Quantity; }
        }
    }
}
