namespace HRIS.Web.Models
{
    public class CandidateSuccessViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = string.Empty;
        public string PositionApplied { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public double? MatchScore { get; set; }
        public string Status { get; set; } = "applied";
        public List<string> SkillsFound { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
        public DateTime? AppliedDate { get; set; }
    }
}