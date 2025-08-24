using CareerPortalApi.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using CareerPortalApi.Data;
using Dapper; // Required for Dapper extensions
using Microsoft.Data.SqlClient; // For SqlException
using System.Data;
namespace CareerPortalApi.Repositories
{
    public class BaseRepository
    {

        protected readonly DapperContext _context;
        protected readonly ILogger<BaseRepository> _logger; // Add logger for better error reporting

        public BaseRepository(DapperContext context, ILogger<BaseRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string storedProcedureName, object? parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    return await connection.QueryAsync<T>(storedProcedureName, parameters, commandType: commandType);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error executing {StoredProcedureName} (QueryAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw; // Re-throw to be handled by the controller
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing {StoredProcedureName} (QueryAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw;
            }
        }

        protected async Task<T?> QueryFirstOrDefaultAsync<T>(string storedProcedureName, object? parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    return await connection.QueryFirstOrDefaultAsync<T>(storedProcedureName, parameters, commandType: commandType);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error executing {StoredProcedureName} (QueryFirstOrDefaultAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing {StoredProcedureName} (QueryFirstOrDefaultAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw;
            }
        }

        protected async Task<int> ExecuteAsync(string storedProcedureName, object? parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    return await connection.ExecuteAsync(storedProcedureName, parameters, commandType: commandType);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error executing {StoredProcedureName} (ExecuteAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing {StoredProcedureName} (ExecuteAsync). Parameters: {Parameters}", storedProcedureName, parameters?.ToString());
                throw;
            }
        }

    }
}
