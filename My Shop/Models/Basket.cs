namespace My_Shop.Models
{
    public class Basket
    {
        public List<BasketItem> BasketItems { get; set; } = new List<BasketItem>();
        public decimal TotalPrice => BasketItems.Sum(b => b.Price);
    }
}
