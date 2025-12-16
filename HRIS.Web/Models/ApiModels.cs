#nullable enable
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace HRIS.Web.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
     public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
    public class AiAutoShortlistRequest
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("threshold")]
        public double Threshold { get; set; } = 0.5;
        
        [JsonProperty("max_candidates")]
        public int MaxCandidates { get; set; } = 10;
        
        [JsonProperty("shortlist_reason")]
        public string ShortlistReason { get; set; } = "AI Auto-shortlist";
        
        [JsonProperty("shortlisted_by")]
        public string ShortlistedBy { get; set; } = "system";
    }
    public class CulturalAnalysisRequest
    {
        [JsonProperty("candidate_id")]
        public string CandidateId { get; set; } = string.Empty;
        
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("include_team_analysis")]
        public bool IncludeTeamAnalysis { get; set; } = false;
        
        [JsonProperty("team_members")]
        public List<Dictionary<string, object>> TeamMembers { get; set; } = new List<Dictionary<string, object>>();
    }

  


    public class CulturalFitData
    {
        public string CandidateId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string JobId { get; set; } = string.Empty;
        public CulturalAnalysis Analysis { get; set; } = new CulturalAnalysis();
        public string CompanyCultureSource { get; set; } = string.Empty;
        public bool SavedToDatabase { get; set; }
    }

    public class CulturalAnalysis
    {
        public double OverallCulturalFitScore { get; set; }
        public double RetentionLikelihood { get; set; }
        public double TeamCompatibilityScore { get; set; }
        public double OverallScore { get; set; }
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> PotentialMismatches { get; set; } = new List<string>();
        public List<string> Recommendations { get; set; } = new List<string>();
        public Dictionary<string, double> CulturalDimensionScores { get; set; } = new Dictionary<string, double>();
    }

     public class CulturalFitInfo
    {
        public double? CulturalFitScore { get; set; }
        public double? TeamCompatibilityScore { get; set; }
        public bool AnalysisCompleted { get; set; }
        public string AnalyzedAt { get; set; } = string.Empty;
        public Dictionary<string, object> CulturalFitNotes { get; set; } = new Dictionary<string, object>();
        public double? OverallScore { get; set; }
    }


    public class CulturalFitBatchResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public CulturalFitBatchData Data { get; set; } = new CulturalFitBatchData();
    }

    public class CulturalFitBatchData
    {
        public string JobId { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public int TotalCandidates { get; set; }
        public int SuccessfullyAnalyzed { get; set; }
        public int Failed { get; set; }
        public double AverageCulturalFit { get; set; }
        public double AverageRetentionLikelihood { get; set; }
        public double AverageTeamCompatibility { get; set; }
        public List<CandidateCulturalFitResult> Results { get; set; } = new List<CandidateCulturalFitResult>();
        public string CompanyCultureSource { get; set; } = string.Empty;
    }

    public class CandidateCulturalFitResult
    {
        public string CandidateId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public double CulturalFitScore { get; set; }
        public double RetentionLikelihood { get; set; }
        public double TeamCompatibilityScore { get; set; }
        public double OverallScore { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
    }
    public class JobViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public List<string> PreferredSkills { get; set; } = new List<string>();
        public int MinExperience { get; set; }
        public string EducationRequirements { get; set; } = string.Empty;
        public string Status { get; set; } = "open";
        public int OpenPositions { get; set; } = 1;
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CandidateCount { get; set; }
        
        // Helper properties for display
        public string SalaryRange => SalaryMin > 0 && SalaryMax > 0 
            ? $"${SalaryMin:N0} - ${SalaryMax:N0}" 
            : SalaryMin > 0 ? $"From ${SalaryMin:N0}" 
            : SalaryMax > 0 ? $"Up to ${SalaryMax:N0}" 
            : "Not specified";
            
        public string FormattedCreatedDate => CreatedAt.ToString("MMM dd, yyyy");
        public string FormattedUpdatedDate => UpdatedAt.ToString("MMM dd, yyyy");
        public bool HasPreferredSkills => PreferredSkills?.Count > 0;
        public bool HasRequiredSkills => RequiredSkills?.Count > 0;
        public bool IsOpen => Status?.ToLower() == "open";
    }
    
    
     public class CandidateApiModel
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        
        [JsonProperty("position_applied")]
        public string PositionApplied { get; set; } = string.Empty;
        
        [JsonProperty("experience_years")]
        public int ExperienceYears { get; set; }
        
        [JsonProperty("status")]
        public string Status { get; set; } = "applied";
        
        [JsonProperty("match_score")]
        public double? MatchScore { get; set; }
        
        [JsonProperty("applied_date")]
        public DateTime? AppliedDate { get; set; }
        
        [JsonProperty("skills_found")]
        public List<string> SkillsFound { get; set; } = new List<string>();
        
        [JsonProperty("skills")]
        public List<string> Skills { get; set; } = new List<string>();
        
        // ✅ ADD THIS PROPERTY
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        public double? CulturalFitScore { get; set; }
    }

    public class CandidateCreateRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PositionApplied { get; set; } = string.Empty;
        public string ResumeText { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
        public string JobId { get; set; } = string.Empty;
    }

    public class JobApiModel
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public int MinExperience { get; set; }
        public string Status { get; set; } = "open";
        public int OpenPositions { get; set; } = 1;
        public DateTime CreatedAt { get; set; }
    }
    
}