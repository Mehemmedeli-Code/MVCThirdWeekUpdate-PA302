using MiniProjectMVC.Models;

namespace MiniProjectMVC.ViewModels
{
    public class ShopVM
    {
        public List<ProductItemVM> Products { get; set; }
        public List<Category> Categories { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }
    }
}
