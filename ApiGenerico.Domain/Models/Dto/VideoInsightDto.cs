using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoInsightDto
    {
        public string VideoId { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public VideoSummarizedInsightsDto SummarizedInsights { get; set; } = new();
        public List<VideoSentimentDto> Sentiments { get; set; } = new();
        public List<VideoFaceDto> Faces { get; set; } = new();
        public List<VideoKeywordDto> Keywords { get; set; } = new();
        public List<VideoLabelDto> Labels { get; set; } = new();
        public List<VideoEmotionDto> Emotions { get; set; } = new();
        public List<VideoTopicDto> Topics { get; set; } = new();
        public VideoStatisticsDto Statistics { get; set; } = new();
        public string Videos { get; set; }
        public string VideosRanges { get; set; }
        public string? Name { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string Transcript { get; set; }
    }
}
