using CareerPortalApi.DTOs;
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
    public class BlogsController : ControllerBase
    {
        private readonly IBlogRepository _blogRepository;
        private readonly ILogger<BlogsController> _logger;

        public BlogsController(IBlogRepository blogRepository, ILogger<BlogsController> logger)
        {
            _blogRepository = blogRepository;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Blog>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetBlogs()
        {
            try
            {
                var blogs = await _blogRepository.GetAllActiveBlogsAsync();
                return Ok(blogs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all blog posts.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving blog posts.");
            }
        }

      
      
        [HttpPost]
        [Consumes("multipart/form-data")] // Crucial for file uploads
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddBlog([FromForm] BlogCreateDto blogDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                byte[]? imageOrVideoBytes = null;

                if (blogDto.ImageOrVideo != null && blogDto.ImageOrVideo.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await blogDto.ImageOrVideo.CopyToAsync(memoryStream);
                        imageOrVideoBytes = memoryStream.ToArray();
                    }
                }

                var blog = new Blog
                {
                    BlogTitle = blogDto.BlogTitle,
                    BlogSubTitle = blogDto.BlogSubTitle,
                    PostedBy = blogDto.PostedBy,
                    Description = blogDto.Description,
                    Category_Id = blogDto.Category_Id,
                    ImageOrVideo = imageOrVideoBytes,
                    Hyperlink = blogDto.Hyperlink,
                    EndDate = blogDto.EndDate
                };

                var newBlogId = await _blogRepository.AddBlogAsync(blog);

                if (newBlogId > 0)
                {
                    return StatusCode((int)HttpStatusCode.Created, new
                    {
                        message = "Blog post added successfully.",
                        blog_Id = newBlogId
                    });
                }
                else
                {
                    return BadRequest("Failed to add blog post. Possible reasons: Invalid Category ID, or database issue.");
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign Key Violation for Category_Id
                {
                    return BadRequest("Invalid Category ID provided. Please ensure the category exists.");
                }

                _logger.LogError(sqlEx, "SQL error adding new blog post. Error Number: {ErrorNumber}", sqlEx.Number);
                return StatusCode((int)HttpStatusCode.InternalServerError, "A database error occurred while adding blog post.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new blog post.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred while adding blog post.");
            }
        }
    }
}
