// Models/CandidateMatchingModels.cs
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace HRIS.Web.Models
{
    // Models/CandidateMatchingModels.cs
    public class CandidateMatchingRequest
    {
        [JsonProperty("JobId")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("CandidateIds")]
        public List<string> CandidateIds { get; set; } = new List<string>();
        
        [JsonProperty("Limit")]
        public int Limit { get; set; } = 50;
        
        [JsonProperty("IncludeDetails")]
        public bool IncludeDetails { get; set; } = true;
        
        [JsonProperty("ExcludeShortlisted")]
        public bool ExcludeShortlisted { get; set; } = true;
        
        // Add this property
        [JsonProperty("FilterByJob")]
        public bool FilterByJob { get; set; } = false;
    }

    public class CandidateMatchingResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        
        [JsonProperty("data")]
        public CandidateMatchingData Data { get; set; } = new CandidateMatchingData();
    }

    public class CandidateMatchingData
    {
        [JsonProperty("job")]
        public MatchingJobInfo Job { get; set; } = new MatchingJobInfo();
        
        [JsonProperty("total_candidates")]
        public int TotalCandidates { get; set; }
        
        [JsonProperty("matched_candidates")]
        public List<MatchedCandidate> MatchedCandidates { get; set; } = new List<MatchedCandidate>();
    }

    public class MatchingJobInfo
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        
        [JsonProperty("department")]
        public string Department { get; set; } = string.Empty;
        
        [JsonProperty("required_skills")]
        public List<string> RequiredSkills { get; set; } = new List<string>();
        
        [JsonProperty("min_experience")]
        public int MinExperience { get; set; }
    }

    public class MatchedCandidate
    {
        [JsonProperty("rank")]
        public int Rank { get; set; }
        
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        
        [JsonProperty("match_score")]
        public decimal? MatchScore { get; set; }
        
        [JsonProperty("match_percentage")]
        public string MatchPercentage { get; set; } = string.Empty;
        
        [JsonProperty("experience_years")]
        public int ExperienceYears { get; set; }
        
        [JsonProperty("position_applied")]
        public string PositionApplied { get; set; } = string.Empty;
        
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;
        
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        
        [JsonProperty("skills")]
        public List<string> Skills { get; set; } = new List<string>();
        
        [JsonProperty("applied_date")]
        public DateTime? AppliedDate { get; set; }
        
        [JsonProperty("screening_notes")]
        public string ScreeningNotes { get; set; } = string.Empty;
        
        // Helper properties for display
        public bool IsShortlisted => Status?.Equals("shortlisted", StringComparison.OrdinalIgnoreCase) == true;
        public string FormattedAppliedDate => AppliedDate?.ToString("MMM dd, yyyy") ?? "N/A";
        public string SkillsDisplay => Skills != null && Skills.Count > 0 ? string.Join(", ", Skills.Take(3)) : "No skills listed";
    }
}