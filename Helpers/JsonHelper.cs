// Helpers/JsonHelper.cs or in your controller
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public static class JobJsonParser
{
    public static JobViewModel ParseJobFromJson(string json)
    {
        try
        {
            // Parse the JSON
            var jobData = JObject.Parse(json);
            var data = jobData["data"];
            
            if (data == null)
                return null;
                
            var viewModel = new JobViewModel
            {
                Id = data["id"]?.ToString() ?? string.Empty,
                Title = data["title"]?.ToString() ?? string.Empty,
                Department = data["department"]?.ToString() ?? string.Empty,
                Description = data["description"]?.ToString() ?? string.Empty,
                Requirements = data["requirements"]?.ToString() ?? string.Empty,
                MinExperience = data["min_experience"]?.ToObject<int>() ?? 0,
                EducationRequirements = data["education_requirements"]?.ToString() ?? string.Empty,
                Status = data["status"]?.ToString()?.ToLower() ?? "open",
                OpenPositions = data["open_positions"]?.ToObject<int>() ?? 1,
                CreatedAt = data["created_at"]?.ToObject<DateTime>() ?? DateTime.UtcNow,
                UpdatedAt = data["updated_at"]?.ToObject<DateTime>() ?? DateTime.UtcNow,
            };
            
            // Parse salary range
            var salaryRange = data["salary_range"];
            if (salaryRange != null)
            {
                viewModel.SalaryMin = salaryRange["min"]?.ToObject<decimal>() ?? 0;
                viewModel.SalaryMax = salaryRange["max"]?.ToObject<decimal>() ?? 0;
            }
            
            // Parse required skills
            var requiredSkills = data["required_skills"] as JArray;
            if (requiredSkills != null)
            {
                foreach (var skill in requiredSkills)
                {
                    viewModel.RequiredSkills.Add(skill.ToString());
                }
            }
            
            // Parse preferred skills
            var preferredSkills = data["preferred_skills"] as JArray;
            if (preferredSkills != null)
            {
                foreach (var skill in preferredSkills)
                {
                    viewModel.PreferredSkills.Add(skill.ToString());
                }
            }
            
            return viewModel;
        }
        catch (Exception)
        {
            return null;
        }
    }
}