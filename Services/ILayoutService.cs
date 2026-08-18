using MiniProjectMVC.Models;

namespace MiniProjectMVC.Services
{
    public interface ILayoutService
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<int> GetProductCountAsync();
    }
}
