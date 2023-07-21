// <copyright file="FileSystemStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace Claims.TempFileStorage
{
    public class TempFileSystemStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the chunks to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig)
        {
            string FileName = Path.GetFileNameWithoutExtension(fileData.FileName) + "$^$" + fileData.ChunkNumber + "$^$" + fileData.UploadId + Path.GetExtension(fileData.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            using (var fileStream = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, FileName), FileMode.Create))
            {
                fileData.File.CopyTo(fileStream);
            }
            return response;
        }


        /// <summary>
        /// inserts the file to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {
            string FileName = Path.GetFileNameWithoutExtension(fileData.FileName) + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(fileData.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FileName
            };
            using (var fileStream = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, fileData.FileName), FileMode.Create))
            {
                fileData.CopyTo(fileStream);
            }
            return response;
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
             FileStream outPutFile = null;
            string FinalMergeFileName = Path.GetFileNameWithoutExtension(fileDetails.FileName) + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(fileDetails.FileName);
            FileResponse response = new FileResponse
            {
                FileName = FinalMergeFileName
            };
            fileDetails.FileChunks.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, FinalMergeFileName, tempFileConfig);
            });
            if (outPutFile != null)
            {
                outPutFile.Close();
            }
            return response;
        }

        private static void Merge(ref FileStream outPutFile, FileData chunk, string FileName, TempFileUploadConfig tempFileConfig)
        {
            int bytesRead = 0;
            
            byte[] buffer = new byte[1024];
            if (outPutFile == null)
            {
                outPutFile = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, FileName), FileMode.OpenOrCreate, FileAccess.Write);
            }
            FileStream inputTempFile = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, chunk.FileName), FileMode.OpenOrCreate, FileAccess.Read);

            while ((bytesRead = inputTempFile.Read(buffer, 0, 1024)) > 0)
            {
                outPutFile.Write(buffer, 0, bytesRead);
            }
            inputTempFile.Close();
            File.Delete(Path.Combine(tempFileConfig.UserLocalPath, chunk.FileName));
        }

        public string GetUploadId(string FileName, TempFileUploadConfig tempFileConfig)
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssFFF");
        }

        public FileDetail GetFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }

        public FileResponse RemoveFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }
    }
}