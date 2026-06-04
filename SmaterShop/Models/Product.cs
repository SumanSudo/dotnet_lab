using System.ComponentModel.DataAnnotations;

namespace SmaterShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product description is required.")]
        public string Description { get; set; } = string.Empty;

        [Range(0, 100)]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "Price field is required.")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
    }
}