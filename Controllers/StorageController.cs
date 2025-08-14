using AzureBlobStorage.Services;
using Microsoft.AspNetCore.Mvc;

namespace AzureBlobStorage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StorageController : ControllerBase
    {
        private readonly AzureBlobService _azureBlobService;
        public StorageController(AzureBlobService azureBlobService)
        {
            _azureBlobService = azureBlobService;
        }
        [HttpGet("GetAllContainers")]
        public async Task<IActionResult> GetContainers()
        {
            var result = await _azureBlobService.ListBlobContainersAsync();
            return Ok(result);
        }

        [HttpGet("GetAllFiles")]
        public async Task<IActionResult> GetFiles()
        {
            var result = await _azureBlobService.GetAllFileNamesInContainer();
            return Ok(result);
        }

        [HttpPost("UploadFile")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var result = await _azureBlobService.UploadFileAsync(file);
            return Ok(result);
        }

        [HttpGet("DownloadFile")]
        public async Task<IActionResult> DownloadFile(string fileName)
        {
            var result = await _azureBlobService.DownloadFileAsync(fileName);
            return Ok(result);
        }

        [HttpPost("DeleteFile")]
        public async Task<IActionResult> DeleteFile(string fileName)
        {
            var result = await _azureBlobService.DeleteFileAsync(fileName);
            return Ok(result);
        }
    }
}
