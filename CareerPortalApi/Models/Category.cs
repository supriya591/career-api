using System.ComponentModel.DataAnnotations;

namespace CareerPortalApi.Models
{
    public class Category
    {
      public int C_Id { get; set; } 
        [Required(ErrorMessage = "Category type is required.")]
            [StringLength(100, ErrorMessage = "Category type cannot exceed 100 characters.")]
        public string CategoryType { get; set; } = string.Empty; 
}
}
