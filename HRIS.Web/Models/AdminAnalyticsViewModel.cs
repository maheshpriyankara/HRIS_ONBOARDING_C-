using System;
using System.Collections.Generic;

namespace HRIS.Web.Models
{
    public class AdminAnalyticsViewModel
    {
        public bool ApiConnected { get; set; } = true;
        public int TotalApplications { get; set; }
        public double? AverageMatchScore { get; set; }
        public int ShortlistedCount { get; set; }
        public double? AverageExperienceYears { get; set; }
        public List<StatusDistribution> StatusDistribution { get; set; } = new List<StatusDistribution>();
        public List<TopPosition> TopPositions { get; set; } = new List<TopPosition>();
        public List<TopSkill> TopSkills { get; set; } = new List<TopSkill>();
        
        // CHANGE THIS LINE: Use ModelStatus from Services namespace
        public HRIS.Web.Services.ModelStatus ModelStatus { get; set; } = new HRIS.Web.Services.ModelStatus();
        
        public string ErrorMessage { get; set; } = string.Empty;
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
}