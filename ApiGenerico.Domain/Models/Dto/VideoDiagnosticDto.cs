using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoDiagnosticDto
    {
        public bool IsConnected { get; set; }
        public string ConnectionStatus { get; set; }
        public string AccountId { get; set; }
        public string Location { get; set; }
        public bool HasValidApiKey { get; set; }
        public bool HasStorageAccount { get; set; }
        public string StorageAccountName { get; set; }
        public bool HasCorrectPermissions { get; set; }
        public List<string> Issues { get; set; } = new List<string>();
        public List<string> Recommendations { get; set; } = new List<string>();
        public DateTime DiagnosedAt { get; set; }
        public bool ApiKeyConfigured { get; set; }
        public bool AccountIdConfigured { get; set; }
        public bool LocationConfigured { get; set; }
        public object DatabaseConnection { get; set; }
        public DateTime Timestamp { get; set; }
        public bool AzureVideoIndexerConnection { get; set; }
    }
}
