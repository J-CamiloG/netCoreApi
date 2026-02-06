using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoStorageConfigDto
    {
        public string StorageAccountName { get; set; }
        public string StorageAccountKey { get; set; }
        public string ContainerName { get; set; }
        public string ResourceGroupName { get; set; }
        public string SubscriptionId { get; set; }
        public string? StorageConnectionString { get; set; }
        public bool IsConfigured { get; set; }
        public object ResourceGroup { get; set; }
    }
}
