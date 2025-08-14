namespace AzureBlobStorage.Dtos
{
    public class FileResponseDto
    {
        public string? Status { get; set; }
        public bool Error { get; set; }
        public FileDto File { get; set; }
        public FileResponseDto()
        {
            File = new FileDto();
        }
    }
}
