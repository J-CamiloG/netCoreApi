using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoDashboardDto
    {
        public int TotalVideos { get; set; }
        public int ProcessedVideos { get; set; }
        public int ProcessingVideos { get; set; }
        public int FailedVideos { get; set; }
        public List<VideoDto> RecentVideos { get; set; } = new();
        public Dictionary<string, int> SentimentDistribution { get; set; } = new();
        public Dictionary<string, int> EmotionDistribution { get; set; } = new();
        public List<string> TopKeywords { get; set; } = new();
        public double AverageProcessingTime { get; set; }
        public object TotalDurationSeconds { get; set; }
    }
}
