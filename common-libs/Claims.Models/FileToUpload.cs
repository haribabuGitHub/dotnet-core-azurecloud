// <copyright file="FileToUpload.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Models
{
    public class FileToUpload
    {
        public string FileName { get; set; }
        public string FileAsBase64 { get; set; }
        public byte[] FileAsByteArray { get; set; }
        public string FileType { get; set; }
        public string lastModifiedTime { get; set; }
        public string lastModifiedDate { get; set; }
        public string GUID { get; set; }
        public int TotalChunks { get; set; }
    }
}
