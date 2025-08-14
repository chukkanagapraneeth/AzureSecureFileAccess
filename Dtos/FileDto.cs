namespace AzureBlobStorage.Dtos
{
    public class FileDto
    {
        public string? Name { get; set; }
        public string? Uri { get; set; }
        public string? ContentType { get; set; }
        public Stream? Content { get; set; }
    }
}
