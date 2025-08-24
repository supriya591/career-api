using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class CountryCode
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Country name is required.")]
        [StringLength(100, ErrorMessage = "Country name cannot exceed 100 characters.")]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country code is required.")]
        [StringLength(20, ErrorMessage = "Country code cannot exceed 20 characters.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISO code is required.")]
        [StringLength(5, ErrorMessage = "ISO code cannot exceed 5 characters.")]
        public string Iso { get; set; } = string.Empty;
    }
}
