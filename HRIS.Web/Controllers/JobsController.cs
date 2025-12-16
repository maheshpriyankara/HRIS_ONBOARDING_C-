using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HRIS.Web.Data;
using HRIS.Web.Models;
using HRIS.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace HRIS.Web.Controllers
{
    public class JobsController : Controller
    {
        private readonly IPythonApiService _pythonApiService;
        private readonly IHttpClientFactory _httpClientFactory;

        public JobsController(IPythonApiService pythonApiService, IHttpClientFactory httpClientFactory)
        {
            _pythonApiService = pythonApiService;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _pythonApiService.GetJobsAsync();
                
                if (response.Success)
                {
                    return View(response.Data ?? new List<JobApiModel>());
                }
                
                ViewBag.ErrorMessage = "Unable to fetch jobs from AI system.";
                return View(new List<JobApiModel>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error: {ex.Message}";
                return View(new List<JobApiModel>());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JobCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var request = new JobCreateRequest
                    {
                        Title = model.Title,
                        Department = model.Department,
                        Description = model.Description,
                        RequiredSkills = model.RequiredSkills?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>(),
                        MinExperience = model.MinExperience,
                        OpenPositions = model.OpenPositions
                    };

                    var response = await _pythonApiService.CreateJobAsync(request);
                    
                    if (response.Success)
                    {
                        TempData["SuccessMessage"] = "Job created successfully in AI system!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", $"Failed to create job: {response.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }
            
            return View(model);
        }

       public async Task<IActionResult> Details(string id)
        {
            try
            {
                var response = await _pythonApiService.GetJobAsync(id);
                
                if (response.Success && response.Data != null)
                {
                    return View(response.Data);
                }
                
                TempData["ErrorMessage"] = "Job not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving job: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Candidates(string jobId)
        {
            try
            {
                // Get job details
                var jobResponse = await _pythonApiService.GetJobAsync(jobId);
                
                if (!jobResponse.Success || jobResponse.Data == null)
                {
                    return NotFound();
                }
                
                // Get all candidates
                var candidatesResponse = await _pythonApiService.GetCandidatesAsync();
                
                if (candidatesResponse.Success && candidatesResponse.Data != null)
                {
                    // Filter candidates for this job
                    var jobCandidates = candidatesResponse.Data
                        .Where(c => c.PositionApplied.Contains(jobResponse.Data.Title, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    
                    ViewBag.JobTitle = jobResponse.Data.Title;
                    return View(jobCandidates);
                }
                
                return View(new List<CandidateApiModel>());
            }
            catch (Exception)
            {
                return View(new List<CandidateApiModel>());
            }
        }
    }

    // View Model for Job Creation
    public class JobCreateViewModel
    {
        [Required(ErrorMessage = "Job title is required")]
        public string Title { get; set; } = string.Empty;
        
        public string Department { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Job description is required")]
        public string Description { get; set; } = string.Empty;
        
        public string RequiredSkills { get; set; } = string.Empty;
        
        [Range(0, 50, ErrorMessage = "Experience must be between 0 and 50 years")]
        public int MinExperience { get; set; }
        
        [Range(1, 100, ErrorMessage = "Open positions must be between 1 and 100")]
        public int OpenPositions { get; set; } = 1;
    }
}