using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public interface IBlogRepository
    {
        Task<IEnumerable<Blog>> GetAllActiveBlogsAsync();
        Task<int> AddBlogAsync(Blog blog);
    }
}
