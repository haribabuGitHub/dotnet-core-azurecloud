namespace Claims.ExtractTool.Models
{
    public class TaskManagerLogsModel
    {
        public string FileName { get; set; }
        public string FileContent { get; set; }
        public int JobId { get; set; }
        public string FileExtension { get; set; }
        public string FolderName { get; set; }
        public bool AddTimestamp { get; set; } = true;
    }

}
