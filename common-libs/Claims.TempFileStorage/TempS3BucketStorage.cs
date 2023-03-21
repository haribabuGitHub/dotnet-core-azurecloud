// <copyright file="S3BucketStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Microsoft.AspNetCore.Http;
using System;

namespace Claims.TempFileStorage
{
    public class TempS3BucketStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the file chunk to the S3BucketStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to temp S3BucketStorage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse AddChunk(ChunkToUpload fileData)
        {
            string FileName = fileData.FileName + "$^$" + fileData.ChunkNumber + "$^$" + fileData.UploadId;
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            return response;
        }

        /// <summary>
        /// inserts the file to the S3BucketStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to temp S3BucketStorage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData)
        {
            string FileName = fileData.FileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            return response;
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails)
        {
            string FileName = fileDetails.FileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            return response;
        }
    }
}