using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HRIS.Web.Models
{
    public class Job
    {
        public int Id { get; set; }  // Note: Database uses GUID, but C# uses int
        
        [Required(ErrorMessage = "Job title is required")]
        public string Title { get; set; } = string.Empty;
        
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;  // Not in DB
        public string EmploymentType { get; set; } = string.Empty;  // Not in DB
        public decimal SalaryRangeMin { get; set; }  // Not in DB
        public decimal SalaryRangeMax { get; set; }  // Not in DB
        
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;
        
        public string RequiredSkills { get; set; } = string.Empty;
        public int MinExperience { get; set; }
        
        // Change IsActive to Status to match database
        public string Status { get; set; } = "open";  // Matches DB 'status' column
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
    }
}