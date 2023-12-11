namespace Claims.Scheduler.ImportFeeSchedule
{
    public class ChunkFileDetail
    {
        public string FileName { get; set; }
        public string UploadId { get; set; }
        public int ChunkNumber { get; set; }
        public string FileContent { get; set; }
        public string FileStorageFolder { get; set; }

    }
}
