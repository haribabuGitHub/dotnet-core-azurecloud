// <copyright file="UploadComplete.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace Claims.Models
{
    public class UploadComplete
    {
        public List<FileData> FileChunks { get; set; }
        public string UploadId { get; set; }
        public int TotalChunks { get; set; }
        public string FileName { get; set; }
    }
}
