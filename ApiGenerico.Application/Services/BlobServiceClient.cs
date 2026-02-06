
namespace ApiGenerico.Application.Services
{
    internal class BlobServiceClient
    {
        private object storageConnectionString;

        public BlobServiceClient(object storageConnectionString)
        {
            this.storageConnectionString = storageConnectionString;
        }

        internal object GetBlobContainerClient(string v)
        {
            throw new NotImplementedException();
        }
    }
}