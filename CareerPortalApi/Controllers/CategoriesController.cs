using CareerPortalApi.Models;
using CareerPortalApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace CareerPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategoryRepository categoryRepository, ILogger<CategoriesController> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all category entries.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Category>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _categoryRepository.GetAllCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all category entries.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving categories.");
            }
        }

        /// <summary>
        /// Adds a new category entry.
        /// </summary>
        /// <param name="category">The category type to add. (e.g., {"categoryType": "Product Updates"})</param>
        [HttpPost]
        [ProducesResponseType(typeof(Category), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newCategory = await _categoryRepository.AddCategoryAsync(category.CategoryType);
                if (newCategory == null)
                {
                    return StatusCode((int)HttpStatusCode.InternalServerError, "Category entry could not be added. Unknown issue.");
                }

                return CreatedAtAction(nameof(GetCategories), new { id = newCategory.C_Id }, newCategory);
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 50000) // Custom error from SQL (e.g., RAISERROR)
                {
                    return Conflict(sqlEx.Message);
                }

                _logger.LogError(sqlEx, "SQL error adding new category entry. Error Number: {ErrorNumber}", sqlEx.Number);
                return StatusCode((int)HttpStatusCode.InternalServerError, "A database error occurred while adding category.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new category entry.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}
