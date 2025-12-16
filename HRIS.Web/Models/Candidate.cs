// Models/Candidate.cs
using System.ComponentModel.DataAnnotations;

namespace HRIS.Web.Models
{
    public class Candidate
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;
        
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Resume text is required")]
        public string ResumeText { get; set; } = string.Empty;
        
        public string Skills { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public double? ScreeningScore { get; set; }
        public string ScreeningResult { get; set; } = string.Empty;
        public string SkillsFound { get; set; } = string.Empty;
        public string Status { get; set; } = "Applied";
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        
        public int? JobId { get; set; }
        public virtual Job Job { get; set; } = new Job();
    }
}