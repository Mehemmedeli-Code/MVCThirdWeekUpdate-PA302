using System.ComponentModel.DataAnnotations;

namespace MiniProjectMVC.ViewModels
{
    public class CreateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name can be max 100 characters")]
        public string Name { get; set; }
    }
}
