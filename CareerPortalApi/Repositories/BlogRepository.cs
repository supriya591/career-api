using CareerPortalApi.Data;
using CareerPortalApi.Models;
using Dapper;
using System.Data;

namespace CareerPortalApi.Repositories
{
    public class BlogRepository : BaseRepository, IBlogRepository
    {
        public BlogRepository(DapperContext context, ILogger<BlogRepository> logger)
           : base(context, logger)
        {
        }

        public async Task<IEnumerable<Blog>> GetAllActiveBlogsAsync()
        {
            return await QueryAsync<Blog>("S_GetAdminBlogs");
        }

        public async Task<int> AddBlogAsync(Blog blog)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_BlogTitle", blog.BlogTitle, DbType.String, ParameterDirection.Input, 100);
            parameters.Add("@P_BlogSubTitle", blog.BlogSubTitle, DbType.String, ParameterDirection.Input, 100);
            parameters.Add("@P_PostedBy", blog.PostedBy, DbType.String, ParameterDirection.Input, 50);
            parameters.Add("@P_Description", blog.Description, DbType.String, ParameterDirection.Input, -1); // NVARCHAR(MAX)
            parameters.Add("@P_Category_Id", blog.Category_Id, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@P_ImageOrVideo", blog.ImageOrVideo, DbType.Binary, ParameterDirection.Input, -1); // VARBINARY(MAX)
            parameters.Add("@P_Hyperlink", blog.Hyperlink, DbType.String, ParameterDirection.Input, 200);
            parameters.Add("@P_EndDate", blog.EndDate, DbType.Date, ParameterDirection.Input);

            // Assuming stored procedure returns the Blog_Id
            var newId = await QueryFirstOrDefaultAsync<int?>("S_InsAdminBlog", parameters);
            return newId ?? 0; // Return 0 if insertion fails or ID not returned
        }
    }
}
