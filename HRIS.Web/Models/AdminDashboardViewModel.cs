using System;
using System.Collections.Generic;
using HRIS.Web.Models;
using HRIS.Web.Services;

namespace HRIS.Web.Models
{
    
    public class CulturalFitStats
    {
        public int TotalAnalyzed { get; set; }
        public double AverageFitScore { get; set; }
        public int HighFitCount { get; set; } // Candidates with fit score >= 0.8
        public int PendingAnalysis { get; set; }
    }
}
