using System;
using System.Collections.Generic;

namespace HRIS.Web.Models
{
    public class CulturalFitViewModel
    {
        public string SelectedJobId { get; set; }
        public string SelectedJobTitle { get; set; }
        public double MinCulturalFit { get; set; } = 0.3;
        
        public List<JobApiModel> AvailableJobs { get; set; } = new List<JobApiModel>();
        public List<ShortlistedCandidateWithCulturalFit> Candidates { get; set; } = new List<ShortlistedCandidateWithCulturalFit>();
        public List<ShortlistedCandidateWithCulturalFit> UnanalyzedCandidates { get; set; } = new List<ShortlistedCandidateWithCulturalFit>();
        public List<ShortlistedCandidateWithCulturalFit> AnalyzedCandidates { get; set; } = new List<ShortlistedCandidateWithCulturalFit>();
        
        public int TotalCandidates { get; set; }
        public int UnanalyzedCount { get; set; }
        public int AnalyzedCount { get; set; }
        
        // For batch analysis
        public List<string> SelectedCandidateIds { get; set; } = new List<string>();
    }
}