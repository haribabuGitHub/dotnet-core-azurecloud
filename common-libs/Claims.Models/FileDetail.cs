using System.IO;


namespace Claims.Models
{
    public class FileDetail
    {
        public MemoryStream FileContent { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
    }
}
