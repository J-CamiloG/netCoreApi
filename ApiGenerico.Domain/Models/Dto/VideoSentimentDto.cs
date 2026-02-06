using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoSentimentDto
    {
        public int Id { get; set; }
        public double AverageScore { get; set; }
        public string SentimentKey { get; set; } = string.Empty;
        public double SeenDurationRatio { get; set; }
        public List<VideoInstanceDto> Instances { get; set; } = new();
    }
}
