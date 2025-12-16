// Controllers/CandidateMatchingController.cs
using HRIS.Web.Models;
using HRIS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRIS.Web.Controllers
{
    public class CandidateMatchingController : Controller
    {
        private readonly IPythonApiService _pythonApiService;
        private readonly ILogger<CandidateMatchingController> _logger;

        public CandidateMatchingController(
            IPythonApiService pythonApiService,
            ILogger<CandidateMatchingController> logger)
        {
            _pythonApiService = pythonApiService;
            _logger = logger;
        }

        // GET: /CandidateMatching/Index?jobId=xxx
        public async Task<IActionResult> Index(string jobId = "")
        {
            try
            {
                // If jobId is provided, show matching results
                if (!string.IsNullOrEmpty(jobId))
                {
                    var result = await _pythonApiService.MatchCandidatesByJobAsync(jobId, 20);
                    
                    if (result.Success)
                    {
                        ViewBag.JobTitle = result.Data.Job.Title;
                        ViewBag.JobId = jobId;
                        return View("MatchingResults", result.Data);
                    }
                    else
                    {
                        ViewBag.ErrorMessage = result.Message;
                    }
                }

                // Get all jobs for the dropdown
                var jobsResponse = await _pythonApiService.GetJobsAsync();
                ViewBag.Jobs = jobsResponse.Success && jobsResponse.Data != null 
                    ? jobsResponse.Data 
                    : new List<JobApiModel>();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading candidate matching page");
                ViewBag.ErrorMessage = $"Error loading page: {ex.Message}";
                return View();
            }
        }

        // POST: /CandidateMatching/Match
        [HttpPost]
        public async Task<IActionResult> Match(CandidateMatchingRequest request)
        {
            try
            {
                 Console.WriteLine($"JobId: {request.JobId}");
                Console.WriteLine($"CandidateIds: {string.Join(", ", request.CandidateIds)}");
                Console.WriteLine($"Limit: {request.Limit}");
                if (request.CandidateIds == null || request.CandidateIds.All(id => string.IsNullOrEmpty(id)))
                {
                    request.CandidateIds = new List<string>();
                    Console.WriteLine("⚠️ No valid candidate IDs provided, using empty list");
                }
                
                var result = await _pythonApiService.MatchCandidatesAsync(request);

                if (result.Success)
                {
                    return View("MatchingResults", result.Data);
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message;
                    return RedirectToAction("Index", new { jobId = request.JobId });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error matching candidates");
                TempData["ErrorMessage"] = $"Error matching candidates: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // GET: /CandidateMatching/GetMatchingResults?jobId=xxx&limit=10
        [HttpGet]
        public async Task<IActionResult> GetMatchingResults(string jobId, int limit = 10)
        {
            try
            {
                var result = await _pythonApiService.MatchCandidatesByJobAsync(jobId, limit);
                
                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            job = result.Data.Job,
                            candidates = result.Data.MatchedCandidates.Select(c => new
                            {
                                c.Rank,
                                c.Name,
                                c.Email,
                                c.MatchScore,
                                c.MatchPercentage,
                                c.ExperienceYears,
                                c.PositionApplied,
                                c.Status,
                                Skills = string.Join(", ", c.Skills.Take(3))
                            })
                        }
                    });
                }
                else
                {
                    return Json(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting matching results");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX endpoint for quick match
        [HttpPost]
        public async Task<IActionResult> QuickMatch([FromBody] QuickMatchRequest request)
        {
            try
            {
                var matchingRequest = new CandidateMatchingRequest
                {
                    JobId = request.JobId,
                    CandidateIds = request.CandidateIds,
                    Limit = request.Limit,
                    IncludeDetails = false
                };

                var result = await _pythonApiService.MatchCandidatesAsync(matchingRequest);
                
                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        totalCandidates = result.Data.MatchedCandidates.Count,
                        topCandidates = result.Data.MatchedCandidates.Take(5).Select(c => new
                        {
                            c.Rank,
                            c.Name,
                            c.MatchPercentage,
                            c.ExperienceYears,
                            Skills = string.Join(", ", c.Skills.Take(3))
                        })
                    });
                }
                else
                {
                    return Json(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class QuickMatchRequest
    {
        public string JobId { get; set; } = string.Empty;
        public List<string> CandidateIds { get; set; } = new List<string>();
        public int Limit { get; set; } = 10;
    }
}