// <copyright file="FileSystemStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Common;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;

namespace Claims.TempFileStorage
{
    public class TempFileSystemStorage : ITempFileStorage
    {
        private readonly IConfiguration configuration;
        public TempFileSystemStorage(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        /// <summary>
        /// Gets the user local Path.
        /// </summary>
        /// <value>
        /// The user local path.
        /// </value>
        private string UserLocalPath
        {
            get
            {
                string subPath = RMConfigurationManager.GetAppSetting(this.configuration, "BasePath") + "\\temp\\uploads";
                bool exists = System.IO.Directory.Exists(subPath);
                if (!exists)
                    System.IO.Directory.CreateDirectory(subPath);
                return subPath;
            }
        }


        /// <summary>
        /// inserts the chunks to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse AddChunk(ChunkToUpload fileData)
        {
            string FileName = Path.GetFileNameWithoutExtension(fileData.FileName) + "$^$" + fileData.ChunkNumber + "$^$" + fileData.UploadId + Path.GetExtension(fileData.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            using (var fileStream = new FileStream(Path.Combine(@"C:\temp", FileName), FileMode.Create))
            {
                fileData.File.CopyTo(fileStream);
            }
            return response;
        }


        /// <summary>
        /// inserts the file to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData)
        {
            string FileName = Path.GetFileNameWithoutExtension(fileData.FileName) + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(fileData.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            using (var fileStream = new FileStream(Path.Combine(@"C:\temp", fileData.FileName), FileMode.Create))
            {
                fileData.CopyTo(fileStream);
            }
            return response;
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails)
        {
             FileStream outPutFile = null;
            string FinalMergeFileName = Path.GetFileNameWithoutExtension(fileDetails.FileName) + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(fileDetails.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FinalMergeFileName
            };
            fileDetails.FileChunks.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, FinalMergeFileName);
            });
            if (outPutFile != null)
            {
                outPutFile.Close();
            }
            return response;
        }

        private void Merge(ref FileStream outPutFile, FileData chunk, string FileName)
        {
            int bytesRead = 0;
            
            byte[] buffer = new byte[1024];
            if (outPutFile == null)
            {
                outPutFile = new FileStream(Path.Combine(@"C:\temp", FileName), FileMode.OpenOrCreate, FileAccess.Write);
            }
            FileStream inputTempFile = new FileStream(Path.Combine(@"C:\temp", chunk.FileName), FileMode.OpenOrCreate, FileAccess.Read);

            while ((bytesRead = inputTempFile.Read(buffer, 0, 1024)) > 0)
            {
                outPutFile.Write(buffer, 0, bytesRead);
            }
            inputTempFile.Close();
            File.Delete(Path.Combine(@"C:\temp", chunk.FileName));
        }


    }
}