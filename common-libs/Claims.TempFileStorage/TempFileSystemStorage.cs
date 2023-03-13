// <copyright file="FileSystemStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Common;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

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
        public bool AddChunk(FileToUpload fileData)
        {
            try
            {
                if (fileData != null)
                {
                    string filePathName = this.UserLocalPath + Path.GetFileNameWithoutExtension(fileData.FileName) + Path.GetExtension(fileData.FileName);
                    if (fileData.FileAsBase64.Contains(","))
                    {
                        fileData.FileAsBase64 = fileData.FileAsBase64.Substring(fileData.FileAsBase64.IndexOf(",") + 1);
                    }

                    fileData.FileAsByteArray = Convert.FromBase64String(fileData.FileAsBase64);
                    using (var fs = new FileStream(filePathName, FileMode.CreateNew))
                    {
                        fs.Write(fileData.FileAsByteArray, 0, fileData.FileAsByteArray.Length);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <returns>If the Insert is successful or not</returns>
        public string MergeChunks(FileToUploadComplete fileDetails)
        {
                FileStream outPutFile = null;
                string FinalMergeFileName = string.Empty;
                foreach (var file in fileDetails.fileNames)
                {
                    FinalMergeFileName = file.Substring(file.IndexOf("$^$") + 1);
                    if (outPutFile == null)
                    {
                        outPutFile = new FileStream(Path.Combine(this.UserLocalPath, FinalMergeFileName), FileMode.OpenOrCreate, FileAccess.Write);
                    }
                    int bytesRead = 0;
                    byte[] buffer = new byte[1024];
                    FileStream inputTempFile = new FileStream(Path.Combine(this.UserLocalPath, file), FileMode.OpenOrCreate, FileAccess.Read);
                   
                    while ((bytesRead = inputTempFile.Read(buffer, 0, 1024)) > 0)
                    {
                        outPutFile.Write(buffer, 0, bytesRead);
                    }
                    inputTempFile.Close();
                    File.Delete(Path.Combine(this.UserLocalPath, file));
                }
                if (outPutFile != null)
                {
                    outPutFile.Close();
                }
                return FinalMergeFileName;
        }


    }
}