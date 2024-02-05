// <copyright file="DatabaseStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.TempFileStorage
{
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Collections.Generic;
    using System.IO;

    public class TempDatabaseStorage : ITempFileStorage
    {
        /// <summary>
        /// inserts the whole file into the Temp DatabaseStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp DatabaseStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {
            FileResponse response = null;
            int isSucessCount = 0;
            string fileName;
            using MemoryStream stream = new();
            fileData.CopyTo(stream);
            stream.Position = 0;
            int chunckSize = 1000000; //1MB
            int totalChunks = (int)(stream.Length / chunckSize);
            Guid UploadId = Guid.NewGuid();
            if (totalChunks > 1)
            {
                int rowId = 0;
                totalChunks++;
                for (int i = 0; i < totalChunks; i++)
                {
                    fileName = $"{Path.GetFileNameWithoutExtension(fileData.FileName)}$^${i}$^${UploadId}{Path.GetExtension(fileData.FileName)}";
                    long position = (i * (long)chunckSize);
                    int toRead = (int)Math.Min(stream.Length - position, chunckSize);
                    byte[] buffer = new byte[toRead];
                    stream.Read(buffer, 0, buffer.Length);
                    Dictionary<string, dynamic> dicParm = new()
                    {
                        ["ClientId"] = tempFileConfig.ClientId,
                        ["TableName"] = "TEMP_CHUNK_STORAGE",
                        ["FieldContentName"] = "FILE_CONTENT",
                        ["FieldRowIDName"] = "ROW_ID",
                        ["UploadId"] = UploadId.ToString(),
                        ["FileName"] = fileName,
                        ["ChunkNumber"] = i,
                        ["ChunkSize"] = totalChunks
                    };

                    using var ms = new MemoryStream(buffer);
                    using DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, tempFileConfig.ConnectionString);
                    rowId = SaveFileDetail(tempFileConfig.ConnectionString, objWriter, ms, dicParm);
                }
                if (rowId > 0)
                {
                    isSucessCount = TempDbStroageProcess(fileData.FileName, UploadId, null, true, tempFileConfig);
                }
            }
            else
            {
                isSucessCount = TempDbStroageProcess(fileData.FileName, UploadId, stream, false, tempFileConfig);
            }
            if (isSucessCount > 0)
            {
                response = new FileResponse
                {
                    FileName = fileData.FileName,
                    UploadId = UploadId.ToString(),
                    Success = true
                };
            }
            return response;
        }

        /// <summary>
        /// inserts the chunk into the Temp DatabaseStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp DatabaseStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig)
        {
            FileResponse response = null;
            int irowId;
            Dictionary<string, dynamic> dicParm = new ()
            {
                ["TableName"] = "TEMP_CHUNK_STORAGE",
                ["ClientId"] = tempFileConfig.ClientId,
                ["FieldContentName"] = "FILE_CONTENT",
                ["FieldRowIDName"] = "ROW_ID",
                ["UploadId"] = fileData.UploadId,
                ["FileName"] = fileData.FileName,
                ["ChunkNumber"] = fileData.ChunkNumber,
                ["ChunkSize"] = fileData.ChunkSize
            };

            using (MemoryStream ms = new())
            {
                fileData.File.CopyTo(ms);
                ms.Position = 0;
                using DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, tempFileConfig.ConnectionString);
                irowId = SaveFileDetail(tempFileConfig.ConnectionString, objWriter, ms, dicParm);
            }

            if (irowId > 0)
            {
                response = new FileResponse
                {
                    FileName = fileData.FileName,
                    UploadId = fileData.UploadId,
                    Success = true
                };
            }
            return response;
        }
        /// <summary>
        /// Gte File for DB
        /// </summary>
        /// <param name="uploadId">The uploadId</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>Get File detail</returns>
        public FileDetail GetFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig)
        {
            string TableName = "TEMP_DOCUMENT_STORAGE";
            string FileConentFieldName = "FILE_CONTENT";
            FileDetail fileDetail = new FileDetail();
            fileDetail.FileContent = new MemoryStream();
            List<StreamedUploadDocumentType> FileContentList = new List<StreamedUploadDocumentType>();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDbByUploadId(TableName, FileConentFieldName, uploadId, tempFileConfig.ConnectionString);

            if (fileContent != null && fileContent.IsChunk)
            {
                TableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(TableName, fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
                fileDetail.FileName = fileContent.FileName;
            }
            else if (fileContent != null)
            {
                FileContentList.Add(fileContent);
                fileDetail.FileName = fileContent.FileName;
            }
            foreach (var strm in FileContentList)
            {
                MemoryStream ms = new MemoryStream(strm.FileContents);
                ms.CopyTo(fileDetail.FileContent);
                ms.Close();
            }
            fileDetail.FileContent.Position = 0;
            return fileDetail;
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
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
            int rowId;
            FileResponse response = null;
            string connectionStr = tempFileConfig.ConnectionString;
           
            Dictionary<string, dynamic> parms = new()
            {
                { "ClientId", tempFileConfig.ClientId },
                { "TableName", "TEMP_DOCUMENT_STORAGE" },
                { "FieldContentName", "FILE_CONTENT" },
                { "FieldRowIDName", "ROW_ID" },
                { "FileName", fileDetails.FileName },
                { "UploadId", fileDetails.UploadId },
                { "IsChunk", 1 }
            };

            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(parms, tempFileConfig.ConnectionString))
            {
                rowId = SaveFileDetail(connectionStr, objWriter, null, parms);
            }

            if (rowId > 0)
            {
                response = new FileResponse
                {
                    FileName = fileDetails.FileName,
                    UploadId = fileDetails.UploadId,
                    Success = true
                };
            }

            return response;
        }

        public FileResponse MergeChunks(string uploadId, string fileName, TempFileUploadConfig tempFileConfig)
        {
            int rowId;
            FileResponse response = null;
            string connectionStr = tempFileConfig.ConnectionString;
            Dictionary<string, dynamic> parms = new()
            {
                { "TableName", "TEMP_DOCUMENT_STORAGE" },
                { "FieldContentName", "FILE_CONTENT" },
                { "FieldRowIDName", "ROW_ID" },
                { "FileName",fileName },
                { "UploadId",uploadId },
                { "IsChunk", true }
            };

            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(parms, tempFileConfig.ConnectionString))
            {
                rowId = SaveFileDetail(connectionStr, objWriter, null, parms);
            }

            if (rowId > 0)
            {
                response = new FileResponse
                {
                    FileName = fileName,
                    UploadId = uploadId,
                    Success = true
                };
            }

            return response;
        }

        /// <summary>
        /// RemoveFile form db
        /// </summary>
        /// <param name="fileName">The FileName</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse RemoveFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig)
        {
            string tabelName = "TEMP_DOCUMENT_STORAGE";
            String chunkTableName = "TEMP_CHUNK_STORAGE";
            int ret = FileStorageCommon.RemoveFileFromDB(tabelName, chunkTableName, fileName, uploadId, tempFileConfig.ConnectionString);
            FileResponse response;
            if (ret > 0)
            {
                response = new FileResponse
                {
                    FileName = fileName,
                    Success = true
                };
            }
            else
            {
                response = new FileResponse
                {
                    FileName = fileName,
                    Success = false
                };
            }
            return response;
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

        public static int TempDbStroageProcess(string fileName, Guid uploadId, MemoryStream stream, bool isChunk, TempFileUploadConfig tempFileConfig)
        {
            int rowId = 0;
            string newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}$^${uploadId}{Path.GetExtension(fileName)}";
            Dictionary<string, dynamic> dicParm = new ()
            {
                { "ClientId", tempFileConfig.ClientId },
                { "TableName", "TEMP_DOCUMENT_STORAGE" },
                { "FieldContentName", "FILE_CONTENT" },
                { "FieldRowIDName", "ROW_ID" },
                { "FileName", newFileName },
                { "UploadId", uploadId },
                { "IsChunk", isChunk }
            };

            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, tempFileConfig.ConnectionString))
            {
                rowId = SaveFileDetail(tempFileConfig.ConnectionString, objWriter, stream, dicParm);
            }

            return rowId;
        }
    }
}