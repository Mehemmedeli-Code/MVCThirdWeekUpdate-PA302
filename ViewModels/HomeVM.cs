using MiniProjectMVC.Models;

namespace MiniProjectMVC.ViewModels
{
    public class HomeVM
    {
        public List<Category> Categories { get; set; }
        public List<ProductItemVM> FeaturedProducts { get; set; }
        public List<ProductItemVM> RecentProducts { get; set; }
    }
}
