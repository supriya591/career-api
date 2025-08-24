using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class Questionnaire
    {
        public int Q_Id { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters.")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mail is required.")]
        [EmailAddress(ErrorMessage = "Invalid mail format.")]
        [StringLength(100, ErrorMessage = "Mail cannot exceed 100 characters.")]
        public string Mail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Questions field is required.")]
        [StringLength(2000, ErrorMessage = "Questions cannot exceed 2000 characters.")]
        public string Questions { get; set; } = string.Empty;
        public DateTime? SubmissionDate { get; set; }
    }
}
