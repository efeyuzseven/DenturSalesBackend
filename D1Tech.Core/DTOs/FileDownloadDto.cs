namespace D1Tech.Core.DTOs
{
    public class FileDownloadDto
    {
        public string ContentType { get; set; }

        public string FilePath { get; set; }

        public string FileName { get; set; }

        public byte[] FileBytes { get; set; }
    }
}
