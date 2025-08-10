using System.ComponentModel.DataAnnotations;

namespace BookStoreFull.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        [Required]
        public string? Author { get; set; }

        [Range(0, 9999)]
        public decimal Price { get; set; }

        public string? Genre { get; set; }
    }
}
