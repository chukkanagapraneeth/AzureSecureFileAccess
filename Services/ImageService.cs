using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace AzureBlobStorage.Services
{
    public class ImageService
    {

        // Uses ClientId & ClientSecrects to fetch connectionstring of storage acc from key vault and uses connectionstring to access blobs and generate SAS Url

        private readonly KeyVaultService _keyVaultService;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly BlobContainerClient _blobContainerClient;
        public ImageService(KeyVaultService keyVaultService)
        {
            _keyVaultService = keyVaultService;
            string connectionString = _keyVaultService.GetConnectionString("BlobStorageConnectionString");
            _blobServiceClient = new BlobServiceClient(connectionString);
            _blobContainerClient = _blobServiceClient.GetBlobContainerClient("images");
        }

        public async Task<List<string>> ShowAllImages()
        {
            List<string> li = new();

            await foreach(var img in _blobContainerClient.GetBlobsAsync())
            {
                li.Add(img.Name);
            }

            return li;
        }

        public async Task<string> DownloadImage(string imgName)
        {
            BlobClient file = _blobContainerClient.GetBlobClient(imgName);

            if(await file.ExistsAsync())
            {
                var sasBuilder = new BlobSasBuilder
                {
                    BlobContainerName = _blobContainerClient.Name,
                    BlobName = imgName,
                    Resource = "b",
                    ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(5)
                };

                sasBuilder.SetPermissions(BlobSasPermissions.Read);

                Uri uri = file.GenerateSasUri(sasBuilder);
                return uri.ToString();
            }

            return "";
        } 
    }
}
