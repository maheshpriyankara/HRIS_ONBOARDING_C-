// Controllers/CandidateSearchController.cs
using HRIS.Web.Models;
using HRIS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRIS.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateSearchController : ControllerBase
    {
        private readonly IPythonApiService _pythonApiService;
        private readonly ILogger<CandidateSearchController> _logger;

        public CandidateSearchController(
            IPythonApiService pythonApiService,
            ILogger<CandidateSearchController> logger)
        {
            _pythonApiService = pythonApiService;
            _logger = logger;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int limit = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Please enter at least 2 characters",
                        data = new List<object>()
                    });
                }

                var result = await _pythonApiService.SearchCandidatesAsync(query, limit);
                
                if (result.Success)
                {
                    var suggestions = result.Data?.Select(c => new
                    {
                        id = c.Id,
                        name = c.Name,
                        email = c.Email,
                        position = c.PositionApplied,
                        experience = c.ExperienceYears,
                        skills = string.Join(", ", c.Skills.Take(3)),
                        value = $"{c.Name} ({c.Email}) - {c.PositionApplied}"
                    }).ToList();

                    return Ok(new
                    {
                        success = true,
                        data = suggestions
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = result.Message
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in candidate search");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error"
                });
            }
        }

        [HttpGet("quick-search")]
        public async Task<IActionResult> QuickSearch([FromQuery] string term)
        {
            try
            {
                var result = await _pythonApiService.SearchCandidatesAsync(term, 5);
                
                if (result.Success)
                {
                    return Ok(new
                    {
                        success = true,
                        results = result.Data?.Select(c => new
                        {
                            c.Id,
                            c.Name,
                            c.Email,
                            c.PositionApplied,
                            MatchScore = c.MatchScore?.ToString("P1")
                        })
                    });
                }

                return Ok(new { success = false, results = new List<object>() });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in quick search");
                return Ok(new { success = false, results = new List<object>() });
            }
        }
    }
}