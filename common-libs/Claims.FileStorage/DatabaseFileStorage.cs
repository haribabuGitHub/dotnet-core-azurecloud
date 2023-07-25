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
        public FileDetail GetFile(string FileName, string GlobalDocPath, int ClientId)
        {
            string TableName = "DOCUMENT_STORAGE";
            string FileConentFieldName = "DOC_BLOB";
            FileDetail fileDetail = new FileDetail();
            fileDetail.FileContent = new MemoryStream();
            List<StreamedUploadDocumentType> FileContentList = new List<StreamedUploadDocumentType>();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDb(TableName, FileConentFieldName, FileName, GlobalDocPath);

            if (fileContent != null && fileContent.IsChunk)
            {
                TableName = "DOCUMENT_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(TableName, fileContent.UploadId, GlobalDocPath, ClientId);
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

        public FileResponse AddFile(string FileName, TempFileUploadConfig tempFileConfig, string GlobalDocPath)
        {
            int IsSuccessCount = 0;
            FileResponse response  ;
            Dictionary<string, dynamic> dicParm;
            string tempTableName = "TEMP_DOCUMENT_STORAGE";
            string FileConentFieldName = "FILE_CONTENT";
            bool isFileExists =  FileExists("DOCUMENT_STORAGE", FileName, GlobalDocPath);
            if(isFileExists)
            {
                throw new RMAppException(Globalization.GetString("FileStorageManager.FileExists.Error", tempFileConfig.ClientId));
            }
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDb(tempTableName, FileConentFieldName, FileName, tempFileConfig.ConnectionString);
            if (fileContent != null && fileContent.IsChunk)
            {
                int iRowId = 0;
                dicParm = new Dictionary<string, dynamic>();
                List<StreamedUploadDocumentType> FileContentList;
                tempTableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(tempTableName,fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
                foreach (var strm in FileContentList)
                {
                    MemoryStream ms = new MemoryStream(strm.FileContents);
                    dicParm["ClientId"] = tempFileConfig.ClientId;
                    dicParm["TableName"] = "DOCUMENT_CHUNK_STORAGE";
                    dicParm["FieldRowIDName"] = "ROW_ID";
                    dicParm["FieldContentName"] = "FILE_CONTENT";
                    dicParm["UploadId"] = strm.UploadId.ToString();
                    dicParm["FileName"] = strm.FileName;
                    dicParm["ChunkNumber"] = strm.ChunkNumber;

                    using (DbWriter objWriter = FileStorageCommon.AddChunksInDb(dicParm, GlobalDocPath))
                    {
                        iRowId = SaveFileDetail(GlobalDocPath, objWriter, ms, dicParm);
                    }

                    ms.Close();
                }
                if(iRowId > 0)
                {
                    dicParm.Add("IsChunk", true);
                    dicParm["TableName"] = "DOCUMENT_STORAGE";
                    dicParm["FieldContentName"] = "DOC_BLOB";
                    dicParm["FieldRowIDName"]= "STORAGE_ID";
                    dicParm["FileName"] = FileName;
                    using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, GlobalDocPath))
                    {
                        objWriter.Fields.Add("STORE_TYPE", 0);
                        IsSuccessCount = SaveFileDetail(GlobalDocPath, objWriter, null, dicParm);
                    }
                }
            }
            else if (fileContent != null)
            {
                MemoryStream ms = new MemoryStream(fileContent.FileContents);
                dicParm = new Dictionary<string, dynamic>();
                dicParm["TableName"]= "DOCUMENT_STORAGE";
                dicParm["ClientId"] = tempFileConfig.ClientId;
                dicParm["FieldContentName"] ="DOC_BLOB";
                dicParm.Add("FileName", FileName);
                dicParm["UploadId"]= fileContent.UploadId;
                dicParm["FieldRowIDName"]= "STORAGE_ID";
                dicParm["IsChunk"]= false;
                using (DbWriter objWriter = FileStorageCommon.AddFileInDbStorage(dicParm, GlobalDocPath))
                {
                    objWriter.Fields.Add("STORE_TYPE", 0);
                    IsSuccessCount = SaveFileDetail(GlobalDocPath, objWriter, ms, dicParm);
                }
            }

            if(fileContent != null && IsSuccessCount > 0)
            {
                response = new FileResponse();
                response.FileName = fileContent.FileName;
                response.UploadId = fileContent.UploadId;
                response.Success = true;
            }
            else
            {
                response = new FileResponse();
                response.Success = false;
            }
            return response;
        }

        public FileResponse RemoveFile(string FileName, string GlobalDocPath)
        {
            string tabelName = "DOCUMENT_STORAGE";
            String chunkTableName = "DOCUMENT_CHUNK_STORAGE";
            int ret = FileStorageCommon.RemoveFileFromDB(tabelName, chunkTableName, FileName, GlobalDocPath);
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

        private static int SaveFileDetail(string connectionStr, DbWriter objWriter, MemoryStream? mStream, Dictionary<string, dynamic> parm)
        {
            string sTableName = parm["TableName"];
            string FieldContentName = parm["FieldContentName"];
            string FieldRowIDName = parm["FieldRowIDName"];
            int ClientId = parm["ClientId"];
            int iRowId = GetNextUID(sTableName, connectionStr, ClientId);
            objWriter.Fields.Add(FieldRowIDName, iRowId);
            objWriter.Execute();
            if (DbFactory.GetDatabaseType(connectionStr) == eDatabaseType.DBMS_IS_ORACLE)
            {
                if (mStream != null)
                    FileStorageCommon.DBStorageforOracleWithMemStrm(iRowId, mStream, connectionStr, sTableName, FieldContentName, FieldRowIDName);
            }
            else
            {
                
                if (mStream != null)
                    FileStorageCommon.DBStorageforSQLWithMemStrm(iRowId, mStream, connectionStr, sTableName, FieldContentName, FieldRowIDName);
            }
            return iRowId;
        }

        /// <summary>
        ///	This method retrieves and increments the current unique ids counter for 
        /// Document Storage table. 		
        /// </summary>
        /// <param name="p_sTableName">Document Storage table name</param>
        /// <param name="m_sDestinationStoragePath">m_sDestinationStoragePath</param>
        /// <param name="m_iClientId">m_iClientId</param>
        /// <returns>Unique Storage Id</returns>
        private static int GetNextUID(string p_sTableName, string m_sDestinationStoragePath,int m_iClientId)
        {
            int iNextUID = 0;
            int iRows = 0;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                ValidateDestinationStoragePath(m_sDestinationStoragePath, m_iClientId);
                DbConnection objConn;
                using (objConn = DbFactory.GetDbConnection(m_sDestinationStoragePath))
                {
                    StringBuilder sbSql = new StringBuilder();
                    do
                    {
                        if (objConn is not null && objConn.State != ConnectionState.Open)
                        {
                            objConn.Open();

                            sbSql.Remove(0, sbSql.Length);
                            sbSql.Append(" SELECT NEXT_UNIQUE_ID FROM DOCSTORE_IDS WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'");

                            using (DbReader objReader = objConn.ExecuteReader(sbSql.ToString()))
                            {
                                while (objReader.Read())
                                {
                                    iNextUID = Conversion.ConvertObjToInt(objReader.GetValue("NEXT_UNIQUE_ID"), m_iClientId);
                                }
                            }
                            if (iNextUID == 0)
                            {
                                CheckiNextUID(m_iClientId, true, "FileStorageManager.GetNextUID.NoSuchTable");
                            }
                            int iOrigUID = iNextUID;
                            iNextUID = IncrementNextUID(iOrigUID, iNextUID);

                            Dictionary<string, dynamic> dictParm = new Dictionary<string, dynamic>();
                            dictParm.Add("p_sTableName", p_sTableName);
                            dictParm.Add("iNextUID", iNextUID);
                            dictParm.Add("iOrigUID", iOrigUID);
                            dictParm.Add("ERROR_RETRY_COUNT", ERROR_RETRY_COUNT);
                            dictParm.Add("m_iClientId", m_iClientId);

                            iRows = GetUpdateNextRowId(objConn, sbSql, dictParm, ref iErrRetryCount);
                        }

                        if (iRows == 1)
                        {
                            return iNextUID - 1;
                        }
                        else
                            iCollisionRetryCount++;

                    } while ((iErrRetryCount < ERROR_RETRY_COUNT) && (iCollisionRetryCount < COLLISION_RETRY_COUNT));
                    CollisionTimeout(iCollisionRetryCount, COLLISION_RETRY_COUNT, m_iClientId);

                    return 0;
                }
            }
            catch (Exception p_objException)
            {
                    throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.Error", m_iClientId), p_objException);
            }
        }

        private static int GetUpdateNextRowId(DbConnection objConn, StringBuilder sbSql, Dictionary<string, dynamic> dictParm, ref int iErrRetryCount)
        {
            string p_sTableName = dictParm["p_sTableName"];
            int iNextUID = dictParm["iNextUID"];
            int iOrigUID = dictParm["iOrigUID"];
            int ERROR_RETRY_COUNT = dictParm["ERROR_RETRY_COUNT"];
            int m_iClientId = dictParm["m_iClientId"];

            int iRows = 0;
            try
            {
                iRows = UpdateStorageNextUniqueId(objConn, p_sTableName, iNextUID, sbSql, iOrigUID);
            }
            catch (Exception p_objException)
            {
                iErrRetryCount++;
                ErrorRetryCount(iErrRetryCount, ERROR_RETRY_COUNT, m_iClientId, p_objException);
            }

            return iRows;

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
        /// ValidateDestinationStoragePath.
        /// </summary>
        private static void ValidateDestinationStoragePath(string m_sDestinationStoragePath,int m_iClientId)
        {
            if ((m_sDestinationStoragePath == null) || (m_sDestinationStoragePath.Trim() == ""))
            {
                throw new InvalidValueException
                    (Globalization.GetString("FileStorageManager.DeleteFile.DestPathNotSpecified", m_iClientId));
            }
        }
        private static void CollisionTimeout(int collisionRetryCount, int colRetryCnt,int m_iClientId)
        {
            if (collisionRetryCount >= colRetryCnt)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.CollisionTimeout", m_iClientId));
            }
        }

        
        private static int IncrementNextUID(int iOrigUID, int iNextUID) => iOrigUID != default ? iNextUID + 1 : 2;

        private static int UpdateStorageNextUniqueId(DbConnection objConn, string p_sTableName, int iNextUID, StringBuilder sbSql, int iOrigUID)
        {
            sbSql.Remove(0, sbSql.Length);
            sbSql.Append("UPDATE DOCSTORE_IDS SET NEXT_UNIQUE_ID = " + iNextUID);
            sbSql.Append(" WHERE SYSTEM_TABLE_NAME = '" + p_sTableName + "'");
            if (iOrigUID != 0)
            {
                sbSql.Append(" AND NEXT_UNIQUE_ID = " + iOrigUID);
            }

            return objConn.ExecuteNonQuery(sbSql.ToString());
        }

        private static void ErrorRetryCount(int errRetryCount, int rtyCount,int m_iClientId, Exception p_objException)
        {
            if (errRetryCount >= rtyCount)
            {
                throw new RMAppException
                    (Globalization.GetString("FileStorageManager.GetNextUID.ErrorModifyingDB", m_iClientId), p_objException);
            }
        }

        private static bool FileExists(string TableName, string p_sFileName, string m_sDestinationStoragePath)
        {
            bool bFileExist = false;
                StringBuilder sbSql = new StringBuilder();
                sbSql.Remove(0, sbSql.Length);
                sbSql.Append("SELECT FILENAME FROM " + TableName + " WHERE ");
                sbSql.Append(" UPPER(FILENAME) = UPPER('" + p_sFileName + "') ");
                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(m_sDestinationStoragePath, sbSql.ToString()))
                {
                    bFileExist = CheckIfReader(objReader);
                }
                return bFileExist;
            
        }
        /// <summary>
        /// Check record.
        /// </summary>
        /// <param name="objReader">objReader.</param>
        /// <returns></returns>
        private static bool CheckIfReader(DbReader objReader)
        {
            if (objReader.Read())
            {
                return true;
            }
            return false;
        }

    }
    
}
