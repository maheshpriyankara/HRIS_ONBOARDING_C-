#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HRIS.Web.Services;
using HRIS.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace HRIS.Web.Controllers
{
    [Route("Candidates")]  // Controller-level route attribute
    public class CandidatesController : Controller
    {
        private readonly IPythonApiService _pythonApiService;

        public CandidatesController(IPythonApiService pythonApiService)
        {
            _pythonApiService = pythonApiService;
        }

        // GET: /Candidates/Apply?jobId=xxx
        [HttpGet("Apply")]
        public async Task<IActionResult> Apply(string jobId)
        {
            try
            {
                var jobResponse = await _pythonApiService.GetJobAsync(jobId);
                
                if (jobResponse.Success && jobResponse.Data != null)
                {
                    ViewBag.JobTitle = jobResponse.Data.Title;
                    ViewBag.JobId = jobId;
                    return View();
                }
                
                return NotFound();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // POST: /Candidates/Apply
        [HttpPost("Apply")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(CandidateApplyViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Get job details to set position applied
                    var jobResponse = await _pythonApiService.GetJobAsync(model.JobId);
                    
                    if (!jobResponse.Success || jobResponse.Data == null)
                    {
                        ModelState.AddModelError("", "Job not found");
                        return View(model);
                    }

                    var request = new CandidateCreateRequest
                    {
                        Name = $"{model.FirstName} {model.LastName}",
                        Email = model.Email,
                        Phone = model.Phone,
                        PositionApplied = jobResponse.Data.Title,
                        ResumeText = model.ResumeText,
                        Skills = model.Skills?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>(),
                        ExperienceYears = model.ExperienceYears,
                        JobId = model.JobId
                    };

                    var response = await _pythonApiService.CreateCandidateAsync(request);
                    
                    if (response.Success && response.Data != null)
                    {
                        TempData["SuccessMessage"] = "Application submitted successfully! AI screening in progress.";
                        return RedirectToAction(nameof(ApplicationSuccess), new { id = response.Data.Id });
                    }
                    else
                    {
                        ModelState.AddModelError("", $"Failed to submit application: {response.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }
            
            return View(model);
        }

        // GET: /Candidates/ApplicationSuccess/xxx
        public async Task<IActionResult> ApplicationSuccess(string id)
{
    try
    {
        var response = await _pythonApiService.GetCandidatesAsync();
        
        if (response.Success && response.Data != null)
        {
            var candidate = response.Data.FirstOrDefault(c => c.Id == id);
            
            if (candidate != null)
            {
                // Parse first and last name from the full name
                var nameParts = candidate.Name.Split(' ', 2);
                var firstName = nameParts.Length > 0 ? nameParts[0] : candidate.Name;
                var lastName = nameParts.Length > 1 ? nameParts[1] : "";
                
                // Create view model
                var viewModel = new CandidateSuccessViewModel
                {
                    Id = candidate.Id,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = candidate.Email,
                    PositionApplied = candidate.PositionApplied,
                    MatchScore = candidate.MatchScore,
                    Status = candidate.Status,
                    SkillsFound = candidate.SkillsFound ?? new List<string>(),
                    ExperienceYears = candidate.ExperienceYears,
                    AppliedDate = candidate.AppliedDate
                };
                
                // Try to get job details for department
                if (!string.IsNullOrEmpty(candidate.JobId))
                {
                    var jobResponse = await _pythonApiService.GetJobAsync(candidate.JobId);
                    if (jobResponse.Success && jobResponse.Data != null)
                    {
                        viewModel.Department = jobResponse.Data.Department;
                    }
                }
                
                return View(viewModel);
            }
        }
        
        return NotFound();
    }
    catch (Exception)
    {
        return NotFound();
    }
}
        // GET: /Candidates or /Candidates/Index
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _pythonApiService.GetCandidatesAsync();
                
                if (response.Success)
                {
                    return View(response.Data != null ? response.Data : new List<CandidateApiModel>());
                }
                
                return View(new List<CandidateApiModel>());
            }
            catch (Exception)
            {
                return View(new List<CandidateApiModel>());
            }
        }

        // GET: /Candidates/ping
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Content("Candidates Ping Works!");
        }

        // GET: /Candidates/test
        [HttpGet("test")]
        public IActionResult TestRoute()
        {
            return Content("Candidates route works!");
        }
    }

    // View Model for Candidate Application (keep outside controller)
    public class CandidateApplyViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;
        
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Resume text is required")]
        public string ResumeText { get; set; } = string.Empty;
        
        public string Skills { get; set; } = string.Empty;
        
        [Range(0, 50, ErrorMessage = "Experience must be between 0 and 50 years")]
        public int ExperienceYears { get; set; }
        
        [Required(ErrorMessage = "Job selection is required")]
        public string JobId { get; set; } = string.Empty;
    }
}