// Controllers/CulturalFitController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HRIS.Web.Models;
using HRIS.Web.Services;

namespace HRIS.Web.Controllers
{
    public class CulturalFitController : Controller
    {
        private readonly IPythonApiService _pythonApiService;
        private readonly ILogger<CulturalFitController> _logger;

        public CulturalFitController(IPythonApiService pythonApiService, ILogger<CulturalFitController> logger)
        {
            _pythonApiService = pythonApiService;
            _logger = logger;
        }

        // GET: /CulturalFit
        public async Task<IActionResult> Index(string jobId = null)
        {
            try
            {
                var viewModel = new CulturalFitViewModel
                {
                    SelectedJobId = jobId,
                    ShowUnanalyzedOnly = true // Default to show only un-analyzed candidates
                };

                // Get all jobs for dropdown
                var jobsResponse = await _pythonApiService.GetJobsAsync();
                if (jobsResponse.Success && jobsResponse.Data != null)
                {
                    viewModel.AvailableJobs = jobsResponse.Data
                        .Where(j => j.Status?.ToLower() == "open")
                        .Select(j => new JobOption
                        {
                            Id = j.Id,
                            Title = j.Title,
                            Department = j.Department
                        })
                        .ToList();
                }

                // If job is selected, load shortlisted candidates
                if (!string.IsNullOrEmpty(jobId))
                {
                    var candidatesResponse = await _pythonApiService.GetShortlistedCandidatesAsync(jobId, includeCulturalFit: true);
                    
                    if (candidatesResponse.Success && candidatesResponse.Data != null)
                    {
                        var candidates = candidatesResponse.Data;
                        
                        // Filter to show only un-analyzed candidates if requested
                        if (viewModel.ShowUnanalyzedOnly)
                        {
                            candidates = candidates
                                .Where(c => !c.CulturalFit.AnalysisCompleted || c.CulturalFit.CulturalFitScore == null)
                                .ToList();
                        }
                        
                        viewModel.ShortlistedCandidates = candidates;
                        viewModel.TotalCandidates = candidates.Count;
                        
                        // Get job details for display
                        var jobResponse = await _pythonApiService.GetJobAsync(jobId);
                        if (jobResponse.Success && jobResponse.Data != null)
                        {
                            viewModel.SelectedJobTitle = jobResponse.Data.Title;
                            viewModel.SelectedJobDepartment = jobResponse.Data.Department;
                        }
                    }
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading cultural fit page");
                ViewBag.ErrorMessage = $"Error loading cultural fit page: {ex.Message}";
                return View(new CulturalFitViewModel());
            }
        }

        // POST: /CulturalFit/AnalyzeSingle
        [HttpPost]
        public async Task<IActionResult> AnalyzeSingle(string candidateId, string jobId)
        {
            try
            {
                if (string.IsNullOrEmpty(candidateId) || string.IsNullOrEmpty(jobId))
                {
                    return Json(new { success = false, message = "Candidate ID and Job ID are required" });
                }

                var request = new CulturalAnalysisRequest
                {
                    CandidateId = candidateId,
                    JobId = jobId,
                    IncludeTeamAnalysis = false
                };

                var result = await _pythonApiService.AnalyzeCulturalFitAsync(request);

                return Json(new 
                { 
                    success = result.Success, 
                    message = result.Message,
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing single candidate cultural fit");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // POST: /CulturalFit/AnalyzeBatch
        [HttpPost]
        public async Task<IActionResult> AnalyzeBatch(string jobId, List<string> candidateIds = null)
        {
            try
            {
                if (string.IsNullOrEmpty(jobId))
                {
                    return Json(new { success = false, message = "Job ID is required" });
                }

                var result = await _pythonApiService.AnalyzeCulturalFitShortlistedAsync(jobId, candidateIds);

                return Json(new 
                { 
                    success = result.Success, 
                    message = result.Message,
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing batch cultural fit");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // POST: /CulturalFit/RefreshCandidates
        [HttpPost]
        public async Task<IActionResult> RefreshCandidates(string jobId, bool showUnanalyzedOnly = true)
        {
            try
            {
                if (string.IsNullOrEmpty(jobId))
                {
                    return Json(new { success = false, message = "Job ID is required" });
                }

                var candidatesResponse = await _pythonApiService.GetShortlistedCandidatesAsync(jobId, includeCulturalFit: true);
                
                if (!candidatesResponse.Success)
                {
                    return Json(new { success = false, message = candidatesResponse.Message });
                }

                var candidates = candidatesResponse.Data;
                
                // Filter to show only un-analyzed candidates if requested
                if (showUnanalyzedOnly)
                {
                    candidates = candidates
                        .Where(c => !c.CulturalFit.AnalysisCompleted || c.CulturalFit.CulturalFitScore == null)
                        .ToList();
                }

                return Json(new 
                { 
                    success = true, 
                    candidates = candidates,
                    total = candidates.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing candidates");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // POST: /CulturalFit/TrainModel
        [HttpPost]
        public async Task<IActionResult> TrainModel(string datasetPath = "dataset2.csv")
        {
            try
            {
                var result = await _pythonApiService.TrainCulturalFitModelAsync(datasetPath);

                return Json(new 
                { 
                    success = result.Success, 
                    message = result.Message,
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error training cultural fit model");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // GET: /CulturalFit/GetModelStatus
        public async Task<IActionResult> GetModelStatus()
        {
            try
            {
                var result = await _pythonApiService.GetCulturalFitModelStatusAsync();

                return Json(new 
                { 
                    success = result.Success, 
                    message = result.Message,
                    data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting model status");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // Helper method to get score color
        private string GetScoreColor(double score)
        {
            if (score >= 0.8) return "success";
            if (score >= 0.6) return "info";
            if (score >= 0.4) return "warning";
            return "danger";
        }
    }

    // ViewModel for Cultural Fit page
    public class CulturalFitViewModel
    {
        public string SelectedJobId { get; set; }
        public string SelectedJobTitle { get; set; }
        public string SelectedJobDepartment { get; set; }
        public List<JobOption> AvailableJobs { get; set; } = new List<JobOption>();
        public List<ShortlistedCandidateWithCulturalFit> ShortlistedCandidates { get; set; } = new List<ShortlistedCandidateWithCulturalFit>();
        public int TotalCandidates { get; set; }
        public bool ShowUnanalyzedOnly { get; set; } = true;
    }

    public class JobOption
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
    }
}