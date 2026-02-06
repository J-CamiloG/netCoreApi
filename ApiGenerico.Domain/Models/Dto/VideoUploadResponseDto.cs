using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoUploadResponseDto
    {
        public string VideoId { get; set; }
        public string Name { get; set; }
        public string State { get; set; }
        public string UploadUrl { get; set; }
        public DateTime UploadedAt { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public object Id { get; set; }
        public string ProcessingProgress { get; set; }
    }
}
