using System.ComponentModel.DataAnnotations;

namespace Cogent_Web_Services.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name can't exceed 100 characters")]
        public string Name { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative or zero")]
        public int StockQuantity { get; set; }

        [StringLength(500, ErrorMessage = "Description can't exceed 500 characters")]
        public string Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Url(ErrorMessage = "Please enter a valid image URL")]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; }
    }
}
