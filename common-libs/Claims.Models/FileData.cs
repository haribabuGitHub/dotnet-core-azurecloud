// <copyright file="FileData.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Claims.Models
{
    public class FileData 
    {
        public string FileName { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string UploadId { get; set; }
        public int ChunkNumber { get; set; }
        public long ChunkSize { get; set; }
        public string ChunkName { get; set; }

    }
}
