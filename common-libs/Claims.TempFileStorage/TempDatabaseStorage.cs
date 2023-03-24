// <copyright file="DatabaseStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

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
            try
            {
                FileResponse response = null;
                int irowId;
                string FileName = fileData.FileName + "$^$" + fileData.ChunkNumber + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
                fileData.FileName = FileName;
                Dictionary<string, dynamic> dicParm = new Dictionary<string, dynamic>();
                dicParm["UploadId"] = fileData.UploadId;
                dicParm["FileName"] = FileName;
                dicParm["ChunkNumber"] = fileData.ChunkNumber;
                dicParm["ChunkSize"] = fileData.ChunkSize;
                using (MemoryStream ms = new MemoryStream())
                {
                    fileData.File.CopyTo(ms);
                    ms.Position = 0;
                    irowId = AddChunksInDb(dicParm, ms, tempFileConfig);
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
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            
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
                    totalChunks++;
                    for (int i = 0; i < totalChunks; i++)
                    {
                        FileName = fileData.FileName + "$^$" + i + "$^$" + UploadId;
                        long position = (i * (long)chunckSize);
                        int toRead = (int)Math.Min(stream.Length - position, chunckSize);
                        byte[] buffer = new byte[toRead];
                        stream.Read(buffer, 0, buffer.Length);
                        dicParm = new Dictionary<string, dynamic>();
                        dicParm["UploadId"] = UploadId.ToString();
                        dicParm["FileName"] = FileName;
                        dicParm["ChunkNumber"] = i;
                        dicParm["ChunkSize"] = totalChunks;
                        using (var ms = new MemoryStream(buffer))
                        {
                            AddChunksInDb(dicParm, ms, tempFileConfig);
                        }
                    }

                    TempDbStroageProcess(fileData.FileName, UploadId, null, true, tempFileConfig);
                }
                else
                {
                    TempDbStroageProcess(fileData.FileName, UploadId, stream, false, tempFileConfig);
                }
                FileResponse response = new FileResponse
                {
                    FileName = fileData.FileName,
                    UploadId = UploadId.ToString(),
                    Success = true
                };
                return response;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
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
            FileDetail fileDetail = new FileDetail();
            fileDetail.FileContent = new MemoryStream();
            List<StreamedUploadDocumentType> Finalfile = GetFilesFromTempDocDb(FileName, tempFileConfig);
            foreach (var strm in Finalfile)
            {
                MemoryStream ms = new MemoryStream(strm.FileContents);
                ms.CopyTo(fileDetail.FileContent);
                ms.Close();
            }
            fileDetail.FileContent.Position = 0;
            return fileDetail;
        }
        private void TempDbStroageProcess(string fileName, Guid UploadId, MemoryStream stream, bool IsChunk, TempFileUploadConfig tempFileConfig)
        {
           string FileName = fileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Dictionary<string, dynamic> dicParm = new Dictionary<string, dynamic>();
            dicParm.Add("fileName", FileName);
            dicParm.Add("UploadId", UploadId);
            dicParm.Add("IsChunk", IsChunk);
            AddFileInTempDbStorage(dicParm, stream, tempFileConfig);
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
            string FileName = fileDetails.FileName + "$^$" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Dictionary<string, dynamic> parms = new Dictionary<string, dynamic>();
            parms.Add("fileName", FileName);
            parms.Add("UploadId", fileDetails.UploadId);
            parms.Add("IsChunk", true);
            iRowId = AddFileInTempDbStorage(parms, null, tempFileConfig);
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

        private int AddChunksInDb(Dictionary<string,dynamic> parm, MemoryStream chunkStream, TempFileUploadConfig tempFileConfig)
        {
            string sTableName = "TEMP_CHUNK_STORAGE";
            DbWriter objWriter = null;
            int iRowId;
            try
            {
                objWriter = DbFactory.GetDbWriter(tempFileConfig.ConnectionString);
                objWriter.Tables.Add(sTableName);
                objWriter.Fields.Add("FILENAME", parm["FileName"]);
                objWriter.Fields.Add("CHUNK_NUMBER", parm["ChunkNumber"]);
                objWriter.Fields.Add("UPLOAD_ID", parm["UploadId"]);
                iRowId = SaveFileDetail(tempFileConfig, objWriter, chunkStream, sTableName);
                return iRowId;

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            finally
            {
                if (objWriter != null)
                {
                    objWriter.Dispose();
                }
            }
        }
        private int SaveFileDetail(TempFileUploadConfig tempFileConfig, DbWriter objWriter, MemoryStream mStream, string sTableName)
        {
            int iRowId;
            if (DbFactory.GetDatabaseType(tempFileConfig.ConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
            {
                iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(tempFileConfig.ConnectionString, "SELECT SEQ_DOCUMENT_STORAGE_ROW_ID.NEXTVAL FROM DUAL"));
                objWriter.Fields.Add("ROW_ID", iRowId);
                objWriter.Execute();
                if (mStream != null)
                    DBStorageforOracleWithMemStrm(iRowId, mStream, tempFileConfig.ConnectionString);
            }
            else
            {
                objWriter.Fields.Add("ROW_ID", 0, System.Data.ParameterDirection.Output);
                objWriter.JoinSQL = "SELECT @ROW_ID = SCOPE_IDENTITY();";
                Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                iRowId = Convert.ToInt32(retValues["ROW_ID"]);
                if (mStream != null)
                    DBStorageforSQLWithMemStrm(iRowId, mStream, tempFileConfig.ConnectionString, sTableName);
            }
            return iRowId;
        }

        private void DBStorageforSQLWithMemStrm(int iRowId, MemoryStream mStream, string sConnenctionString, string sTableName)
        {
            BinaryReader br = null;
            SqlConnection sqlCon = null;
            SqlCommand sqlCmd = null, cmdUploadBinary = null;
            int BUFFER_LENGTH = 12768, Offset = 0;
            string sNewConnString;
            Byte[] Buffer = null;
            SqlParameter OffsetParam, BytesParam;
            try
            {
                br = new System.IO.BinaryReader(mStream);
                Offset = 0;

                Buffer = br.ReadBytes(BUFFER_LENGTH);


                sNewConnString = sConnenctionString.Substring(sConnenctionString.IndexOf(';') + 1);
                sqlCon = new SqlConnection(sNewConnString);

                sqlCmd = new SqlCommand("SET NOCOUNT ON;UPDATE " + sTableName + " SET FILE_CONTENT = 0x0 WHERE ROW_ID =" + iRowId, sqlCon);
                sqlCmd.CommandTimeout = 6000;
                sqlCon.Open();
                sqlCmd.ExecuteNonQuery();
                cmdUploadBinary = new SqlCommand();
                cmdUploadBinary.Connection = sqlCon;
                cmdUploadBinary.CommandTimeout = 6000;
                cmdUploadBinary.CommandText = "UPDATE " + sTableName + " SET FILE_CONTENT.write(@Bytes,@Offset," + Buffer.Length + ") WHERE ROW_ID =" + iRowId;


                OffsetParam = cmdUploadBinary.Parameters.Add("@Offset", SqlDbType.Int);
                OffsetParam.Value = Offset;
                BytesParam = cmdUploadBinary.Parameters.Add("@Bytes", SqlDbType.Binary, BUFFER_LENGTH);
                BytesParam.Value = Buffer;

                while (Buffer.Length > 0)
                {
                    cmdUploadBinary.ExecuteNonQuery();
                    Offset += Buffer.Length;
                    OffsetParam.Value = Offset;
                    Buffer = br.ReadBytes(BUFFER_LENGTH);
                    BytesParam.Value = Buffer;
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            finally
            {
                sqlCon.Close();
                br.Close();
                cmdUploadBinary.Dispose();
                sqlCmd.Dispose();
                mStream.Close();

            }
        }

        private void DBStorageforOracleWithMemStrm(int iRowId, MemoryStream mStream, string sConnectionString)
        {
            StringBuilder strDocDbCmd = new StringBuilder();
            string strDbmsCmd = string.Empty;
            string strDbmsParam = string.Empty;
            string strDocDbParam = string.Empty;
            try
            {
                strDbmsCmd = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";
                strDbmsParam = "TempBLOB";
                strDocDbParam = "TEXT_Lob";
                strDocDbCmd.Append("UPDATE TEMP_DOCUMENT_STORAGE SET FILE_CONTENT=:TEXT_Lob WHERE ROW_ID=");
                strDocDbCmd.Append(iRowId);
                string connString = TranslateConnectionStringToNative(sConnectionString);
                OracleBlobWriter(mStream, connString, strDbmsCmd, strDbmsParam, strDocDbCmd.ToString(), strDocDbParam);
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }

        public string TranslateConnectionStringToNative(string sConnectionString)
        {
            string strParsedConnectionString = string.Empty, strProviderConnectionString = string.Empty;

            strParsedConnectionString = RemoveNameValuePair(sConnectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";
            strProviderConnectionString = Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase);
            return strProviderConnectionString;

        }
        private string RemoveNameValuePair(string sSource, string sItemName)
        {
            string[] sPairs = sSource.Split(';');
            string[] sPair = null;
            for (int i = 0; i < sPairs.Length; i++)
            {
                sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().Equals(sItemName, StringComparison.OrdinalIgnoreCase))
                    return String.Join(";", sPairs, 0, i) + String.Join(";", sPairs, i + 1, ((sPairs.Length - i) - 1));
            }
            return sSource;
        }

        private void OracleBlobWriter(Stream sourceStream, string connString, string declarationCmd, string declarationParameterName, string updateCmd, string updateParameterName)
        {
            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            OracleBlob myLob = null;
            OracleTransaction orclTrans = null;
            String strSQL = string.Empty;
            int offset = 0;
            byte[] b_Buffer = null;
            int BUFFER_LENGTH = 32768;
            BinaryReader b_Reader = null;
            try
            {
                b_Reader = new System.IO.BinaryReader(sourceStream);

                orclCon = new OracleConnection(connString);

                using (orclCon)
                {
                    orclCon.Open();
                    orclTrans = orclCon.BeginTransaction();
                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    strSQL = declarationCmd;
                    OracleParameter parmData = new OracleParameter();
                    parmData.Direction = ParameterDirection.Output;
                    parmData.OracleDbType = OracleDbType.Blob;
                    parmData.ParameterName = declarationParameterName;
                    orclCmd.Parameters.Add(parmData);
                    orclCmd.CommandText = strSQL;
                    orclCmd.ExecuteNonQuery();

                    myLob = (OracleBlob)orclCmd.Parameters[0].Value;
                    b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                    while (b_Buffer.Length > 0)
                    {
                        myLob.Write(b_Buffer, offset, b_Buffer.Length);

                        b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                    }
                    myLob.Write(b_Buffer, offset, b_Buffer.Length);
                    strSQL = updateCmd;
                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    parmData = new OracleParameter();
                    parmData.Direction = ParameterDirection.Input;
                    parmData.OracleDbType = OracleDbType.Blob;
                    parmData.ParameterName = updateParameterName;
                    parmData.Value = myLob;
                    orclCmd.Parameters.Add(parmData);
                    orclCmd.CommandText = strSQL;
                    orclCmd.ExecuteNonQuery();
                    orclTrans.Commit();
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            finally
            {
                b_Reader.Close();
                sourceStream.Close();
                orclCmd.Dispose();
                orclCon.Close();
            }
        }


        /// <summary>
        /// Retrieve multiple files matching the Criteria
        /// </summary>
        /// <param name="fileUploaddetail">fileUploaddetail</param>
        /// <param name="tempFileConfig">tempFileConfig</param>
        /// <returns>List of StreamedUploadDocumentType containing FileContents, FileName</returns>
        private List<StreamedUploadDocumentType> GetChunksFromDb(string uploadId, TempFileUploadConfig tempFileConfig)
        {
            List<StreamedUploadDocumentType> fileDetails = null;
            string sSql;
            StreamedUploadDocumentType objImport = null;
            try
            {
                sSql = "SELECT FILENAME, FILE_CONTENT FROM TEMP_CHUNK_STORAGE WHERE UPLOAD_ID = '" + uploadId + "' ORDER BY CHUNK_NUMBER ASC";
                fileDetails = new List<StreamedUploadDocumentType>();
                using (DbReader objRdr = DbFactory.GetDbReader(tempFileConfig.ConnectionString, sSql))
                {
                    while (objRdr.Read())
                    {
                        objImport = new StreamedUploadDocumentType();
                        objImport.FileName = objRdr["FILENAME"].ToString();
                        objImport.FileContents = objRdr.GetAllBytes("FILE_CONTENT");
                        fileDetails.Add(objImport);
                    }
                }

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            return fileDetails;

        }

        private int AddFileInTempDbStorage(Dictionary<string, dynamic> parm, MemoryStream mStream, TempFileUploadConfig tempFileConfig)
        {
            string sTableName = "TEMP_DOCUMENT_STORAGE";
            DbWriter objWriter = null;
            int iRowId;
            try
            {
                objWriter = DbFactory.GetDbWriter(tempFileConfig.ConnectionString);
                objWriter.Tables.Add(sTableName);
                objWriter.Fields.Add("FILENAME", parm["fileName"]);
                objWriter.Fields.Add("IS_CHUNK", parm["IsChunk"]);
                objWriter.Fields.Add("UPLOAD_ID", parm["UploadId"]);
                iRowId = SaveFileDetail(tempFileConfig, objWriter, mStream, sTableName);
                return iRowId;

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            finally
            {
                if (objWriter != null)
                {
                    objWriter.Dispose();
                }
                
            }
        }

        private List<StreamedUploadDocumentType> GetFilesFromTempDocDb(string filename, TempFileUploadConfig tempFileConfig)
        {
            string sSql;
            bool isChunk = false;
            string uploadId = string.Empty;
            List<StreamedUploadDocumentType> FileContentList = new List<StreamedUploadDocumentType>();
            StreamedUploadDocumentType FileContent = null;
            try
            {
                sSql = "SELECT FILENAME,FILE_CONTENT,IS_CHUNK,UPLOAD_ID FROM TEMP_DOCUMENT_STORAGE WHERE FILENAME = '" + filename + "'";
                
                using (DbReader objRdr = DbFactory.GetDbReader(tempFileConfig.ConnectionString, sSql))
                {
                    while (objRdr.Read())
                    {
                        FileContent = new StreamedUploadDocumentType();
                        FileContent.FileContents = objRdr.GetAllBytes("FILE_CONTENT");
                        FileContent.FileName = objRdr.GetString("FILENAME");
                        isChunk = objRdr.GetBoolean("IS_CHUNK");
                        uploadId = objRdr.GetString("UPLOAD_ID");
                    }
                }
                if (isChunk)
                {
                    FileContentList = GetChunksFromDb(uploadId, tempFileConfig);
                }
                else if(FileContent != null)
                {
                    FileContentList.Add(FileContent);
                }

            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
            return FileContentList;

        }

        /// <summary>
        /// RemoveFile form db
        /// </summary>
        /// <param name="FileName">The FileName</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>FileResponse</returns>
        public FileResponse RemoveFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            string sSql;
            bool isChunk = false;
            string uploadId = string.Empty;
            Dictionary<string, object> dictParams;
            int ret;
            try
            {
                sSql = string.Format("SELECT IS_CHUNK,UPLOAD_ID FROM TEMP_DOCUMENT_STORAGE WHERE FILENAME ='{0}'", FileName);
               

                using (DbReader objRdr = DbFactory.GetDbReader(tempFileConfig.ConnectionString, sSql))
                {
                    while (objRdr.Read())
                    {
                        isChunk = objRdr.GetBoolean("IS_CHUNK");
                        uploadId = objRdr.GetString("UPLOAD_ID");
                    }
                }

                dictParams = new Dictionary<string, object>();
                dictParams.Add("filename", FileName);
                sSql = string.Format("DELETE FROM TEMP_DOCUMENT_STORAGE WHERE FILENAME ={0}", "~filename~");
                ret = DbFactory.ExecuteNonQuery(tempFileConfig.ConnectionString, sSql, dictParams);
                if (isChunk)
                {
                    dictParams = new Dictionary<string, object>();
                    dictParams.Add("UploadId", uploadId);
                    sSql = string.Format("DELETE FROM TEMP_CHUNK_STORAGE WHERE UPLOAD_ID ={0}", "~UploadId~");
                    ret = DbFactory.ExecuteNonQuery(tempFileConfig.ConnectionString, sSql, dictParams);
                }
                FileResponse response;
                if (ret > 0)
                {
                    response = new FileResponse
                    {
                        FileName = FileName,
                        UploadId = uploadId,
                        Success = true
                    };
                }
                else
                {
                    response = new FileResponse
                    {
                        FileName = FileName,
                        UploadId = uploadId,
                        Success = false
                    };
                }
                return response;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(p_objException.Message);
            }
        }
       
    }
}
