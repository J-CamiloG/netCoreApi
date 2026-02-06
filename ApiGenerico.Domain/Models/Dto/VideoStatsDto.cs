using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoStatsDto
    {
        public int TotalVideos { get; set; }
        public int ProcessedVideos { get; set; }
        public int ProcessingVideos { get; set; }
        public int FailedVideos { get; set; }
        public double AverageProcessingTime { get; set; }
        public long TotalStorageUsed { get; set; }
        public DateTime LastUpdated { get; set; }
        public double SuccessRate { get; set; }
        public object AverageDuration { get; set; }
        public object MaxDuration { get; set; }
        public object MinDuration { get; set; }
    }
}
