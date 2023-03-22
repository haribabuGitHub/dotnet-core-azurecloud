// <copyright file="DatabaseStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;

namespace Claims.TempFileStorage
{
    public class TempDatabaseStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the chunk into the Temp DatabaseStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp DatabaseStorage</param>
        /// <returns>If the Insert is successful or not</returns>
        public bool AddChunk(FileToUpload fileData)
        {
            try
            {
                //To Be Implemented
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
            return fileDetails.GUID;
        }
    }
}