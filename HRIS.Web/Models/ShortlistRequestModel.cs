// Models/ShortlistRequestModel.cs
using System.Collections.Generic;
using Newtonsoft.Json;
namespace HRIS.Web.Models
{
    public class ShortlistRequestModel
    {
        public string JobId { get; set; }
        public List<string> CandidateIds { get; set; }
        public string ShortlistReason { get; set; } = "Manual shortlist";
        public string ShortlistedBy { get; set; } = "recruiter";
        public double Threshold { get; set; } = 0.5;
        public int MaxCandidates { get; set; } = 10;
    }
   

    public class ShortlistResponse
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("job_title")]
        public string JobTitle { get; set; } = string.Empty;
        
        [JsonProperty("threshold_used")]
        public double ThresholdUsed { get; set; }
        
        [JsonProperty("total_candidates_considered")]
        public int TotalCandidatesConsidered { get; set; }
        
        [JsonProperty("qualified_candidates")]
        public int QualifiedCandidates { get; set; }
        
        [JsonProperty("shortlisted_count")]
        public int ShortlistedCount { get; set; }
        
        [JsonProperty("shortlisted_candidates")]
        public List<ShortlistedCandidate> ShortlistedCandidates { get; set; } = new List<ShortlistedCandidate>();
    }

    public class ShortlistedCandidate
    {
        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("match_score")]
        public double MatchScore { get; set; }
        
        [JsonProperty("rank")]
        public int Rank { get; set; }
    }
    public class AutoShortlistRequestModel
    {
        public string JobId { get; set; }
        public double Threshold { get; set; } = 0.65;
        public int MaxCandidates { get; set; } = 10;
    }
}