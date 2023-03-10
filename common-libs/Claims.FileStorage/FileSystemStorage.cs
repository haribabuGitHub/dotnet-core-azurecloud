using Claims.Common;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace Claims.FileStorage
{
    public class FileSystemStorage : IFileStorage
    {
        private readonly IConfiguration configuration;
        public FileSystemStorage(IConfiguration configuration)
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
    }
}