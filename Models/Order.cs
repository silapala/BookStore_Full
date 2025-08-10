using System.ComponentModel.DataAnnotations;

namespace BookStoreFull.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public decimal Total { get; set; }

        public List<OrderItem>? Items { get; set; }
    }
}
