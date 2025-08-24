using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.DTOs
{
    public class CareerCreateDto
    {
        [Required(ErrorMessage = "Job title is required.")]
        [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters.")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Experience ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Experience ID must be a positive integer.")]
        public int Experience_Id { get; set; }

        [Required(ErrorMessage = "Skill ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Skill ID must be a positive integer.")]
        public int Skill_Id { get; set; }

        [Required(ErrorMessage = "Number of openings is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of openings must be at least 1.")]
        public int NoOfOpenings { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
