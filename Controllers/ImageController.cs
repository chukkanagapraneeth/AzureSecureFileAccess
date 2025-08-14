using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using AzureBlobStorage.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AzureBlobStorage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : ControllerBase
    {
        // Create App registration 
        // Key vault IAM -> assign the app registration the role Key Vault Secrets User/ Officer/ Admin
        // Store the connection string in key vault
        // Use the app registration clientid, secret to access the key vault and fetch the data
        // Will access the blobs via Connection String

        // private variables
        private readonly ImageService _imageService; 

        public ImageController(ImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpGet]
        [Route("GetAllImages")]
        public async Task<IActionResult> GetAllImages()
        {
            var imgs = await _imageService.ShowAllImages();
            return Ok(imgs);
        }

        [HttpGet("DownloadImage")]
        public async Task<IActionResult> DownloadImage(string imageName)
        {
            string downloadableImageUri = await _imageService.DownloadImage(imageName);
            return Ok(downloadableImageUri);
        }


    }
}
