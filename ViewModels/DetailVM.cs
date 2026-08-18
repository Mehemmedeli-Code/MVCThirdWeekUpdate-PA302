using MiniProjectMVC.Models;

namespace MiniProjectMVC.ViewModels
{
    public class DetailVM
    {
        public Product Product { get; set; }
        public List<ProductItemVM> RelatedProducts { get; set; }
    }
}
