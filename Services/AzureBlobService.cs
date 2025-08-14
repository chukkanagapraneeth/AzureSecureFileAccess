using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using AzureBlobStorage.Dtos;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace AzureBlobStorage.Services
{
    public class AzureBlobService
    {
        // Uses Managed Identity to access blobs and to generate SAS urls.

        private readonly BlobServiceClient _blobServiceClient;
        private readonly BlobContainerClient _blobContainerClient;

        public AzureBlobService()
        {
            _blobServiceClient = new BlobServiceClient(new Uri("https://azstrg4412.blob.core.windows.net"), new DefaultAzureCredential());
            _blobContainerClient = _blobServiceClient.GetBlobContainerClient("samplefiles");
        }

        public async Task<List<string>> ListBlobContainersAsync()
        {
            List<string> items = new();
            await foreach(var container in _blobServiceClient.GetBlobContainersAsync())
            {
                items.Add(container.Name);
            }
            return items;
        }

        public async Task<List<FileDto>> GetAllFileNamesInContainer()
        {
            List<FileDto> items = new();

            await foreach (var item in _blobContainerClient.GetBlobsAsync())
            {
                string uri = _blobContainerClient.Uri.ToString();
                string fileName = item.Name;
                var fullUri = $"{uri}/{fileName}";

                items.Add(new FileDto
                {
                    Uri = fullUri,
                    Name = fileName,
                    ContentType = item.Properties.ContentType,
                });
            }
            return items;
        }

        public async Task<FileResponseDto> UploadFileAsync(IFormFile file)
        {
            FileResponseDto response = new();

            BlobClient client = _blobContainerClient.GetBlobClient(file.FileName);

            await using (Stream? data = file.OpenReadStream())
            {
                await client.UploadAsync(data);
            }

            response.Status = $"File {file.FileName} uploaded successfully";
            response.Error = false;
            response.File.Uri = client.Uri.AbsoluteUri;
            response.File.Name = client.Name;

            return response;
        }

        public async Task<string> DownloadFileAsync(string filename)
        {
            BlobClient file = _blobContainerClient.GetBlobClient(filename);

            var userDelegationKey = _blobServiceClient.GetUserDelegationKey(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1));

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _blobContainerClient.Name,
                BlobName = filename,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(5),
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var sasQueryParameters = sasBuilder.ToSasQueryParameters(userDelegationKey, "azstrg4412");

            Uri sasUri = new Uri($"{file.Uri}?{sasQueryParameters}");
            
            return sasUri.ToString();
        }

        public async Task<FileResponseDto> DeleteFileAsync(string fileName)
        {
            BlobClient file = _blobContainerClient.GetBlobClient(fileName);

            if(await file.ExistsAsync())
            {
                await file.DeleteAsync();
            }

            return new FileResponseDto
            {
                Status = "Deleted"
            };
        }
    }
}
