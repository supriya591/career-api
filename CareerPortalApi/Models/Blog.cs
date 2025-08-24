using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class Blog
    {
        public int Blog_Id { get; set; }

        [Required(ErrorMessage = "Blog title is required.")]
        [StringLength(100, ErrorMessage = "Blog title cannot exceed 100 characters.")]
        public string BlogTitle { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Blog subtitle cannot exceed 100 characters.")]
        public string? BlogSubTitle { get; set; }

        [Required(ErrorMessage = "Posted by is required.")]
        [StringLength(50, ErrorMessage = "Posted by cannot exceed 50 characters.")]
        public string PostedBy { get; set; } = string.Empty;

        public DateTime PostedDate { get; set; } = DateTime.Now; // Defaulted in DB

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive integer.")]
        public int Category_Id { get; set; }

        public string? Category { get; set; } // For joined results from S_GetAdminBlogs

        // These are byte arrays for DB storage. For input, use IFormFile in DTO.
        public byte[]? ImageOrVideo { get; set; }

        [StringLength(200, ErrorMessage = "Hyperlink cannot exceed 200 characters.")]
        [Url(ErrorMessage = "Invalid hyperlink format.")]
        public string? Hyperlink { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

    }
}
