using MiniProjectMVC.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniProjectMVC.ViewModels
{
    public class UpdateProductVM
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name can be max 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "SKU is required")]
        [MaxLength(100, ErrorMessage = "SKU can be max 100 characters")]
        public string SKU { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        //movcud sekil
        public string? Image { get; set; }

        //yeni sekil (mecburi deyil)
        public IFormFile? Photo { get; set; }

        public List<Category>? Categories { get; set; }
    }
}
