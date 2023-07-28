namespace Claims.Application
{
    using Claims.Models;

    public class Document : ViewModel
    {
        public bool Active { get; set; }
        public int ArchiveLevel { get; set; }
        public Codes Category { get; set; }
        public Codes Class { get; set; }
        public string CreatApp { get; set; }
        public string CreateDate { get; set; }
        public int DocumentId { get; set; }
        public string ExpDttm { get; set; }
        public string Filename { get; set; }
        public string Filepath { get; set; }
        public string FolderId { get; set; }
        public int InternalType { get; set; }
        public int IrTransferStatus { get; set; }
        public int IsatPv { get; set; }
        public string Keywords { get; set; }
        public int McmTransferStatus { get; set; }
        public int MediaviewTransferStatus { get; set; }
        public string Name { get; set; }
        public string Notes { get; set; }
        public int PvDocId { get; set; }
        public int SecurityLevel { get; set; }
        public string Subject { get; set; }
        public Codes Type { get; set; }
        public bool UploadStatus { get; set; }
    }
}