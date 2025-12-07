using System.ComponentModel.DataAnnotations;

namespace BookstoreManager.Models
{
    public class Book : CreateRegisterBase
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 99999.99)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 99999)]
        public int Stock { get; set; }
    }
}
