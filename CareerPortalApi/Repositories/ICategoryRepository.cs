using CareerPortalApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace CareerPortalApi.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> AddCategoryAsync(string categoryType);
    }
}
