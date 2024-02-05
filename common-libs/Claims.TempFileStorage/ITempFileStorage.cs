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
        FileResponse Add(IFormFile fileData ,TempFileUploadConfig tempFileConfig);

        // <summary>
        // add chunk to temp location
        // </summary>
        FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig);

        /// <summary>
        /// merge chunks to temp location
        /// </summary>
        FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig);

        FileResponse MergeChunks(string uploadId, string fileName, TempFileUploadConfig tempFileConfig);

        /// <summary>
        /// Remove File
        /// </summary>
        FileResponse RemoveFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig);

        /// <summary>
        /// Generate Upload Id which will be used to related multi part uploads
        /// </summary>
        string GetUploadId(string  fileName);

        /// <summary>
        /// Generate file byte array which will be used to file download
        /// </summary>
        FileDetail GetFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig);
        
    }
}
