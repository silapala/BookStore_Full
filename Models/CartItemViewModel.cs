namespace BookStoreFull.Models
{
    public class CartItemViewModel
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
