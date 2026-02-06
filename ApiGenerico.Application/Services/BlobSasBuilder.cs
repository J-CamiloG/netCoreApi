
namespace ApiGenerico.Application.Services
{
    internal class BlobSasBuilder
    {
        public string BlobContainerName { get; set; }
        public string BlobName { get; set; }
        public string Resource { get; set; }
        public DateTimeOffset ExpiresOn { get; set; }
    }
}