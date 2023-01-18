namespace Claims.ExtractTool.Models
{
    public class FileDetails
    {
        public string FileName { get; set; }
        public Enums.FileType FileTypeEnum { get; set; }
        public string FullFilePath { get; set; }
        public string FolderName { get; set; }
    }
}
