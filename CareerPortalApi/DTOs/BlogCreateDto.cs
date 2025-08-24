using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.DTOs
{
    public class BlogCreateDto
    {
        [Required(ErrorMessage = "Blog title is required.")]
        [StringLength(100, ErrorMessage = "Blog title cannot exceed 100 characters.")]
        public string BlogTitle { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Blog subtitle cannot exceed 100 characters.")]
        public string? BlogSubTitle { get; set; }

        [Required(ErrorMessage = "Posted by is required.")]
        [StringLength(50, ErrorMessage = "Posted by cannot exceed 50 characters.")]
        public string PostedBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive integer.")]
        public int Category_Id { get; set; }

        // Optional file upload
        public IFormFile? ImageOrVideo { get; set; }

        [StringLength(200, ErrorMessage = "Hyperlink cannot exceed 200 characters.")]
        [Url(ErrorMessage = "Invalid hyperlink format.")]
        public string? Hyperlink { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
