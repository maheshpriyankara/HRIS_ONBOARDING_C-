// Models/ShortlistedCandidateModel.cs
using System;

namespace HRIS.Models
{
    public class ShortlistedCandidateModel
    {
        public string ShortlistId { get; set; }
        public string CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public string PositionApplied { get; set; }
        public int ExperienceYears { get; set; }
        public double MatchScore { get; set; }
        public string MatchPercentage => $"{MatchScore * 100:F1}%";
        public string ShortlistReason { get; set; }
        public string ShortlistedBy { get; set; }
        public int ShortlistRank { get; set; }
        public string Status { get; set; }
        public DateTime ShortlistedAt { get; set; }
        public string ShortlistedAtFormatted => ShortlistedAt.ToString("yyyy-MM-dd HH:mm");
    }
}