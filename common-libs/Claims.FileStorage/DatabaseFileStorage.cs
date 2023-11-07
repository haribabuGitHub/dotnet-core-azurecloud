using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using System.Data;
using System.Text;

namespace Claims.FileStorage
{
    public class DatabaseFileStorage : IFileStorage
    {

        /// <summary>
        /// Adds the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="tempFileConfig">The temporary file configuration.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <returns></returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        public FileResponse AddFile(string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string globalDocPath)
        {
            Dictionary<string, dynamic> dicParm;
            int rowId = 0;
            int IsSuccessCount = 0;
            FileResponse response;
            string tempTableName = "TEMP_DOCUMENT_STORAGE";
            string fileConentFieldName = "FILE_CONTENT";
            bool isFileExists = FileExists("DOCUMENT_STORAGE", fileName, globalDocPath);
            if (isFileExists)
            {
                fileName = FileStorageCommon.RegenFileName(fileName);
            }

            if (tempFileConfig.TempLocationType.Equals("FileSystem"))
            {
                return UploadChunksFromFileSystem(fileName, uploadId, tempFileConfig, globalDocPath);
            }


            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDbByUploadId(tempTableName, fileConentFieldName, uploadId, tempFileConfig.ConnectionString);
            if (fileContent != null && fileContent.IsChunk)
            {
                dicParm = new Dictionary<string, dynamic>();
                List<StreamedUploadDocumentType> FileContentList;
                tempTableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(tempTableName, fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
                foreach (var strm in FileContentList)
                {
                    using MemoryStream ms = new(strm.FileContents);
                    dicParm["ClientId"] = tempFileConfig.ClientId;
                    dicParm["TableName"] = "DOCUMENT_CHUNK_STORAGE";
                    dicParm["FieldRowIDName"] = "ROW_ID";
                    dicParm["FieldContentName"] = "FILE_CONTENT";
                    dicParm["UploadId"] = strm.UploadId.ToString();
                    dicParm["FileName"] = fileName;
                    dicParm["ChunkNumber"] = strm.ChunkNumber;
                    using DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, globalDocPath);
                    rowId = SaveFileDetail(globalDocPath, objWriter, ms, dicParm);
                }
                if (rowId > 0)
                {
                    dicParm.Add("IsChunk", true);
                    dicParm["TableName"] = "DOCUMENT_STORAGE";
                    dicParm["FieldContentName"] = "DOC_BLOB";
                    dicParm["FieldRowIDName"] = "STORAGE_ID";
                    dicParm["FileName"] = fileName;
                    using DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, globalDocPath);
                    objWriter.Fields.Add("STORE_TYPE", 0);
                    IsSuccessCount = SaveFileDetail(globalDocPath, objWriter, null, dicParm);
                }

                
            }
            else if (fileContent != null)
            {
                using MemoryStream ms = new(fileContent.FileContents);
                dicParm = new()
                {
                    { "TableName", "DOCUMENT_STORAGE" },
                    { "ClientId", tempFileConfig.ClientId },
                    { "FieldContentName", "DOC_BLOB" },
                    { "FileName", fileName },
                    { "UploadId", fileContent.UploadId },
                    { "FieldRowIDName", "STORAGE_ID" },
                    { "IsChunk", false }
                };
                using DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, globalDocPath);
                objWriter.Fields.Add("STORE_TYPE", 0);
                IsSuccessCount = SaveFileDetail(globalDocPath, objWriter, ms, dicParm);
            }

            if (fileContent is not null && IsSuccessCount > 0)
            {
                response = new()
                {
                    FileName = fileContent.FileName,
                    UploadId = fileContent.UploadId,
                    Success = true,
                };
            }
            else
            {
                response = new()
                {
                    Success = false,
                };
            }

