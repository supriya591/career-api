using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class Experiencee
    {
        public int E_Id { get; set; }

        [Required(ErrorMessage = "Experience name is required.")]
        [StringLength(50, ErrorMessage = "Experience name cannot exceed 50 characters.")]
        public string Experience { get; set; } = string.Empty; // Renamed 'Experience' to 'ExperienceName' to avoid conflict with class name
    }
}
