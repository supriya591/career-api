// File: CareerPortalApi/Repositories/CategoryRepository.cs

using CareerPortalApi.Data;
using CareerPortalApi.Models;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CareerPortalApi.Repositories
{
    public class CategoryRepository : BaseRepository, ICategoryRepository
    {
        public CategoryRepository(DapperContext context, ILogger<CategoryRepository> logger)
            : base(context, logger)
        {
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await QueryAsync<Category>("S_GetCategory");
        }

        public async Task<Category?> AddCategoryAsync(string categoryType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_CategoryType", categoryType, DbType.String, ParameterDirection.Input, 100);

            return await QueryFirstOrDefaultAsync<Category>("S_InsCategory", parameters);
        }
    }
}
