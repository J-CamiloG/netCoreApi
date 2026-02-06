using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class AzureVideoIndexerConfigDto
    {
        public string ApiKey { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ResourceGroup { get; set; } = string.Empty;
        public string SubscriptionId { get; set; } = string.Empty;
        public string StorageConnectionString { get; set; } = string.Empty;
        public string? ResourceName { get; set; }
    }
}
