// <copyright file="IFileStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Microsoft.AspNetCore.Http;

namespace Claims.TempFileStorage
{
    /// <summary>
    /// Interface to be used to expose the functionality of Temp File Storage.
    /// </summary>
    public interface ITempFileStorage
    {
        // <summary>
        // add file to temp location
        // </summary>
        FileResponse Add(IFormFile fileData);

        // <summary>
        // add chunk to temp location
        // </summary>
        FileResponse AddChunk(ChunkToUpload fileData);

        /// <summary>
        /// merge chunks to temp location
        /// </summary>
        FileResponse MergeChunks(UploadComplete fileDetails);
    }
}
