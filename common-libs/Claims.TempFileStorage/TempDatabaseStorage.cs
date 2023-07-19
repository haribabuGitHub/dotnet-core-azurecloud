// <copyright file="DatabaseStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Common;
using Claims.Db;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;

namespace Claims.TempFileStorage
{
    public class TempDatabaseStorage : ITempFileStorage
    {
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
            string FileName = fileData.FileName + "$^$" + fileData.ChunkNumber + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            fileData.FileName = FileName;
            Dictionary<string, dynamic> dicParm = new Dictionary<string, dynamic>();
            dicParm["TableName"] = "TEMP_CHUNK_STORAGE";
            dicParm["ClientId"] = tempFileConfig.ClientId;
            dicParm["FieldContentName"] = "FILE_CONTENT";
            dicParm["FieldRowIDName"] = "ROW_ID";

            dicParm["UploadId"] = fileData.UploadId;
            dicParm["FileName"] = FileName;
            dicParm["ChunkNumber"] = fileData.ChunkNumber;
            dicParm["ChunkSize"] = fileData.ChunkSize;
            using (MemoryStream ms = new MemoryStream())
            {
                fileData.File.CopyTo(ms);
                ms.Position = 0;
                using (DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, tempFileConfig.ConnectionString))
                {
                    irowId = SaveFileDetail(tempFileConfig.ConnectionString, objWriter, ms, dicParm);
                }
            }
            if (irowId > 0)
            {
                response = new FileResponse
                {
                    FileName = FileName,
                    UploadId = fileData.UploadId,
                    Success = true
                };
            }
            return response;
        }

        /// <summary>
        /// inserts the whole file into the Temp DatabaseStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to Temp DatabaseStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {
            MemoryStream stream = null;
            try
            {
                FileResponse response = null;
                int isSucessCount = 0;
                string FileName;
                Dictionary<string, dynamic> dicParm = null;
                stream = new MemoryStream();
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
                        FileName = fileData.FileName + "$^$" + i + "$^$" + UploadId;
                        long position = (i * (long)chunckSize);
                        int toRead = (int)Math.Min(stream.Length - position, chunckSize);
                        byte[] buffer = new byte[toRead];
                        stream.Read(buffer, 0, buffer.Length);
                        dicParm = new Dictionary<string, dynamic>();
                        dicParm["ClientId"] = tempFileConfig.ClientId;
                        dicParm["TableName"]= "TEMP_CHUNK_STORAGE";
                        dicParm["FieldContentName"] = "FILE_CONTENT";
                        dicParm["FieldRowIDName"] = "ROW_ID";

                        dicParm["UploadId"] = UploadId.ToString();
                        dicParm["FileName"] = FileName;
                        dicParm["ChunkNumber"] = i;
                        dicParm["ChunkSize"] = totalChunks;
                        using (var ms = new MemoryStream(buffer))
                        {
                            using (DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, tempFileConfig.ConnectionString))
                            {
                                rowId= SaveFileDetail(tempFileConfig.ConnectionString, objWriter, ms, dicParm);
                            }
                        }
                    }
                    if (rowId > 0)
                    {
                        isSucessCount= TempDbStroageProcess(fileData.FileName, UploadId, null, true, tempFileConfig);
                    }
                }
                else
                {
                    isSucessCount= TempDbStroageProcess(fileData.FileName, UploadId, stream, false, tempFileConfig);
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
           
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                    stream.Dispose();
                }
            }

        }

        /// <summary>
        /// Gte File for DB
        /// </summary>
        /// <param name="FileName">The FileName</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>Get File detail</returns>
        public FileDetail GetFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            string TableName = "TEMP_DOCUMENT_STORAGE";
            string FileConentFieldName = "FILE_CONTENT";
            FileDetail fileDetail = new FileDetail();
            fileDetail.FileContent = new MemoryStream();
            List<StreamedUploadDocumentType> FileContentList = new List<StreamedUploadDocumentType>();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDb(TableName, FileConentFieldName, FileName, tempFileConfig.ConnectionString);

            if (fileContent != null && fileContent.IsChunk)
            {
                TableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(TableName,fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
            }
            else if (fileContent != null)
            {
                FileContentList.Add(fileContent);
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
        private int TempDbStroageProcess(string fileName, Guid UploadId, MemoryStream stream, bool IsChunk, TempFileUploadConfig tempFileConfig)
        {
            int iRowId = 0;
           string FileName = fileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Dictionary<string, dynamic> dicParm = new Dictionary<string, dynamic>();
            dicParm["ClientId"] = tempFileConfig.ClientId;
            dicParm.Add("TableName", "TEMP_DOCUMENT_STORAGE");
            dicParm.Add("FieldContentName", "FILE_CONTENT");
            dicParm.Add("FieldRowIDName", "ROW_ID");

            dicParm.Add("FileName", FileName);
            dicParm.Add("UploadId", UploadId);
            dicParm.Add("IsChunk", IsChunk);
            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, tempFileConfig.ConnectionString))
            {
                iRowId= SaveFileDetail(tempFileConfig.ConnectionString, objWriter, stream, dicParm);
            }
            return iRowId;
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
            int iRowId;
            FileResponse response= null;
            string connectionStr = tempFileConfig.ConnectionString;
            string FileName = fileDetails.FileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Dictionary<string, dynamic> parms = new Dictionary<string, dynamic>();
            parms["ClientId"] = tempFileConfig.ClientId;
            parms.Add("TableName", "TEMP_DOCUMENT_STORAGE");
            parms.Add("FieldContentName", "FILE_CONTENT");
            parms.Add("FieldRowIDName", "ROW_ID");
            parms.Add("FileName", FileName);
            parms.Add("UploadId", fileDetails.UploadId);
            parms.Add("IsChunk", true);

            using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(parms, tempFileConfig.ConnectionString))
            {
                iRowId = SaveFileDetail(connectionStr, objWriter, null, parms);
            }

            if (iRowId > 0)
            {
                response = new FileResponse
                {
                    FileName = FileName,
                    UploadId = fileDetails.UploadId,
                    Success = true

                };
            }
            return response;
        }

        public string GetUploadId(string FileName, TempFileUploadConfig tempFileConfig)
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssFFF");
        }

        private static void DBStorageforSQLWithMemStrm(int iRowId, MemoryStream mStream, string sConnenctionString, string sTableName)
        private static string RemoveNameValuePair(string sSource, string sItemName)
        /// <summary>
        private static List<StreamedUploadDocumentType> GetChunksFromDb(string uploadId, TempFileUploadConfig tempFileConfig)
        /// RemoveFile form db
        /// </summary>
        /// <param name="FileName">The FileName</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse RemoveFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            string tabelName = "TEMP_DOCUMENT_STORAGE";
            String chunkTableName = "TEMP_CHUNK_STORAGE";
            int ret= FileStorageCommon.RemoveFileFromDB(tabelName, chunkTableName,FileName, tempFileConfig.ConnectionString);
            FileResponse response;
            if (ret > 0)
            {
                response = new FileResponse
                {
                    FileName = FileName,
                    Success = true
                };
            }
            else
            {
                response = new FileResponse
                {
                    FileName = FileName,
                    Success = false
                };
            }
            return response;
        }

        private int SaveFileDetail(string connectionStr, DbWriter objWriter, MemoryStream mStream, Dictionary<string, dynamic> parm)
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

    }
}
