using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoStatusDto
    {
        public string VideoId { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int ProcessingProgress { get; set; }
        public string FailureCode { get; set; } = string.Empty;
        public string FailureMessage { get; set; } = string.Empty;
        public DateTime LastModified { get; set; }
        public bool IsCompleted => State == "Processed";
        public bool IsFailed => State == "Failed";
        public bool IsProcessing => State == "Processing" || State == "Uploaded";

        public string ExternalId { get; set; }
    }
}
