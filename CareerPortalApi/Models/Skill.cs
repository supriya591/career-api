using System.ComponentModel.DataAnnotations;
namespace CareerPortalApi.Models 
{
    public class Skill 
    {
        public int S_Id { get; set; }
        [Required(ErrorMessage = "Skill name is required.")]
        [StringLength(100, ErrorMessage = "Skill name cannot exceed 100 characters.")] 
        public string SkillName { get; set; } = string.Empty; 
    }
}