using Newtonsoft.Json;
using System.Text;
using HRIS.Web.Models;
// At the top of PythonApiService.cs, add:
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;  // ← Add this line!

namespace HRIS.Web.Services
{
    public interface IPythonApiService
    {
        Task<ApiResponse<List<JobApiModel>>> GetJobsAsync();
        Task<ApiResponse<JobApiModel>> CreateJobAsync(JobCreateRequest request);
        Task<ApiResponse<JobViewModel>> GetJobAsync(string jobId);
        Task<ApiResponse<List<CandidateApiModel>>> GetCandidatesAsync();
        Task<ApiResponse<CandidateApiModel>> CreateCandidateAsync(CandidateCreateRequest request);
        Task<ScreeningResponse> ScreenResumeAsync(ScreeningRequest request);
        Task<ModelStatus> GetModelStatusAsync();
        Task<bool> IsApiHealthyAsync();
        Task<string> TestConnectionAsync(); // ADD THIS LINE
        Task<CandidateMatchingResponse> MatchCandidatesAsync(CandidateMatchingRequest request);
        Task<CandidateMatchingResponse> MatchCandidatesByJobAsync(string jobId, int limit = 10);
        Task<ApiResponse<List<CandidateApiModel>>> SearchCandidatesAsync(string query, int limit = 10);
        Task<ApiResponse<ShortlistResponse>> ShortlistCandidatesAsync(ShortlistRequest request);
        Task<ApiResponse<ShortlistResponse>> AiAutoShortlistAsync(AiAutoShortlistRequest request);
        Task<CulturalFitAnalysisResponse> AnalyzeCulturalFitAsync(CulturalAnalysisRequest request);
        Task<CulturalFitBatchResponse> AnalyzeCulturalFitShortlistedAsync(string jobId, List<string> candidateIds = null);
        Task<ApiResponse<List<ShortlistedCandidateWithCulturalFit>>> GetShortlistedCandidatesAsync(string jobId, bool includeCulturalFit = true, int limit = 20);
        Task<CulturalFitBatchResponse> TrainCulturalFitModelAsync(string datasetPath = "dataset2.csv");
        Task<CulturalFitAnalysisResponse> LoadCulturalFitModelAsync(string modelName = "cultural_fit_ml_v1");
        Task<CulturalFitAnalysisResponse> GetCulturalFitModelStatusAsync();

    }

    public class PythonApiService : IPythonApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PythonApiService> _logger;

