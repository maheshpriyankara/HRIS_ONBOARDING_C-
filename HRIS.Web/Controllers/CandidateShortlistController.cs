// Controllers/CandidateShortlistController.cs
using HRIS.Web.Models;
using HRIS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRIS.Web.Controllers
{
    public class CandidateShortlistController : Controller
    {
        private readonly IPythonApiService _pythonApiService;
        private readonly ILogger<CandidateShortlistController> _logger;

        public CandidateShortlistController(
            IPythonApiService pythonApiService,
            ILogger<CandidateShortlistController> logger)
        {
            _pythonApiService = pythonApiService;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> AiAutoShortlist(string jobId, double threshold = 0.5, int maxCandidates = 10)
        {
            try
            {
                if (string.IsNullOrEmpty(jobId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Job ID is required"
                    });
                }
                
                // Get current user
                var userEmail = User.Identity?.Name ?? "system";
                var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? "Recruiter";
                
                var request = new AiAutoShortlistRequest
                {
                    JobId = jobId,
                    Threshold = threshold,
                    MaxCandidates = maxCandidates,
                    ShortlistReason = $"AI Auto-shortlist initiated by {userName}",
                    ShortlistedBy = userEmail
                };
                
                _logger.LogInformation($"Starting AI auto-shortlist for job {jobId} with threshold {threshold}");
                
                var result = await _pythonApiService.AiAutoShortlistAsync(request);
                
                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.Message ?? "AI auto-shortlist completed successfully",
                        data = new
                        {
                            jobTitle = result.Data?.JobTitle,
                            thresholdUsed = result.Data?.ThresholdUsed,
                            totalAnalyzed = result.Data?.TotalCandidatesConsidered,
                            qualified = result.Data?.QualifiedCandidates,
                            shortlistedCount = result.Data?.ShortlistedCount,
                            candidates = result.Data?.ShortlistedCandidates?.Select(c => new
                            {
                                c.Name,
                                MatchScore = (c.MatchScore * 100).ToString("F1") + "%",
                                c.Rank
                            })
                        }
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message ?? "Failed to perform AI auto-shortlist"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AI auto-shortlist action");
                return Json(new
                {
                    success = false,
                    message = $"Error in AI auto-shortlist: {ex.Message}"
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Shortlist(string jobId, List<string> candidateIds, string shortlistReason)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(jobId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Job ID is required"
                    });
                }
                
                if (candidateIds == null || candidateIds.Count == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "At least one candidate must be selected"
                    });
                }
                
                // Get current user
                var userEmail = User.Identity?.Name ?? "system";
                var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? "Recruiter";
                
                var request = new ShortlistRequest
                {
                    JobId = jobId,
                    CandidateIds = candidateIds,
                    ShortlistReason = shortlistReason ?? $"Manual selection by {userName}",
                    ShortlistedBy = userEmail
                    // Note: Don't set threshold and max_candidates for manual shortlisting
                    // unless you want to override the Python API's behavior
                };
                
                _logger.LogInformation($"Shortlisting {candidateIds.Count} candidates for job {jobId}");
                
                var result = await _pythonApiService.ShortlistCandidatesAsync(request);
                
                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.Message ?? $"Successfully shortlisted {candidateIds.Count} candidate(s)",
                        data = result.Data
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message ?? "Failed to shortlist candidates"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Shortlist action");
                return Json(new
                {
                    success = false,
                    message = $"Error shortlisting candidates: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AutoShortlist(string jobId, double threshold = 0.5, int maxCandidates = 10)
        {
            try
            {
                // For auto-shortlist, we first need to get candidates for this job
                var matchingResult = await _pythonApiService.MatchCandidatesByJobAsync(jobId, maxCandidates * 2);
                
                if (!matchingResult.Success || matchingResult.Data?.MatchedCandidates == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = matchingResult?.Message ?? "Failed to get candidates for matching"
                    });
                }
                
                // Convert threshold to decimal for comparison with MatchScore
                decimal thresholdDecimal = (decimal)threshold;
                
                // Filter candidates above threshold, handling null MatchScore values
                var qualifiedCandidates = matchingResult.Data.MatchedCandidates
                    .Where(c => c.MatchScore.HasValue && c.MatchScore.Value >= thresholdDecimal)
                    .OrderByDescending(c => c.MatchScore) // Order by score descending
                    .Take(maxCandidates)
                    .ToList();
                
                if (qualifiedCandidates.Count == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"No qualified candidates found above threshold {threshold}. " +
                                $"Total candidates checked: {matchingResult.Data.MatchedCandidates.Count}"
                    });
                }
                
                // Get current user
                var userEmail = User.Identity?.Name ?? "system";
                
                var request = new ShortlistRequest
                {
                    JobId = jobId,
                    CandidateIds = qualifiedCandidates.Select(c => c.Id).ToList(),
                    ShortlistReason = $"Auto-shortlist: Top {qualifiedCandidates.Count} candidates above {threshold} threshold",
                    ShortlistedBy = userEmail,
                    Threshold = threshold,
                    MaxCandidates = maxCandidates
                };
                
                var result = await _pythonApiService.ShortlistCandidatesAsync(request);
                
                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.Message ?? "Auto-shortlist completed successfully",
                        data = new
                        {
                            shortlistedCount = result.Data?.ShortlistedCount ?? qualifiedCandidates.Count,
                            qualifiedCandidates = qualifiedCandidates.Select(c => new
                            {
                                c.Name,
                                MatchScore = c.MatchScore.HasValue ? (c.MatchScore.Value * 100).ToString("F1") + "%" : "N/A"
                            })
                        }
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message ?? "Failed to auto-shortlist candidates"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AutoShortlist action");
                return Json(new
                {
                    success = false,
                    message = $"Error in auto-shortlist: {ex.Message}"
                });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetShortlisted(string jobId)
        {
            try
            {
                // Note: This endpoint needs to be implemented in your Python API
                // For now, we'll return a placeholder
                return Json(new
                {
                    success = false,
                    message = "Get shortlisted endpoint not implemented in API yet",
                    data = new { candidates = new List<object>() }
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error getting shortlisted: {ex.Message}"
                });
            }
        }
    }
}