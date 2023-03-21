// <copyright file="ChunkToUpload.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Http;

namespace Claims.Models
{
    public class ChunkToUpload : FileData
    {
        public IFormFile File { get; set; }
        

    }
}
