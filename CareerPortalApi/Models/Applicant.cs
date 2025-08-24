using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class Applicant
    {
        public int AC_Id { get; set; }

        [Required(ErrorMessage = "Job ID is required.")]
        [StringLength(15, ErrorMessage = "Job ID cannot exceed 15 characters.")]
        public string Job_Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters.")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Previous organization cannot exceed 50 characters.")]
        public string? PrevOrg { get; set; }

        [StringLength(200, ErrorMessage = "Previous organization location cannot exceed 200 characters.")]
        public string? PrevOrgLocation { get; set; }

        [StringLength(20, ErrorMessage = "Current CTC cannot exceed 20 characters.")]
        public string? CurrentCTC { get; set; }

        [StringLength(20, ErrorMessage = "Expected CTC cannot exceed 20 characters.")]
        public string? ExpectedCTC { get; set; }

        [Required(ErrorMessage = "Reason for application is required.")]
        [StringLength(2000, ErrorMessage = "Reason cannot exceed 2000 characters.")]
        public string Reason { get; set; } = string.Empty;

        // Binary data for file storage (e.g., VARBINARY(MAX))
        public byte[] Resume { get; set; } = Array.Empty<byte>();

        public byte[]? CoverLetter { get; set; }

        [Required(ErrorMessage = "You must accept the terms and conditions.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms and conditions.")]
        public bool TermsAndConditions { get; set; }

        public DateTime? ApplicationDate { get; set; } // Can be set automatically in DB or code
    }
}
