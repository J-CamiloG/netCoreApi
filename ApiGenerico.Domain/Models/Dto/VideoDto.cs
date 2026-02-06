using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int ProcessingProgress { get; set; }
        public string DurationInSeconds { get; set; } = string.Empty;
        public string ThumbnailVideoId { get; set; } = string.Empty;
        public string ThumbnailId { get; set; } = string.Empty;
        public string SearchUrl { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public DateTime Created { get; set; }
        public DateTime LastModified { get; set; }
        public string PrivacyMode { get; set; } = string.Empty;
        public bool IsOwned { get; set; }
        public bool IsEditable { get; set; }
        public bool IsBase { get; set; }
        public bool HasSourceVideoFile { get; set; }
        public object VideoId { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string ThumbnailUrl { get; set; }
    }
}
