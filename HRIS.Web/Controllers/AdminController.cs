using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRIS.Web.Data;
using HRIS.Web.Models;
using HRIS.Web.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace HRIS.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPythonApiService _pythonApiService;

        public AdminController(AppDbContext context, IPythonApiService pythonApiService)
        {
            _context = context;
            _pythonApiService = pythonApiService;
        }

        public IActionResult DebugDatabase()
        {
            var candidates = _context.Candidates
                .Include(c => c.Job)
                .ToList();
            
            var jobs = _context.Jobs.ToList();
            
            return Json(new {
                TotalCandidates = candidates.Count,
                TotalJobs = jobs.Count,
                Candidates = candidates.Select(c => new {
                    Id = c.Id,
                    Name = $"{c.FirstName} {c.LastName}",
                    Email = c.Email,
                    Job = c.Job?.Title,
                    ScreeningScore = c.ScreeningScore,
                    Status = c.Status,
                    AppliedAt = c.AppliedAt
                }),
                Jobs = jobs.Select(j => new {
                    Id = j.Id,
                    Title = j.Title,
                    Department = j.Department,
                    CandidatesCount = j.Candidates?.Count ?? 0
                })
            });
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // Get all data from Python API
                var jobsResponse = await _pythonApiService.GetJobsAsync();
                var candidatesResponse = await _pythonApiService.GetCandidatesAsync();
                var modelStatus = await _pythonApiService.GetModelStatusAsync();
                var apiStatus = await _pythonApiService.IsApiHealthyAsync();

                var model = new AdminDashboardViewModel
                {
                    TotalJobs = jobsResponse.Success && jobsResponse.Data != null ? jobsResponse.Data.Count : 0,
                    ActiveJobs = jobsResponse.Success && jobsResponse.Data != null ? 
                        jobsResponse.Data.Count(j => j.Status?.ToLower() == "open") : 0,
                    TotalCandidates = candidatesResponse.Success && candidatesResponse.Data != null ? 
                        candidatesResponse.Data.Count : 0,
                    RecentCandidates = new List<CandidateApiModel>(),
                    ModelStatus = modelStatus,
                    ApiStatus = apiStatus,
                    ApiConnected = jobsResponse.Success && candidatesResponse.Success,
                    CulturalFitStats = new CulturalFitStats()
                };

                // Get recent candidates from API
                if (candidatesResponse.Success && candidatesResponse.Data != null)
                {
                    model.RecentCandidates = candidatesResponse.Data
                        .OrderByDescending(c => c.AppliedDate)
                        .Take(10)
                        .ToList();
                }

                // Load Cultural Fit statistics
                if (model.ApiConnected)
                {
                    await LoadCulturalFitStats(model);
                }

                return View(model);
            }
            catch (Exception ex)
            {
                // Return empty model if API is not available
                var model = new AdminDashboardViewModel
                {
                    TotalJobs = 0,
                    ActiveJobs = 0,
                    TotalCandidates = 0,
                    RecentCandidates = new List<CandidateApiModel>(),
                    ModelStatus = new ModelStatus { Status = "unavailable" },
                    ApiStatus = false,
                    ApiConnected = false,
                    ErrorMessage = $"Error connecting to AI API: {ex.Message}",
                    CulturalFitStats = new CulturalFitStats()
                };
                return View(model);
            }
        }

        private async Task LoadCulturalFitStats(AdminDashboardViewModel viewModel)
        {
            try
            {
                // Get all jobs to check for shortlisted candidates
                var jobsResponse = await _pythonApiService.GetJobsAsync();
                if (!jobsResponse.Success || jobsResponse.Data == null)
                    return;

                var culturalFitStats = new CulturalFitStats();
                int totalAnalyzed = 0;
                double totalFitScore = 0;
                int highFitCount = 0;
                int pendingCount = 0;

                // Check each job for shortlisted candidates with cultural fit analysis
                foreach (var job in jobsResponse.Data.Where(j => j.Status?.ToLower() == "open"))
                {
                    var shortlistedResponse = await _pythonApiService.GetShortlistedCandidatesAsync(job.Id, includeCulturalFit: true);
                    
                    if (shortlistedResponse.Success && shortlistedResponse.Data != null)
                    {
                        foreach (var candidate in shortlistedResponse.Data)
                        {
                            if (candidate.CulturalFit.AnalysisCompleted && candidate.CulturalFit.CulturalFitScore.HasValue)
                            {
                                totalAnalyzed++;
                                var score = candidate.CulturalFit.CulturalFitScore.Value;
                                totalFitScore += score;
                                
                                if (score >= 0.8)
                                    highFitCount++;
                            }
                            else if (candidate.Status?.ToLower() == "shortlisted")
                            {
                                pendingCount++;
                            }
                        }
                    }
                }

                culturalFitStats.TotalAnalyzed = totalAnalyzed;
                culturalFitStats.HighFitCount = highFitCount;
                culturalFitStats.PendingAnalysis = pendingCount;
                culturalFitStats.AverageFitScore = totalAnalyzed > 0 ? totalFitScore / totalAnalyzed : 0;
                
                viewModel.CulturalFitStats = culturalFitStats;
            }
            catch (Exception ex)
            {
                // Don't fail the whole dashboard if cultural fit stats fail
                // Keep empty cultural fit stats
            }
        }

        public async Task<IActionResult> Analytics()
        {
            try
            {
                // Get model status from API FIRST
                var modelStatus = await _pythonApiService.GetModelStatusAsync();
                
                var viewModel = new AdminAnalyticsViewModel
                {
                    ApiConnected = true,
                    ModelStatus = modelStatus,
                    ErrorMessage = string.Empty
                };

                // Get candidates data
                var candidatesResponse = await _pythonApiService.GetCandidatesAsync();
                
                if (candidatesResponse.Success && candidatesResponse.Data != null)
                {
                    var candidates = candidatesResponse.Data;
                    viewModel.TotalApplications = candidates.Count;
                    
                    // Calculate average match score
                    var scores = candidates.Where(c => c.MatchScore.HasValue).Select(c => c.MatchScore.Value).ToList();
                    viewModel.AverageMatchScore = scores.Any() ? scores.Average() * 100 : null;
                    
                    // Calculate shortlisted count
                    viewModel.ShortlistedCount = candidates.Count(c => 
                        c.Status?.Equals("shortlisted", StringComparison.OrdinalIgnoreCase) == true ||
                        c.Status?.Equals("recommended", StringComparison.OrdinalIgnoreCase) == true);
                    
                    // Calculate average experience
                    viewModel.AverageExperienceYears = candidates.Any() ? 
                        candidates.Average(c => c.ExperienceYears) : null;
                    
                    // Calculate status distribution
                    var statusGroups = candidates.GroupBy(c => c.Status ?? "unknown")
                                                .Select(g => new StatusDistribution
                                                {
                                                    Status = g.Key,
                                                    Count = g.Count(),
                                                    Percentage = (double)g.Count() / candidates.Count * 100
                                                })
                                                .ToList();
                    viewModel.StatusDistribution = statusGroups;
                    
                    // Get top positions
                    var positionGroups = candidates.GroupBy(c => c.PositionApplied)
                                                 .Select(g => new TopPosition
                                                 {
                                                     Position = g.Key,
                                                     Count = g.Count()
                                                 })
                                                 .OrderByDescending(p => p.Count)
                                                 .Take(10)
                                                 .ToList();
                    viewModel.TopPositions = positionGroups;
                    
                    // Get top skills
                    var allSkills = candidates
                        .Where(c => c.SkillsFound != null)
                        .SelectMany(c => c.SkillsFound)
                        .GroupBy(s => s)
                        .Select(g => new TopSkill
                        {
                            Skill = g.Key,
                            Count = g.Count()
                        })
                        .OrderByDescending(s => s.Count)
                        .Take(20)
                        .ToList();
                    viewModel.TopSkills = allSkills;
                }
                else
                {
                    viewModel.ApiConnected = false;
                    viewModel.ErrorMessage = "Unable to fetch candidate data from API";
                }
                
                return View(viewModel);
            }
            catch (Exception ex)
            {
                var errorModel = new AdminAnalyticsViewModel
                {
                    ApiConnected = false,
                    ErrorMessage = $"Error loading analytics: {ex.Message}",
                    ModelStatus = new ModelStatus
                    {
                        Status = "error",
                        MlTrained = false,
                        TrainingSamples = 0,
                        ReadyForTraining = false,
                        FeatureStoreSize = 0
                    }
                };
                return View(errorModel);
            }
        }

        // Add this new action method for Cultural Fit model status
        public async Task<IActionResult> GetCulturalFitModelStatus()
        {
            try
            {
                var modelStatus = await _pythonApiService.GetCulturalFitModelStatusAsync();
                
                return Json(new
                {
                    success = modelStatus.Success,
                    message = modelStatus.Message,
                    data = modelStatus.Data
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        // Add this action for Cultural Fit quick stats
        public async Task<IActionResult> GetCulturalFitQuickStats()
        {
            try
            {
                var viewModel = new AdminDashboardViewModel();
                await LoadCulturalFitStats(viewModel);
                
                return Json(new
                {
                    success = true,
                    totalAnalyzed = viewModel.CulturalFitStats.TotalAnalyzed,
                    averageFitScore = viewModel.CulturalFitStats.AverageFitScore,
                    highFitCount = viewModel.CulturalFitStats.HighFitCount,
                    pendingAnalysis = viewModel.CulturalFitStats.PendingAnalysis
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error: {ex.Message}"
                });
            }
        }

        // ViewModel classes
        public class AnalyticsViewModel
        {
            public int TotalApplications { get; set; }
            public int ShortlistedCount { get; set; }
            public double AverageScreeningScore { get; set; }
            public Dictionary<string, int> ApplicationsByStatus { get; set; } = new Dictionary<string, int>();
            public Dictionary<string, int> TopJobs { get; set; } = new Dictionary<string, int>();
        }
    }

    // Add these ViewModel classes at the namespace level or in separate files
    public class AdminAnalyticsViewModel
    {
        public bool ApiConnected { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public ModelStatus ModelStatus { get; set; } = new ModelStatus();
        public int TotalApplications { get; set; }
        public double? AverageMatchScore { get; set; }
        public int ShortlistedCount { get; set; }
        public double? AverageExperienceYears { get; set; }
        public List<StatusDistribution> StatusDistribution { get; set; } = new List<StatusDistribution>();
        public List<TopPosition> TopPositions { get; set; } = new List<TopPosition>();
        public List<TopSkill> TopSkills { get; set; } = new List<TopSkill>();
    }

    public class StatusDistribution
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class TopPosition
    {
        public string Position { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TopSkill
    {
        public string Skill { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class CulturalFitStats
    {
        public int TotalAnalyzed { get; set; }
        public double AverageFitScore { get; set; }
        public int HighFitCount { get; set; } // Candidates with fit score >= 0.8
        public int PendingAnalysis { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalCandidates { get; set; }
        public bool ApiConnected { get; set; }
        public bool ApiStatus { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public ModelStatus ModelStatus { get; set; } = new ModelStatus();
        public List<CandidateApiModel> RecentCandidates { get; set; } = new List<CandidateApiModel>();
        public CulturalFitStats CulturalFitStats { get; set; } = new CulturalFitStats();
    }
}