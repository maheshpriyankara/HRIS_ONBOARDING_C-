using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace HRIS.Web.Models
{
    // Cultural Fit Analysis Models
    public class CulturalFitAnalysisRequest
    {
        [JsonProperty("candidate_id")]
        public string CandidateId { get; set; } = string.Empty;
        
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("include_team_analysis")]
        public bool IncludeTeamAnalysis { get; set; }
        
        [JsonProperty("team_members")]
        public List<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }

    public class TeamMember
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        
        [JsonProperty("cultural_profile")]
        public Dictionary<string, double> CulturalProfile { get; set; } = new Dictionary<string, double>();
    }

    public class BatchCulturalAnalysisRequest
    {
        [JsonProperty("candidate_ids")]
        public List<string> CandidateIds { get; set; } = new List<string>();
        
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("include_team_analysis")]
        public bool IncludeTeamAnalysis { get; set; } = false;
    }

    public class CulturalDimension
    {
        [JsonProperty("dimension")]
        public string DimensionName { get; set; } = string.Empty;
        
        [JsonProperty("candidate_score")]
        public double CandidateScore { get; set; }
        
        [JsonProperty("company_score")]
        public double CompanyScore { get; set; }
        
        [JsonProperty("match_score")]
        public double MatchScore { get; set; }
        
        [JsonProperty("alignment")]
        public string Alignment { get; set; } = string.Empty;
    }

    public class CulturalMismatch
    {
        [JsonProperty("dimension")]
        public string Dimension { get; set; } = string.Empty;
        
        [JsonProperty("candidate_value")]
        public double CandidateValue { get; set; }
        
        [JsonProperty("company_value")]
        public double CompanyValue { get; set; }
        
        [JsonProperty("gap")]
        public double Gap { get; set; }
        
        [JsonProperty("severity")]
        public string Severity { get; set; } = string.Empty;
        
        [JsonProperty("suggestion")]
        public string Suggestion { get; set; } = string.Empty;
    }

    public class CulturalStrength
    {
        [JsonProperty("dimension")]
        public string Dimension { get; set; } = string.Empty;
        
        [JsonProperty("candidate_strength")]
        public double CandidateStrength { get; set; }
        
        [JsonProperty("company_alignment")]
        public double CompanyAlignment { get; set; }
        
        [JsonProperty("synergy")]
        public double Synergy { get; set; }
    }

    public class CulturalFitAnalysisResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        
        [JsonProperty("data")]
        public CulturalFitAnalysisData Data { get; set; } = new CulturalFitAnalysisData();
    }

    public class CulturalFitAnalysisData
    {
        [JsonProperty("candidate_id")]
        public string CandidateId { get; set; } = string.Empty;
        
        [JsonProperty("candidate_name")]
        public string CandidateName { get; set; } = string.Empty;
        
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("analysis")]
        public CulturalAnalysisResult Analysis { get; set; } = new CulturalAnalysisResult();
        
        [JsonProperty("company_culture_source")]
        public string CompanyCultureSource { get; set; } = string.Empty;
        
        [JsonProperty("saved_to_database")]
        public bool SavedToDatabase { get; set; }
    }

    public class CulturalAnalysisResult
    {
        [JsonProperty("candidate_name")]
        public string CandidateName { get; set; } = string.Empty;
        
        [JsonProperty("analysis_timestamp")]
        public DateTime AnalysisTimestamp { get; set; }
        
        [JsonProperty("overall_cultural_fit_score")]
        public double OverallCulturalFitScore { get; set; }
        
        [JsonProperty("team_compatibility_score")]
        public double TeamCompatibilityScore { get; set; }
        
        [JsonProperty("retention_likelihood")]
        public double RetentionLikelihood { get; set; }
        
        [JsonProperty("overall_score")]
        public double OverallScore { get; set; }
        
        [JsonProperty("cultural_dimensions")]
        public Dictionary<string, CulturalDimension> CulturalDimensions { get; set; } = new Dictionary<string, CulturalDimension>();
        
        [JsonProperty("potential_mismatches")]
        public List<CulturalMismatch> PotentialMismatches { get; set; } = new List<CulturalMismatch>();
        
        [JsonProperty("strengths")]
        public List<CulturalStrength> Strengths { get; set; } = new List<CulturalStrength>();
        
        [JsonProperty("recommendations")]
        public List<string> Recommendations { get; set; } = new List<string>();
        
        [JsonProperty("onboarding_suggestions")]
        public List<string> OnboardingSuggestions { get; set; } = new List<string>();
    }

    public class BatchCulturalAnalysisResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        
        [JsonProperty("data")]
        public BatchCulturalAnalysisData Data { get; set; } = new BatchCulturalAnalysisData();
    }

    public class BatchCulturalAnalysisData
    {
        [JsonProperty("summary")]
        public BatchAnalysisSummary Summary { get; set; } = new BatchAnalysisSummary();
        
        [JsonProperty("top_candidates")]
        public List<CulturalAnalysisResult> TopCandidates { get; set; } = new List<CulturalAnalysisResult>();
        
        [JsonProperty("all_results")]
        public List<dynamic> AllResults { get; set; } = new List<dynamic>();
    }

    public class BatchAnalysisSummary
    {
        [JsonProperty("total_candidates")]
        public int TotalCandidates { get; set; }
        
        [JsonProperty("successfully_analyzed")]
        public int SuccessfullyAnalyzed { get; set; }
        
        [JsonProperty("failed_analysis")]
        public int FailedAnalysis { get; set; }
        
        [JsonProperty("average_cultural_fit_score")]
        public double AverageCulturalFitScore { get; set; }
        
        [JsonProperty("saved_to_database")]
        public int SavedToDatabase { get; set; }
    }

    // Shortlisted Candidate with Cultural Fit
   public class ShortlistedCandidateWithCulturalFit
    {
        public string ShortlistId { get; set; } = string.Empty;
        public string CandidateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;  // Add this
        public string Email { get; set; } = string.Empty;
        public string PositionApplied { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public double MatchScore { get; set; }
        public int ShortlistRank { get; set; }
        public string ShortlistedAt { get; set; } = string.Empty;
        public string ShortlistedBy { get; set; } = string.Empty;
        public string ShortlistReason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        
        // Make sure this property exists
        public CulturalFitInfo CulturalFit { get; set; } = new CulturalFitInfo();
        
        // Add this property to match the API response
        public string CandidateName { get; set; } = string.Empty;
    }


    public class CulturalFitCandidatesResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        
        [JsonProperty("data")]
        public CulturalFitCandidatesData Data { get; set; } = new CulturalFitCandidatesData();
    }

    public class CulturalFitCandidatesData
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; } = string.Empty;
        
        [JsonProperty("min_cultural_fit")]
        public double MinCulturalFit { get; set; }
        
        [JsonProperty("total_candidates")]
        public int TotalCandidates { get; set; }
        
        [JsonProperty("candidates")]
        public List<ShortlistedCandidateWithCulturalFit> Candidates { get; set; } = new List<ShortlistedCandidateWithCulturalFit>();
    }

    // Train Model Request/Response
    public class TrainCulturalModelResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        
        [JsonProperty("data")]
        public TrainModelData Data { get; set; } = new TrainModelData();
    }

    public class TrainModelData
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        
        [JsonProperty("retention_metrics")]
        public RetentionMetrics RetentionMetrics { get; set; } = new RetentionMetrics();
        
        [JsonProperty("compatibility_metrics")]
        public CompatibilityMetrics CompatibilityMetrics { get; set; } = new CompatibilityMetrics();
        
        [JsonProperty("models_trained")]
        public List<string> ModelsTrained { get; set; } = new List<string>();
        
        [JsonProperty("feature_count")]
        public int FeatureCount { get; set; }
        
        [JsonProperty("train_samples")]
        public int TrainSamples { get; set; }
        
        [JsonProperty("test_samples")]
        public int TestSamples { get; set; }
        
        [JsonProperty("model_metadata")]
        public Dictionary<string, object> ModelMetadata { get; set; } = new Dictionary<string, object>();
    }

    public class RetentionMetrics
    {
        [JsonProperty("accuracy")]
        public double Accuracy { get; set; }
        
        [JsonProperty("precision")]
        public double Precision { get; set; }
        
        [JsonProperty("recall")]
        public double Recall { get; set; }
        
        [JsonProperty("f1_score")]
        public double F1Score { get; set; }
        
        [JsonProperty("train_samples")]
        public int TrainSamples { get; set; }
        
        [JsonProperty("test_samples")]
        public int TestSamples { get; set; }
    }

    public class CompatibilityMetrics
    {
        [JsonProperty("r2_score")]
        public double R2Score { get; set; }
        
        [JsonProperty("mse")]
        public double Mse { get; set; }
        
        [JsonProperty("rmse")]
        public double Rmse { get; set; }
        
        [JsonProperty("train_samples")]
        public int TrainSamples { get; set; }
        
        [JsonProperty("test_samples")]
        public int TestSamples { get; set; }
    }
}