using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoApiKeysDto
    {
        public string PrimaryKey { get; set; }
        public string SecondaryKey { get; set; }
        public string AccountId { get; set; }
        public string Location { get; set; }
        public DateTime RetrievedAt { get; set; }
        public string ApiKey { get; set; }
        public bool IsConfigured { get; set; }
    }
}