        public PythonApiService(IHttpClientFactory httpClientFactory, ILogger<PythonApiService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("PythonApi");
            _logger = logger;
        }
        public async Task<CandidateMatchingResponse> MatchCandidatesAsync(CandidateMatchingRequest request)
        {
            try
            {
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/match-candidates", content);
                response.EnsureSuccessStatusCode();
                
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<CandidateMatchingResponse>(jsonResponse);
                
                if (result == null)
                {
                    return new CandidateMatchingResponse
                    {
                        Success = false,
                        Message = "Failed to deserialize response from matching API"
                    };
                }
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error matching candidates");
                return new CandidateMatchingResponse
                {
                    Success = false,
                    Message = $"Error matching candidates: {ex.Message}"
                };
            }
        }
        public async Task<CulturalFitAnalysisResponse> AnalyzeCulturalFitAsync(CulturalAnalysisRequest request)
        {
            try
            {
                // Build URL with query parameters (like your curl command)
                var url = $"api/analyze-cultural-fit-shortlisted?job_id={Uri.EscapeDataString(request.JobId)}&candidate_ids={Uri.EscapeDataString(request.CandidateId)}";
                
                _logger.LogInformation($"Analyzing cultural fit for candidate {request.CandidateId}, job {request.JobId}");
                _logger.LogInformation($"URL: {url}");
                
                // This endpoint expects POST with query parameters (empty body)
                var response = await _httpClient.PostAsync(url, null);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"Response: {jsonResponse}");
                    
                    var result = JsonConvert.DeserializeObject<CulturalFitAnalysisResponse>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new CulturalFitAnalysisResponse
                        {
                            Success = false,
                            Message = "Failed to deserialize cultural fit analysis response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Cultural fit analysis API failed: {response.StatusCode} - {errorContent}");
                    
                    return new CulturalFitAnalysisResponse
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing cultural fit");
                return new CulturalFitAnalysisResponse
                {
                    Success = false,
                    Message = $"Error analyzing cultural fit: {ex.Message}"
                };
            }
        }
        
        // Analyze cultural fit for multiple shortlisted candidates
       public async Task<CulturalFitBatchResponse> AnalyzeCulturalFitShortlistedAsync(string jobId, List<string> candidateIds = null)
        {
            try
            {
                // Build URL with query parameters
                var url = $"api/analyze-cultural-fit-shortlisted?job_id={Uri.EscapeDataString(jobId)}";
                
                // Add candidate IDs if provided
                if (candidateIds != null && candidateIds.Any())
                {
                    foreach (var candidateId in candidateIds)
                    {
                        url += $"&candidate_ids={Uri.EscapeDataString(candidateId)}";
                    }
                }
                
                _logger.LogInformation($"Analyzing cultural fit for shortlisted candidates in job {jobId}");
                _logger.LogInformation($"URL: {url}");
                
                // POST with empty body
                var response = await _httpClient.PostAsync(url, null);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"Response: {jsonResponse}");
                    
                    var result = JsonConvert.DeserializeObject<CulturalFitBatchResponse>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new CulturalFitBatchResponse
                        {
                            Success = false,
                            Message = "Failed to deserialize batch cultural fit analysis response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Batch cultural fit analysis API failed: {response.StatusCode} - {errorContent}");
                    
                    return new CulturalFitBatchResponse
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing cultural fit for shortlisted candidates");
                return new CulturalFitBatchResponse
                {
                    Success = false,
                    Message = $"Error analyzing cultural fit: {ex.Message}"
                };
            }
        }
        
        // Get shortlisted candidates with cultural fit info
                // In PythonApiService.cs - update the GetShortlistedCandidatesAsync method
        public async Task<ApiResponse<List<ShortlistedCandidateWithCulturalFit>>> GetShortlistedCandidatesAsync(string jobId, bool includeCulturalFit = true, int limit = 20)
        {
            try
            {
                var url = $"api/shortlisted-candidates/{Uri.EscapeDataString(jobId)}?include_cultural_fit={includeCulturalFit}&limit={limit}";
                
                _logger.LogInformation($"Getting shortlisted candidates for job {jobId}");
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    
                    if (jsonObject != null && jsonObject.success == true)
                    {
                        var candidates = new List<ShortlistedCandidateWithCulturalFit>();
                        
                        if (jsonObject.data?.candidates != null)
                        {
                            foreach (var candidate in jsonObject.data.candidates)
                            {
                                var candidateModel = new ShortlistedCandidateWithCulturalFit
                                {
                                    ShortlistId = candidate.shortlist_id?.ToString() ?? string.Empty,
                                    CandidateId = candidate.candidate_id?.ToString() ?? string.Empty,
                                    Name = candidate.name?.ToString() ?? string.Empty,  // Map from name
                                    CandidateName = candidate.name?.ToString() ?? string.Empty, // Also map to CandidateName
                                    Email = candidate.email?.ToString() ?? string.Empty,
                                    PositionApplied = candidate.position_applied?.ToString() ?? string.Empty,
                                    ExperienceYears = candidate.experience_years?.ToObject<int>() ?? 0,
                                    MatchScore = candidate.match_score?.ToObject<double>() ?? 0,
                                    ShortlistRank = candidate.shortlist_rank?.ToObject<int>() ?? 0,
                                    ShortlistedAt = candidate.shortlisted_at?.ToString() ?? string.Empty,
                                    ShortlistedBy = candidate.shortlisted_by?.ToString() ?? string.Empty,
                                    ShortlistReason = candidate.shortlist_reason?.ToString() ?? string.Empty,
                                    Status = candidate.status?.ToString() ?? string.Empty
                                };
                                
                                if (includeCulturalFit && candidate.cultural_fit != null)
                                {
                                    var culturalFit = candidate.cultural_fit;
                                    candidateModel.CulturalFit = new CulturalFitInfo
                                    {
                                        CulturalFitScore = culturalFit.cultural_fit_score?.ToObject<double?>(),
                                        TeamCompatibilityScore = culturalFit.team_compatibility_score?.ToObject<double?>(),
                                        AnalysisCompleted = culturalFit.analysis_completed?.ToObject<bool>() ?? false,
                                        AnalyzedAt = culturalFit.analyzed_at?.ToString() ?? string.Empty,
                                        OverallScore = culturalFit.overall_score?.ToObject<double?>()
                                    };
                                    
                                    // Parse cultural fit notes if available
                                    if (culturalFit.cultural_fit_notes != null)
                                    {
                                        try
                                        {
                                            var notesJson = culturalFit.cultural_fit_notes.ToString();
                                            if (!string.IsNullOrEmpty(notesJson))
                                            {
                                                candidateModel.CulturalFit.CulturalFitNotes = 
                                                    JsonConvert.DeserializeObject<Dictionary<string, object>>(notesJson) 
                                                    ?? new Dictionary<string, object>();
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogWarning(ex, "Failed to parse cultural fit notes");
                                        }
                                    }
                                }
                                
                                candidates.Add(candidateModel);
                            }
                        }
                        
                        return new ApiResponse<List<ShortlistedCandidateWithCulturalFit>>
                        {
                            Success = true,
                            Message = jsonObject.message?.ToString() ?? "Success",
                            Data = candidates
                        };
                    }
                }
                
                return new ApiResponse<List<ShortlistedCandidateWithCulturalFit>>
                {
                    Success = false,
                    Message = $"API returned {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting shortlisted candidates");
                return new ApiResponse<List<ShortlistedCandidateWithCulturalFit>>
                {
                    Success = false,
                    Message = $"Error getting shortlisted candidates: {ex.Message}"
                };
            }
        }
        
        // Train cultural fit model
        public async Task<CulturalFitBatchResponse> TrainCulturalFitModelAsync(string datasetPath = "dataset2.csv")
        {
            try
            {
                var url = $"api/cultural-fit/train-from-dataset?dataset_path={Uri.EscapeDataString(datasetPath)}";
                
                _logger.LogInformation($"Training cultural fit model with dataset: {datasetPath}");
                
                var response = await _httpClient.PostAsync(url, null);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CulturalFitBatchResponse>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new CulturalFitBatchResponse
                        {
                            Success = false,
                            Message = "Failed to deserialize training response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Cultural fit training API failed: {response.StatusCode} - {errorContent}");
                    
                    return new CulturalFitBatchResponse
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error training cultural fit model");
                return new CulturalFitBatchResponse
                {
                    Success = false,
                    Message = $"Error training cultural fit model: {ex.Message}"
                };
            }
        }
        
        // Load cultural fit model
        public async Task<CulturalFitAnalysisResponse> LoadCulturalFitModelAsync(string modelName = "cultural_fit_ml_v1")
        {
            try
            {
                var url = $"api/cultural-fit/load-model?model_name={Uri.EscapeDataString(modelName)}";
                
                _logger.LogInformation($"Loading cultural fit model: {modelName}");
                
                var response = await _httpClient.PostAsync(url, null);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CulturalFitAnalysisResponse>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new CulturalFitAnalysisResponse
                        {
                            Success = false,
                            Message = "Failed to deserialize model load response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Cultural fit model load API failed: {response.StatusCode} - {errorContent}");
                    
                    return new CulturalFitAnalysisResponse
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading cultural fit model");
                return new CulturalFitAnalysisResponse
                {
                    Success = false,
                    Message = $"Error loading cultural fit model: {ex.Message}"
                };
            }
        }
        
        // Get cultural fit model status
        public async Task<CulturalFitAnalysisResponse> GetCulturalFitModelStatusAsync()
        {
            try
            {
                var url = "api/cultural-fit/model-status";
                
                _logger.LogInformation("Getting cultural fit model status");
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CulturalFitAnalysisResponse>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new CulturalFitAnalysisResponse
                        {
                            Success = false,
                            Message = "Failed to deserialize model status response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Cultural fit model status API failed: {response.StatusCode} - {errorContent}");
                    
                    return new CulturalFitAnalysisResponse
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cultural fit model status");
                return new CulturalFitAnalysisResponse
                {
                    Success = false,
                    Message = $"Error getting cultural fit model status: {ex.Message}"
                };
            }
        }
        public async Task<ApiResponse<ShortlistResponse>> ShortlistCandidatesAsync(ShortlistRequest request)
        {
            try
            {
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                
                _logger.LogInformation($"Shortlisting candidates for job {request.JobId}");
                _logger.LogInformation($"Request payload: {jsonRequest}");
                
                var response = await _httpClient.PostAsync("api/shortlist-candidates", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"Shortlist API response: {jsonResponse}");
                    
                    var result = JsonConvert.DeserializeObject<ApiResponse<ShortlistResponse>>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new ApiResponse<ShortlistResponse>
                        {
                            Success = false,
                            Message = "Failed to deserialize shortlist response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Shortlist API failed: {response.StatusCode} - {errorContent}");
                    
                    return new ApiResponse<ShortlistResponse>
                    {
                        Success = false,
                        Message = $"API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error shortlisting candidates");
                return new ApiResponse<ShortlistResponse>
                {
                    Success = false,
                    Message = $"Error shortlisting candidates: {ex.Message}"
                };
            }
        }
        // Helper method for common use case
        public async Task<CandidateMatchingResponse> MatchCandidatesByJobAsync(string jobId, int limit = 10)
        {
            var request = new CandidateMatchingRequest
            {
                JobId = jobId,
                Limit = limit,
                IncludeDetails = true
            };
            
            return await MatchCandidatesAsync(request);
        }
    
        public async Task<string> TestConnectionAsync()
        {
            try
            {
                // Test basic connection
                var response = await _httpClient.GetAsync("");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return $"✅ Connected: {content}";
                }
                return $"❌ Connection failed: {response.StatusCode}";
            }
            catch (Exception ex)
            {
                return $"❌ Connection error: {ex.Message}";
            }
        }
        public async Task<ApiResponse<ShortlistResponse>> AiAutoShortlistAsync(AiAutoShortlistRequest request)
        {
            try
            {
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                
                _logger.LogInformation($"AI Auto-shortlisting candidates for job {request.JobId}");
                _logger.LogInformation($"Request payload: {jsonRequest}");
                
                // Note: Using the endpoint from your curl command
                var response = await _httpClient.PostAsync("api/ai-auto-shortlist", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"AI Auto-shortlist API response: {jsonResponse}");
                    
                    var result = JsonConvert.DeserializeObject<ApiResponse<ShortlistResponse>>(jsonResponse);
                    
                    if (result == null)
                    {
                        return new ApiResponse<ShortlistResponse>
                        {
                            Success = false,
                            Message = "Failed to deserialize AI auto-shortlist response"
                        };
                    }
                    
                    return result;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"AI Auto-shortlist API failed: {response.StatusCode} - {errorContent}");
                    
                    return new ApiResponse<ShortlistResponse>
                    {
                        Success = false,
                        Message = $"AI Auto-shortlist API returned {response.StatusCode}: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AI auto-shortlist");
                return new ApiResponse<ShortlistResponse>
                {
                    Success = false,
                    Message = $"Error in AI auto-shortlist: {ex.Message}"
                };
            }
        }
        private CandidateApiModel ConvertToCandidateApiModel(dynamic candidate)
        {
            var result = new CandidateApiModel
            {
                Id = candidate.id?.ToString() ?? Guid.NewGuid().ToString(),
                Name = candidate.name?.ToString() ?? "",
                Email = candidate.email?.ToString() ?? "",
                PositionApplied = candidate.position_applied?.ToString() ?? "",
                ExperienceYears = candidate.experience_years?.ToObject<int>() ?? 0,
                Status = candidate.status?.ToString() ?? "applied",
                AppliedDate = candidate.applied_date != null ? 
                    DateTime.Parse(candidate.applied_date.ToString()) : (DateTime?)null
            };
            
            // Handle match_score (could be null)
            if (candidate.match_score != null)
            {
                try
                {
                    var matchScoreToken = candidate.match_score;
                    if (matchScoreToken.Type == Newtonsoft.Json.Linq.JTokenType.Float || 
                        matchScoreToken.Type == Newtonsoft.Json.Linq.JTokenType.Integer)
                    {
                        result.MatchScore = matchScoreToken.ToObject<double>();
                    }
                    else if (matchScoreToken.Type == Newtonsoft.Json.Linq.JTokenType.Null)
                    {
                        result.MatchScore = null;
                    }
                }
                catch
                {
                    result.MatchScore = null;
                }
            }
            
            // Handle skills_found
            if (candidate.skills_found != null)
            {
                result.SkillsFound = candidate.skills_found.ToObject<List<string>>() ?? new List<string>();
            }
            
            // Handle skills (if present)
            if (candidate.skills != null)
            {
                result.Skills = candidate.skills.ToObject<List<string>>() ?? new List<string>();
            }
            
            return result;
        }
        public async Task<ApiResponse<List<JobApiModel>>> GetJobsAsync()
        {
            try
            {
                _logger.LogInformation("GetJobsAsync: Calling Python API...");
                var response = await _httpClient.GetAsync("api/jobs");
                _logger.LogInformation($"GetJobsAsync response: {response.StatusCode}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"GetJobsAsync content: {content}");
                    
                    // Parse as dynamic to handle different formats
                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);
                    
                    if (jsonResponse != null && jsonResponse.success == true)
                    {
                        var jobs = new List<JobApiModel>();
                        
                        if (jsonResponse.data != null)
                        {
                            // Format 1: {"data": [...]} - direct array
                            if (jsonResponse.data is Newtonsoft.Json.Linq.JArray)
                            {
                                foreach (var job in jsonResponse.data)
                                {
                                    jobs.Add(ConvertToJobApiModel(job));
                                }
                            }
                            // Format 2: {"data": {"jobs": [...]}} - nested
                            else if (jsonResponse.data.jobs != null)
                            {
                                foreach (var job in jsonResponse.data.jobs)
                                {
                                    jobs.Add(ConvertToJobApiModel(job));
                                }
                            }
                        }
                        
                        return new ApiResponse<List<JobApiModel>> 
                        { 
                            Success = true, 
                            Message = jsonResponse.message?.ToString() ?? "Success",
                            Data = jobs 
                        };
                    }
                }
                
                return new ApiResponse<List<JobApiModel>> 
                { 
                    Success = false, 
                    Message = $"API returned {response.StatusCode}" 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetJobsAsync");
                return new ApiResponse<List<JobApiModel>> 
                { 
                    Success = false, 
                    Message = ex.Message 
                };
            }
        }

        private JobApiModel ConvertToJobApiModel(dynamic job)
        {
            return new JobApiModel
            {
                Id = job.id?.ToString() ?? Guid.NewGuid().ToString(),
                Title = job.title?.ToString() ?? "",
                Department = job.department?.ToString() ?? "",
                Description = job.description?.ToString() ?? "",
                RequiredSkills = job.required_skills?.ToObject<List<string>>() ?? new List<string>(),
                MinExperience = job.min_experience?.ToObject<int>() ?? 0,
                Status = job.status?.ToString() ?? "open",
                CreatedAt = job.created_at != null ? 
                    DateTime.Parse(job.created_at.ToString()) : DateTime.UtcNow
            };
        }
        public async Task<ApiResponse<JobApiModel>> CreateJobAsync(JobCreateRequest request)
        {
            try
            {
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/jobs", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ApiResponse<JobApiModel>>(responseContent);
                    if (result != null)
                        return result;
                }
                return new ApiResponse<JobApiModel> { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating job via Python API");
                return new ApiResponse<JobApiModel> { Success = false };
            }
        }

        // In PythonApiService class
        public async Task<ApiResponse<JobViewModel>> GetJobAsync(string jobId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/jobs/{jobId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);
                    
                    if (jsonResponse != null && jsonResponse.success == true)
                    {
                        var jobData = jsonResponse.data;
                        
                        if (jobData != null)
                        {
                            // Map the API response to JobViewModel
                            var jobViewModel = new JobViewModel
                            {
                                Id = jobData.id?.ToString() ?? string.Empty,
                                Title = jobData.title?.ToString() ?? string.Empty,
                                Department = jobData.department?.ToString() ?? string.Empty,
                                Description = jobData.description?.ToString() ?? string.Empty,
                                Requirements = jobData.requirements?.ToString() ?? string.Empty,
                                MinExperience = jobData.min_experience?.ToObject<int>() ?? 0,
                                EducationRequirements = jobData.education_requirements?.ToString() ?? string.Empty,
                                Status = jobData.status?.ToString()?.ToLower() ?? "open",
                                OpenPositions = jobData.open_positions?.ToObject<int>() ?? 1,
                                CreatedAt = jobData.created_at != null ? 
                                    DateTime.Parse(jobData.created_at.ToString()) : DateTime.UtcNow,
                                UpdatedAt = jobData.updated_at != null ? 
                                    DateTime.Parse(jobData.updated_at.ToString()) : DateTime.UtcNow,
                                CandidateCount = 0 // We'll update this later
                            };
                            
                            // Parse salary range
                            var salaryRange = jobData.salary_range;
                            if (salaryRange != null)
                            {
                                jobViewModel.SalaryMin = salaryRange.min?.ToObject<decimal>() ?? 0;
                                jobViewModel.SalaryMax = salaryRange.max?.ToObject<decimal>() ?? 0;
                            }
                            
                            // Parse required skills
                            var requiredSkills = jobData.required_skills as Newtonsoft.Json.Linq.JArray;
                            if (requiredSkills != null)
                            {
                                foreach (var skill in requiredSkills)
                                {
                                    jobViewModel.RequiredSkills.Add(skill.ToString());
                                }
                            }
                            
                            // Parse preferred skills
                            var preferredSkills = jobData.preferred_skills as Newtonsoft.Json.Linq.JArray;
                            if (preferredSkills != null)
                            {
                                foreach (var skill in preferredSkills)
                                {
                                    jobViewModel.PreferredSkills.Add(skill.ToString());
                                }
                            }
                            
                            // Get candidate count (optional)
                            try
                            {
                                var candidatesResponse = await _httpClient.GetAsync($"api/candidates/job/{jobId}");
                                if (candidatesResponse.IsSuccessStatusCode)
                                {
                                    var candidatesContent = await candidatesResponse.Content.ReadAsStringAsync();
                                    var candidatesResult = JsonConvert.DeserializeObject<dynamic>(candidatesContent);
                                    if (candidatesResult != null && candidatesResult.success == true && candidatesResult.data != null)
                                    {
                                        var candidates = candidatesResult.data as Newtonsoft.Json.Linq.JArray;
                                        jobViewModel.CandidateCount = candidates?.Count ?? 0;
                                    }
                                }
                            }
                            catch
                            {
                                // Silently fail - candidate count is optional
                            }
                            
                            return new ApiResponse<JobViewModel>
                            {
                                Success = true,
                                Message = jsonResponse.message?.ToString() ?? "Success",
                                Data = jobViewModel
                            };
                        }
                    }
                }
                
                return new ApiResponse<JobViewModel> 
                { 
                    Success = false, 
                    Message = $"API returned {response.StatusCode}" 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetJobAsync");
                return new ApiResponse<JobViewModel> 
                { 
                    Success = false, 
                    Message = ex.Message 
                };
            }
        }
        public async Task<ApiResponse<List<CandidateApiModel>>> SearchCandidatesAsync(string query, int limit = 10)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/candidates/search?q={Uri.EscapeDataString(query)}&limit={limit}");
                response.EnsureSuccessStatusCode();
                
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResponse<List<CandidateApiModel>>>(jsonResponse);
                
                return result ?? new ApiResponse<List<CandidateApiModel>>
                {
                    Success = false,
                    Message = "Failed to deserialize search response"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching candidates");
                return new ApiResponse<List<CandidateApiModel>>
                {
                    Success = false,
                    Message = $"Error searching candidates: {ex.Message}"
                };
            }
        }
        public async Task<ApiResponse<List<CandidateApiModel>>> GetCandidatesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/candidates");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ApiResponse<List<CandidateApiModel>>>(content);
                    if (result != null)
                        return result;
                }
                return new ApiResponse<List<CandidateApiModel>> { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting candidates from Python API");
                return new ApiResponse<List<CandidateApiModel>> { Success = false };
            }
        }

        public async Task<ApiResponse<CandidateApiModel>> CreateCandidateAsync(CandidateCreateRequest request)
        {
            try
            {
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/candidates", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ApiResponse<CandidateApiModel>>(responseContent);
                    if (result != null)
                        return result;
                }
                return new ApiResponse<CandidateApiModel> { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating candidate via Python API");
                return new ApiResponse<CandidateApiModel> { Success = false };
            }
        }

        public async Task<ScreeningResponse> ScreenResumeAsync(ScreeningRequest request)
        {
            try
            {
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/screen-resume", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ScreeningResponse>(responseContent);
                    if (result != null)
                        return result;
                }
                return new ScreeningResponse { Success = false };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error screening resume via Python API");
                return new ScreeningResponse { Success = false };
            }
        }

        public async Task<ModelStatus> GetModelStatusAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/model-status");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ModelStatus>(content);
                    if (result != null)
                        return result;
                }
                return new ModelStatus { Status = "unavailable" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting model status from Python API");
                return new ModelStatus { Status = "unavailable" };
            }
        }

        public async Task<bool> IsApiHealthyAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("healthy");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }

    // API Models
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }
    }


    public class JobCreateRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public int MinExperience { get; set; }
        public int OpenPositions { get; set; } = 1;
    }



    public class ScreeningRequest
    {
        public string JobDescription { get; set; } = string.Empty;
        public string ResumeText { get; set; } = string.Empty;
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public int MinExperience { get; set; }
    }

    public class ScreeningResponse
    {
        public bool Success { get; set; }
        public double OverallScore { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public List<string> SkillsFound { get; set; } = new List<string>();
        public int ExperienceYears { get; set; }
    }

    public class ModelStatus
    {
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;
        
        [JsonProperty("ml_trained")]
        public bool MlTrained { get; set; }
        
        [JsonProperty("training_samples")]
        public int TrainingSamples { get; set; }
        
        [JsonProperty("ready_for_training")]
        public bool ReadyForTraining { get; set; }
        
        [JsonProperty("feature_store_size")]
        public int FeatureStoreSize { get; set; }
        
        [JsonProperty("r2_score")]
        public double R2Score { get; set; }
        
        [JsonProperty("model_id")]
        public string ModelId { get; set; } = string.Empty;
        
        [JsonProperty("model_name")]
        public string ModelName { get; set; } = string.Empty;
        
        [JsonProperty("performance_metrics")]
        public Dictionary<string, object> PerformanceMetrics { get; set; } = new Dictionary<string, object>();
    }

    public class ModelStatusResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;
        
        [JsonProperty("ml_trained")]
        public bool MlTrained { get; set; }
        
        [JsonProperty("training_samples")]
        public int TrainingSamples { get; set; }
        
        [JsonProperty("ready_for_training")]
        public bool ReadyForTraining { get; set; }
        
        [JsonProperty("feature_store_size")]
        public int FeatureStoreSize { get; set; }
    }

    // Add these classes
    public class JobsApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public JobsData Data { get; set; } = new JobsData();
    }

    public class JobsData
    {
        public List<JobApiModel> Jobs { get; set; } = new List<JobApiModel>();
    }

    public class CandidatesApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public CandidatesData Data { get; set; } = new CandidatesData();
    }

    public class CandidatesData
    {
        public List<CandidateApiModel> Candidates { get; set; } = new List<CandidateApiModel>();
    }
}