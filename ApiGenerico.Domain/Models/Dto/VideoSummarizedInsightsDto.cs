using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoSummarizedInsightsDto
    {
        public string Name { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string PrivacyMode { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string ThumbnailVideoId { get; set; } = string.Empty;
        public string ThumbnailId { get; set; } = string.Empty;
        public List<VideoFaceDto> Faces { get; set; } = new();
        public List<VideoKeywordDto> Keywords { get; set; } = new();
        public List<VideoSentimentDto> Sentiments { get; set; } = new();
        public List<VideoEmotionDto> Emotions { get; set; } = new();
        public List<VideoLabelDto> Labels { get; set; } = new();
        public List<VideoTopicDto> Topics { get; set; } = new();

        public static implicit operator VideoSummarizedInsightsDto(string v)
        {
            throw new NotImplementedException();
        }
    }
}
