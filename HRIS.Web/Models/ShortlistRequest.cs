
using System.Collections.Generic;
using Newtonsoft.Json;
namespace HRIS.Web.Models
{
   
    public class ShortlistRequest
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("candidate_ids")]
        public List<string> CandidateIds { get; set; } = new List<string>();
        
        [JsonProperty("shortlist_reason")]
        public string ShortlistReason { get; set; } = string.Empty;
        
        [JsonProperty("shortlisted_by")]
        public string ShortlistedBy { get; set; } = string.Empty;
        
        [JsonProperty("threshold")]
        public double? Threshold { get; set; }
        
        [JsonProperty("max_candidates")]
        public int? MaxCandidates { get; set; }
    }

   

  
   
}