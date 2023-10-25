// <copyright file="RedisStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Microsoft.AspNetCore.Http;
using System;

namespace Claims.TempFileStorage
{
    public class TempRedisStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the file to the Temp RedisStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp RedisStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig)
        {
            string FileName = fileData.FileName + "$^$" + fileData.ChunkNumber + "$^$" + fileData.UploadId;
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            return response;
        }

        /// <summary>
        /// inserts the file to the Temp RedisStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp RedisStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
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
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
            string FileName = fileDetails.FileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            return response;
        }

        public string GetUploadId(string fileName)
        {
           return Guid.NewGuid().ToString();
        }

        public FileDetail GetFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }

        public FileResponse RemoveFile(string fileName,string uploadId, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }

        public FileResponse MergeChunks(string uploadId, string fileName, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }
    }
}