            return response;
        }

        private static FileResponse UploadChunksFromFileSystem(string fileName, string uploadId, TempFileUploadConfig tempFileConfig, string globalDocPath)
        {
            Dictionary<string, dynamic> dicParm = new();
            FileResponse response;
            int rowId = default;
            int IsSuccessCount = default;
            List<FileData> fileDetails = FileStorageCommon.GetChunkDetailsFromFileSystem(uploadId, tempFileConfig);
            fileDetails.ForEach(fileData =>
            {
                using FileStream fs = File.OpenRead(Path.Combine(tempFileConfig.UserLocalPath, fileData.FileName));
                using MemoryStream ms = new ();
                fs.CopyTo(ms);

                dicParm = new()
                {
                    ["TableName"] = "DOCUMENT_CHUNK_STORAGE",
                    ["ClientId"] = tempFileConfig.ClientId,
                    ["FieldContentName"] = "FILE_CONTENT",
                    ["FieldRowIDName"] = "ROW_ID",
                    ["UploadId"] = fileData.UploadId,
                    ["FileName"] = fileName,
                    ["ChunkNumber"] = fileData.ChunkNumber,
                    ["ChunkSize"] = fileData.ChunkSize
                };

                ms.Position = 0;
                using DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, globalDocPath);
                rowId = SaveFileDetail(globalDocPath, objWriter, ms, dicParm);
            });

            if (rowId > 0)
            {
                dicParm.Add("IsChunk", true);
                dicParm["TableName"] = "DOCUMENT_STORAGE";
                dicParm["FieldContentName"] = "DOC_BLOB";
                dicParm["FieldRowIDName"] = "STORAGE_ID";
                dicParm["FileName"] = fileName;
                using DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, globalDocPath);
                objWriter.Fields.Add("STORE_TYPE", 0);
                IsSuccessCount = SaveFileDetail(globalDocPath, objWriter, null, dicParm);
            }

            if (IsSuccessCount > 0)
            {
                response = new()
                {
                    FileName = fileName,
                    UploadId = uploadId,
                    Success = true,
                };
            }
            else
            {
                response = new()
                {
                    Success = false,
                };
            }

            return response;
        }

        /// <summary>
        /// Gets the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <returns></returns>
        public FileDetail GetFile(string fileName, string globalDocPath, int clientId)
        {
            string tableName = "DOCUMENT_STORAGE";
            string fileConentFieldName = "DOC_BLOB";
            FileDetail fileDetail = new()
            {
                FileContent = new MemoryStream()
            };

            List<StreamedUploadDocumentType> fileContents = new();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDb(tableName, fileConentFieldName, fileName, globalDocPath);

            if (fileContent is not null)
            {
                if (fileContent.IsChunk)
                {
                    tableName = "DOCUMENT_CHUNK_STORAGE";
                    fileContents = FileStorageCommon.GetChunksFromDb(tableName, fileContent.UploadId, globalDocPath, clientId);
                }
                else
                {
                    fileContents.Add(fileContent);
                }
            }

            fileContents.ForEach(strm =>
            {
                using MemoryStream ms = new(strm.FileContents);
                ms.CopyTo(fileDetail.FileContent);
                ms.Close();
            });

            fileDetail.FileContent.Position = 0;
            return fileDetail;
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="globalDocPath">The global document path.</param>
        /// <returns></returns>
        public FileResponse RemoveFile(string fileName, string globalDocPath)
        {
            string tabelName = "DOCUMENT_STORAGE";
            string chunkTableName = "DOCUMENT_CHUNK_STORAGE";
            int ret = FileStorageCommon.RemoveFileFromDB(tabelName, chunkTableName, fileName, null, globalDocPath);
            FileResponse response = new()
            {
                FileName = fileName,
                Success = ret > 0
            };

            return response;
        }

        /// <summary>
        /// CheckiNextUID.
        /// </summary>
        /// <param name="objReader">isThrowEx.</param>
        /// <param name="isThrowEx">isThrowEx.</param>
        /// <param name="errorMsgContent">errorMsgContent.</param>
        /// <returns></returns>
        private static void CheckiNextUID(int m_iClientId, bool isThrowEx, string errorMsgContent)
        {
            if (isThrowEx)
            {
                throw new RMAppException(Globalization.GetString(errorMsgContent, m_iClientId));
            }
        }

        /// <summary>
        /// Collisions the timeout.
        /// </summary>
        /// <param name="collisionRetryCount">The collision retry count.</param>
        /// <param name="colRetryCnt">The col retry count.</param>
        /// <param name="m_iClientId">The m i client identifier.</param>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        private static void CollisionTimeout(int collisionRetryCount, int colRetryCnt, int m_iClientId)
        {
            if (collisionRetryCount >= colRetryCnt)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.CollisionTimeout", m_iClientId));
            }
        }

        /// <summary>
        /// Errors the retry count.
        /// </summary>
        /// <param name="errRetryCount">The error retry count.</param>
        /// <param name="rtyCount">The rty count.</param>
        /// <param name="m_iClientId">The m i client identifier.</param>
        /// <param name="p_objException">The p object exception.</param>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        private static void ErrorRetryCount(int errRetryCount, int rtyCount, int m_iClientId, Exception p_objException)
        {
            if (errRetryCount >= rtyCount)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.ErrorModifyingDB", m_iClientId), p_objException);
            }
        }

        /// <summary>
        /// Files the exists.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="destinationStoragePath">The destination storage path.</param>
        /// <returns>Is file exists.</returns>
        private static bool FileExists(string tableName, string fileName, string destinationStoragePath)
        {
            bool bFileExist = false;
            StringBuilder sbSql = new();
            sbSql.Append($"SELECT FILENAME FROM {tableName} WHERE UPPER(FILENAME) = UPPER('{fileName}') ");
            using (DbReader objReader = DbFactory.GetDbReader(destinationStoragePath, sbSql.ToString()))
            {
                bFileExist = objReader.Read();
            }

            return bFileExist;
        }

        /// <summary>
        ///	This method retrieves and increments the current unique ids counter for 
        /// Document Storage table. 		
        /// </summary>
        /// <param name="tableName">Document Storage table name</param>
        /// <param name="destinationStoragePath">m_sDestinationStoragePath</param>
        /// <param name="clientId">m_iClientId</param>
        /// <returns>Unique Storage Id</returns>
        private static int GetNextUID(string tableName, string destinationStoragePath, int clientId)
        {
            int nextUID = 0;
            int rows = 0;
            int collisionRetryCount = 0;
            int errRetryCount = 0;
            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                ValidateDestinationStoragePath(destinationStoragePath, clientId);
                DbConnection connection;
                using (connection = DbFactory.GetDbConnection(destinationStoragePath))
                {
                    StringBuilder query = new();
                    do
                    {
                        if (connection is not null && connection.State != ConnectionState.Open)
                        {
                            connection.Open();
                            query.Remove(0, query.Length);
                            query.Append(" SELECT NEXT_UNIQUE_ID FROM DOCSTORE_IDS WHERE SYSTEM_TABLE_NAME = '" + tableName + "'");

                            using (DbReader reader = connection.ExecuteReader(query.ToString()))
                            {
                                while (reader.Read())
                                {
                                    nextUID = Conversion.ConvertObjToInt(reader.GetValue("NEXT_UNIQUE_ID"), clientId);
                                }
                            }
                            if (nextUID == 0)
                            {
                                CheckiNextUID(clientId, true, "FileStorageManager.GetNextUID.NoSuchTable");
                            }

                            int origUID = nextUID;
                            nextUID = IncrementNextUID(origUID, nextUID);
                            Dictionary<string, dynamic> dictParm = new()
                            {
                                { "p_sTableName", tableName },
                                { "iNextUID", nextUID },
                                { "iOrigUID", origUID },
                                { "ERROR_RETRY_COUNT", ERROR_RETRY_COUNT },
                                { "m_iClientId", clientId }
                            };

                            rows = GetUpdateNextRowId(connection, dictParm, ref errRetryCount);
                        }

                        if (rows == 1)
                        {
                            return nextUID - 1;
                        }
                        else
                        {
                            collisionRetryCount++;
                        }

                    } while ((errRetryCount < ERROR_RETRY_COUNT) && (collisionRetryCount < COLLISION_RETRY_COUNT));
                    CollisionTimeout(collisionRetryCount, COLLISION_RETRY_COUNT, clientId);
                    return 0;
                }
            }
            catch (Exception exception)
            {
                throw new RMAppException
                (Globalization.GetString("FileStorageManager.GetNextUID.Error", clientId), exception);
            }
        }

        private static int GetUpdateNextRowId(DbConnection objConn, Dictionary<string, dynamic> dictParm, ref int errRetryCount)
        {
            string tableName = dictParm["p_sTableName"];
            int nextUID = dictParm["iNextUID"];
            int origUID = dictParm["iOrigUID"];
            int ERROR_RETRY_COUNT = dictParm["ERROR_RETRY_COUNT"];
            int clientId = dictParm["m_iClientId"];

            int rows = 0;
            try
            {
                rows = UpdateStorageNextUniqueId(objConn, tableName, nextUID, origUID);
            }
            catch (Exception p_objException)
            {
                errRetryCount++;
                ErrorRetryCount(errRetryCount, ERROR_RETRY_COUNT, clientId, p_objException);
            }

            return rows;
        }

        private static int IncrementNextUID(int iOrigUID, int iNextUID) => iOrigUID != default ? iNextUID + 1 : 2;

        private static int SaveFileDetail(string connectionStr, DbWriter writer, MemoryStream? stream, Dictionary<string, dynamic> parm)
        {
            string tableName = parm["TableName"];
            string fieldContentName = parm["FieldContentName"];
            string fieldRowIdName = parm["FieldRowIDName"];
            int ClientId = parm["ClientId"];
            int rowId = GetNextUID(tableName, connectionStr, ClientId);
            writer.Fields.Add(fieldRowIdName, rowId);
            writer.Execute();
            if (stream != null)
            {
                if (DbFactory.GetDatabaseType(connectionStr) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    FileStorageCommon.DBStorageforOracleWithMemStrm(rowId, stream, connectionStr, tableName, fieldContentName, fieldRowIdName);
                }
                else
                {
                    FileStorageCommon.DBStorageforSQLWithMemStrm(rowId, stream, connectionStr, tableName, fieldContentName, fieldRowIdName);
                }
            }

            return rowId;
        }

        private static int UpdateStorageNextUniqueId(DbConnection connection, string tableName, int nextUID, int origUID)
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"UPDATE DOCSTORE_IDS SET NEXT_UNIQUE_ID = {nextUID}");
            stringBuilder.Append($" WHERE SYSTEM_TABLE_NAME = '{tableName}'");
            if (origUID != 0)
            {
                stringBuilder.Append($" AND NEXT_UNIQUE_ID = {origUID}");
            }

            return connection.ExecuteNonQuery(stringBuilder.ToString());
        }

        /// <summary>
        /// ValidateDestinationStoragePath.
        /// </summary>
        private static void ValidateDestinationStoragePath(string destinationStoragePath, int clientId)
        {
            if (string.IsNullOrWhiteSpace(destinationStoragePath))
            {
                throw new InvalidValueException
                    (Globalization.GetString("FileStorageManager.DeleteFile.DestPathNotSpecified", clientId));
            }
        }
    }
}