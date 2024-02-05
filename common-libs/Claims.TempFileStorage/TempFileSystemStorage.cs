// <copyright file="FileSystemStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Common;
using Claims.Db;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Claims.TempFileStorage
{
    public class TempFileSystemStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the file to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {

            Guid UploadId = Guid.NewGuid();
            string fileName = $"{Path.GetFileNameWithoutExtension(fileData.FileName)}$^${UploadId}{Path.GetExtension(fileData.FileName)}";
            FileResponse response = new()
            {
                FileName = fileName,
                UploadId= UploadId.ToString()
            };

            if (!Directory.Exists(tempFileConfig.UserLocalPath))
            {
                Directory.CreateDirectory(tempFileConfig.UserLocalPath);
            }

            using (var fileStream = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, fileName), FileMode.Create))
            {
                fileData.CopyTo(fileStream);
            }
            response.Success = true;
            return response;
        }

        /// <summary>
        /// inserts the chunks to the Temp Storage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig)
        {
            string fileName = $"{Path.GetFileNameWithoutExtension(fileData.FileName)}$^${fileData.ChunkNumber}$^${fileData.UploadId}{Path.GetExtension(fileData.FileName)}";
            FileResponse response = new ()
            {
                FileName = fileName
            };

            if (!Directory.Exists(tempFileConfig.UserLocalPath))
            {
                Directory.CreateDirectory(tempFileConfig.UserLocalPath);
            }

            using (var fileStream = new FileStream(Path.Combine(tempFileConfig.UserLocalPath, fileName), FileMode.Create))
            {
                fileData.File.CopyTo(fileStream);
            }

            return response;
        }
        public FileDetail GetFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }

        public string GetUploadId(string fileName)
        {
            return Guid.NewGuid().ToString();
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse MergeChunks(string uploadId, string fileName, TempFileUploadConfig tempFileConfig)
        {
            FileStream outPutFile = null;

            string finalMergeFileName = File.Exists(Path.Combine(tempFileConfig.UserLocalPath, fileName)) ? FileStorageCommon.RegenFileName(fileName) : fileName;

            FileResponse response = new()
            {
                FileName = finalMergeFileName
            };

            List<FileData> fileDetails = FileStorageCommon.GetChunkDetailsFromFileSystem(uploadId, tempFileConfig);

            fileDetails.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, finalMergeFileName, tempFileConfig);
            });

            outPutFile?.Close();
            outPutFile?.Dispose();
            return response;
        }

        /// <summary>
        /// merge chunks to temp location
        /// </summary>
        /// <param name="fileDetails"></param>
        /// <param name="tempFileConfig"></param>
        /// <returns></returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
            FileStream outPutFile = null;
            string finalMergeFileName = $"{Path.GetFileNameWithoutExtension(fileDetails.FileName)}$^${DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(fileDetails.FileName)}";

            FileResponse response = new()
            {
                FileName = finalMergeFileName,
                UploadId = fileDetails.UploadId

            };
            fileDetails.FileChunks.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, finalMergeFileName, tempFileConfig);
            });


            fileDetails.FileChunks.OrderBy(x => x.ChunkNumber).ToList().ForEach(chunk =>
            {
                Merge(ref outPutFile, chunk, finalMergeFileName, tempFileConfig);
            });

            outPutFile?.Close();
            outPutFile?.Dispose();
            return response;
        }

        /// <summary>
        /// Remove File
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="uploadId"></param>
        /// <param name="tempFileConfig"></param>
        /// <returns></returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        public FileResponse RemoveFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig)
        {

            File.Delete(Path.Combine(tempFileConfig.UserLocalPath, fileName));
            List<FileData> fileDetails = FileStorageCommon.GetChunkDetailsFromFileSystem(uploadId, tempFileConfig);

            fileDetails.ForEach(chunk =>
            {
                File.Delete(Path.Combine(tempFileConfig.UserLocalPath,chunk.FileName));
            });

            return new()
            {
                FileName = fileName,
                UploadId = uploadId,
            };
        }

        public static void UploadChunksFromFileSystem(string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string connectionString)
        {
            Dictionary<string, dynamic> dicParm ;
            List<FileData> fileDetails = FileStorageCommon.GetChunkDetailsFromFileSystem(uploadId, tempFileConfig);
            fileDetails.ForEach(fileData =>
            {
                using FileStream fs = File.OpenRead(Path.Combine(tempFileConfig.UserLocalPath, fileData.FileName));
                using MemoryStream ms = new();
                fs.CopyTo(ms);

                dicParm = new()
                {
                    ["TableName"] = "TEMP_CHUNK_STORAGE",
                    ["ClientId"] = tempFileConfig.ClientId,
                    ["FieldContentName"] = "FILE_CONTENT",
                    ["FieldRowIDName"] = "ROW_ID",
                    ["UploadId"] = fileData.UploadId,
                    ["FileName"] = fileName,
                    ["ChunkNumber"] = fileData.ChunkNumber,
                    ["ChunkSize"] = fileData.ChunkSize
                };

                ms.Position = 0;
                using DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, connectionString);
                SaveFileDetail(connectionString, objWriter, ms, dicParm);
            });

            dicParm = new()
            {
                { "IsChunk", true }
            };
            dicParm["TableName"] = "TEMP_DOCUMENT_STORAGE";
            dicParm["FieldContentName"] = "FILE_CONTENT";
            dicParm["FieldRowIDName"] = "ROW_ID";
            dicParm["FileName"] = fileName;
            dicParm["UploadId"] = uploadId;
            using DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, connectionString);
            SaveFileDetail(connectionString, objWriter, null, dicParm);
        }

        public static int UploadWholeFromFileSystem(string fileName, string uploadId, MemoryStream stream, bool isChunk, TempFileUploadConfig tempFileConfig)
        {
            int rowId = 0;
            Dictionary<string, dynamic> dicParm = new()
            {
                { "ClientId", tempFileConfig.ClientId },
                { "TableName", "TEMP_DOCUMENT_STORAGE" },
                { "FieldContentName", "FILE_CONTENT" },
                { "FieldRowIDName", "ROW_ID" },
                { "FileName", fileName },
                { "UploadId", uploadId },
                { "IsChunk", isChunk }
            };

            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, tempFileConfig.ConnectionString))
            {
                rowId = SaveFileDetail(tempFileConfig.ConnectionString, objWriter, stream, dicParm);
            }

            return rowId;
        }
        private static int SaveFileDetail(string connectionStr, DbWriter objWriter, MemoryStream mStream, Dictionary<string, dynamic> parm)
        {
            string sTableName = parm["TableName"];
            string FieldContentName = parm["FieldContentName"];
            string FieldRowIDName = parm["FieldRowIDName"];
            int iRowId;
            if (DbFactory.GetDatabaseType(connectionStr) == eDatabaseType.DBMS_IS_ORACLE)
            {
                iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStr, "SELECT SEQ_" + sTableName + "_" + FieldRowIDName + ".NEXTVAL FROM DUAL"));
                objWriter.Fields.Add(FieldRowIDName, iRowId);
                objWriter.Execute();
                if (mStream != null)
                    FileStorageCommon.DBStorageforOracleWithMemStrm(iRowId, mStream, connectionStr, sTableName, FieldContentName, FieldRowIDName);
            }
            else
            {
                objWriter.Fields.Add(FieldRowIDName, 0, System.Data.ParameterDirection.Output);
                objWriter.JoinSQL = "SELECT @" + FieldRowIDName + " = SCOPE_IDENTITY();";
                Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                iRowId = Convert.ToInt32(retValues[FieldRowIDName]);
                if (mStream != null)
                    FileStorageCommon.DBStorageforSQLWithMemStrm(iRowId, mStream, connectionStr, sTableName, FieldContentName, FieldRowIDName);
            }

            return iRowId;
        }

        private static void Merge(ref FileStream outPutFile, FileData chunk, string FileName, TempFileUploadConfig tempFileConfig)
        {
            byte[] buffer = new byte[1024];
            outPutFile ??= new FileStream(Path.Combine(tempFileConfig.UserLocalPath, FileName), FileMode.OpenOrCreate, FileAccess.Write);
            FileStream inputTempFile = new (Path.Combine(tempFileConfig.UserLocalPath, chunk.FileName), FileMode.OpenOrCreate, FileAccess.Read);

            int bytesRead;
            while ((bytesRead = inputTempFile.Read(buffer, 0, 1024)) > 0)
            {
                outPutFile.Write(buffer, 0, bytesRead);
            }
            inputTempFile.Close();
        }
    }
}