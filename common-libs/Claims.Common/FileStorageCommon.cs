namespace Claims.Common
{
    using Claims.Db;
    using Claims.Models;
    using Oracle.ManagedDataAccess.Client;
    using Oracle.ManagedDataAccess.Types;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;

    public static class FileStorageCommon
    {
        public static string RegenFileName(string fileName)
        {
            string newFileName;
            if (fileName.Contains('.'))
            {
                string[] nameSplit = fileName.Split('.');
                newFileName = $"{string.Join("", nameSplit.Take(nameSplit.Length - 1))}{DateTime.Now:yyyyMMddHHmmss}.{nameSplit.Last()}";
            }
            else
            {
                newFileName = $"{fileName}{DateTime.Now:yyyyMMddHHmmss}";
            }

            return newFileName;
        }

        public static List<FileData> GetChunkDetailsFromFileSystem(string uploadId, TempFileUploadConfig tempFileConfig)
        {
            List<string> files = Directory.GetFiles(Path.Combine(tempFileConfig.UserLocalPath), $"*{uploadId}*").ToList();
            List<FileData> fileDetails = new();
            files.ForEach(file =>
            {
                string[] chunkDetails = file.Split("$^$");
                FileData fileData = new()
                {
                    UploadId = uploadId,
                    FileName = Path.GetFileName(file),
                    ChunkNumber = Conversion.ConvertStrToInteger(chunkDetails[1])
                };
                fileDetails.Add(fileData);
            });
            return fileDetails;
        }

        public static StreamedUploadDocumentType GetFilesFromDb(string tableName, string fileConentFieldName, string filename, string connectionStr)
        {
            string sSql;
            StreamedUploadDocumentType fileContent = null;

            sSql = $"SELECT FILENAME, {fileConentFieldName}, IS_CHUNK, UPLOAD_ID FROM {tableName} WHERE FILENAME = '{filename}'";
            using (DbReader objRdr = DbFactory.GetDbReader(connectionStr, sSql))
            {
                while (objRdr.Read())
                {
                    fileContent = new ()
                    {
                        FileContents = objRdr.GetAllBytes(fileConentFieldName),
                        FileName = objRdr.GetString("FILENAME"),
                        IsChunk = objRdr.GetBoolean("IS_CHUNK"),
                        UploadId = objRdr.GetString("UPLOAD_ID")
                    };
                }
            }

            return fileContent;
        }

        public static StreamedUploadDocumentType GetFilesFromDbByUploadId(string tableName, string fileConentFieldName, string uploadId, string connectionStr)
        {
            string sSql;
            StreamedUploadDocumentType fileContent = null;

            sSql = $"SELECT FILENAME, {fileConentFieldName}, IS_CHUNK FROM {tableName} WHERE UPLOAD_ID = '{uploadId}'";
            using (DbReader objRdr = DbFactory.GetDbReader(connectionStr, sSql))
            {
                if (objRdr.Read())
                {
                    fileContent = new()
                    {
                        FileContents = objRdr.GetAllBytes(fileConentFieldName),
                        FileName = objRdr.GetString("FILENAME"),
                        IsChunk = objRdr.GetBoolean("IS_CHUNK"),
                        UploadId = uploadId
                    };
                }
            }

            return fileContent;
        }

        /// <summary>
        /// Retrieve multiple files matching the Criteria
        /// </summary>
        /// <param name="fileUploaddetail">fileUploaddetail</param>
        /// <param name="tempFileConfig">tempFileConfig</param>
        /// <returns>List of StreamedUploadDocumentType containing FileContents, FileName</returns>
        public static List<StreamedUploadDocumentType> GetChunksFromDb(string tableName, string uploadId, string connectionStr, int clientId)
        {
            string sSql = $"SELECT FILENAME,CHUNK_NUMBER, FILE_CONTENT,UPLOAD_ID FROM {tableName} WHERE UPLOAD_ID = '{uploadId}' ORDER BY CHUNK_NUMBER ASC";
            List<StreamedUploadDocumentType> fileDetails = new ();
            using (DbReader objRdr = DbFactory.GetDbReader(connectionStr, sSql))
            {
                while (objRdr.Read())
                {
                    StreamedUploadDocumentType objImport = new()
                    {
                        FileName = objRdr["FILENAME"].ToString(),
                        FileContents = objRdr.GetAllBytes("FILE_CONTENT"),
                        UploadId = objRdr["UPLOAD_ID"].ToString(),
                        ChunkNumber = Conversion.ConvertObjToInt(objRdr["CHUNK_NUMBER"], clientId)
                    };

                    fileDetails.Add(objImport);
                }
            }

            return fileDetails;
        }

        public static DbWriter AddFileInDbStorage(Dictionary<string, dynamic> parm, string connectionStr)
        {
            DbWriter objWriter;
            objWriter = DbFactory.GetDbWriter(connectionStr);
            objWriter.Tables.Add(parm["TableName"]);
            objWriter.Fields.Add("FILENAME", parm["FileName"]);
            objWriter.Fields.Add("IS_CHUNK", parm["IsChunk"]);
            objWriter.Fields.Add("UPLOAD_ID", parm["UploadId"]);
            return objWriter;
        }

        public static DbWriter AddChunksInDb(Dictionary<string, dynamic> parm, string connectionStr)
        {
            DbWriter objWriter;
            objWriter = DbFactory.GetDbWriter(connectionStr);
            objWriter.Tables.Add(parm["TableName"]);
            objWriter.Fields.Add("FILENAME", parm["FileName"]);
            objWriter.Fields.Add("CHUNK_NUMBER", parm["ChunkNumber"]);
            objWriter.Fields.Add("UPLOAD_ID", parm["UploadId"]);
            return objWriter;
        }

        public static void DBStorageforOracleWithMemStrm(int rowId, MemoryStream stream, string connectionString, string tableName, string fieldContentName, string fieldRowIDName)
        {
            StringBuilder strDocDbCmd = new ();
            string strDbmsCmd = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";
            string strDbmsParam = "TempBLOB";
            string strDocDbParam = "TEXT_Lob";
            strDocDbCmd.Append($"UPDATE {tableName} SET {fieldContentName}=:TEXT_Lob WHERE {fieldRowIDName}=");
            strDocDbCmd.Append(rowId);
            string connString = TranslateConnectionStringToNative(connectionString);
            OracleBlobWriter(stream, connString, strDbmsCmd, strDbmsParam, strDocDbCmd.ToString(), strDocDbParam);
        }

        public static void DBStorageforSQLWithMemStrm(int rowId, MemoryStream stream, string connenctionString, string tableName, string fieldContentName, string fieldRowIDName)
        {
            int BUFFER_LENGTH = 12768;
            string sNewConnString;
            SqlParameter OffsetParam, BytesParam;
            using BinaryReader br = new(stream);
            int offset = 0;
            byte[] Buffer = br.ReadBytes(BUFFER_LENGTH);
            sNewConnString = connenctionString[(connenctionString.IndexOf(';') + 1)..];
            using SqlConnection sqlCon = new (sNewConnString);
            using SqlCommand sqlCmd = new ($"SET NOCOUNT ON;UPDATE {tableName} SET {fieldContentName} = 0x0 WHERE {fieldRowIDName} ={rowId}", sqlCon)
            {
                CommandTimeout = 6000
            };
            sqlCon.Open();
            sqlCmd.ExecuteNonQuery();

            using SqlCommand cmdUploadBinary = new ();
            cmdUploadBinary.Connection = sqlCon;
            cmdUploadBinary.CommandTimeout = 6000;
            cmdUploadBinary.CommandText = $"UPDATE {tableName} SET {fieldContentName}.write(@Bytes,@Offset,{Buffer.Length}) WHERE {fieldRowIDName} ={rowId}";
            OffsetParam = cmdUploadBinary.Parameters.Add("@Offset", SqlDbType.Int);
            OffsetParam.Value = offset;
            BytesParam = cmdUploadBinary.Parameters.Add("@Bytes", SqlDbType.Binary, BUFFER_LENGTH);
            BytesParam.Value = Buffer;

            while (Buffer.Length > 0)
            {
                cmdUploadBinary.ExecuteNonQuery();
                offset += Buffer.Length;
                OffsetParam.Value = offset;
                Buffer = br.ReadBytes(BUFFER_LENGTH);
                BytesParam.Value = Buffer;
            }
        }

        private static string TranslateConnectionStringToNative(string connectionString)
        {
            string strParsedConnectionString = RemoveNameValuePair(connectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";
            string strProviderConnectionString = Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase);
            return strProviderConnectionString;
        }

        private static string RemoveNameValuePair(string source, string itemName)
        {
            string[] sPairs = source.Split(';');
            for (int i = 0; i < sPairs.Length; i++)
            {
                string[] sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    return $"{string.Join(";", sPairs, 0, i)}{string.Join(";", sPairs, i + 1, sPairs.Length - i - 1)}";
            }

            return source;
        }

        private static void OracleBlobWriter(Stream sourceStream, string connString, string declarationCmd, string declarationParameterName, string updateCmd, string updateParameterName)
        {
            OracleCommand orclCmd = null;
            int offset = 0;
            int BUFFER_LENGTH = 32768;
            try
            {
                using BinaryReader b_Reader = new (sourceStream);
                OracleConnection orclCon = new (connString);
                using (orclCon)
                {
                    orclCon.Open();
                    OracleTransaction orclTrans = orclCon.BeginTransaction();
                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    string strSQL = declarationCmd;
                    OracleParameter parmData = new()
                    {
                        Direction = ParameterDirection.Output,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = declarationParameterName,
                    };
                    orclCmd.Parameters.Add(parmData);
                    orclCmd.CommandText = strSQL;
                    orclCmd.ExecuteNonQuery();

                    OracleBlob myLob = (OracleBlob)orclCmd.Parameters[0].Value;
                    byte[] b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                    while (b_Buffer.Length > 0)
                    {
                        myLob.Write(b_Buffer, offset, b_Buffer.Length);
                        b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                    }
                    myLob.Write(b_Buffer, offset, b_Buffer.Length);
                    strSQL = updateCmd;
                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    parmData = new()
                    {
                        Direction = ParameterDirection.Input,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = updateParameterName,
                        Value = myLob,
                    };
                    orclCmd.Parameters.Add(parmData);
                    orclCmd.CommandText = strSQL;
                    orclCmd.ExecuteNonQuery();
                    orclTrans.Commit();
                }
            }
            finally
            {
                sourceStream.Close();
                orclCmd.Dispose();
            }
        }

        /// RemoveFile form db
        /// </summary>
        /// <param name="FileName">The FileName</param>
        /// <param name="ConnectionStr"> which needs to Connectionstring ,folder path </param>
        /// <returns>retrun Count</returns>
        public static int RemoveFileFromDB(string tableName, string chunkTableName, string fileName, string uploadId, string connectionStr)
        {
            bool isChunk = false;
            int ret;
            Dictionary<string, object> dictParams = new()
            {
                { "filename", fileName },
                { "uploadId", uploadId }
            };

            string sql = $"SELECT IS_CHUNK,UPLOAD_ID FROM {tableName} WHERE FILENAME =~filename~ and Upload_ID = ~uploadId~";
            using (DbReader objRdr = DbFactory.ExecuteReader(connectionStr, sql, dictParams))
            {
                if (objRdr.Read())
                {
                    isChunk = objRdr.GetBoolean("IS_CHUNK");
                }
            }

            sql = $"DELETE FROM {tableName} WHERE FILENAME =~filename~ AND Upload_id = ~uploadId~";
            ret = DbFactory.ExecuteNonQuery(connectionStr, sql, dictParams);
            if (isChunk)
            {
                dictParams = new ()
                {
                    { "UploadId", uploadId }
                };
                sql = $"DELETE FROM {chunkTableName} WHERE UPLOAD_ID = ~UploadId~";
                ret = DbFactory.ExecuteNonQuery(connectionStr, sql, dictParams);
            }

            return ret;
        }

        public static int RemoveFileFromDB(string tableName, string chunkTableName, string fileName, string connectionStr)
        {
            bool isChunk = false;
            string uploadId = string.Empty;
            int ret;
            Dictionary<string, object> dictParams = new()
            {
                { "filename", fileName },
            };

            string sql = $"SELECT IS_CHUNK,UPLOAD_ID FROM {tableName} WHERE FILENAME =~filename~";
            using (DbReader objRdr = DbFactory.ExecuteReader(connectionStr, sql, dictParams))
            {
                if (objRdr.Read())
                {
                    isChunk = objRdr.GetBoolean("IS_CHUNK");
                }
            }

            sql = $"DELETE FROM {tableName} WHERE FILENAME =~filename~ AND Upload_id = ~uploadId~";
            ret = DbFactory.ExecuteNonQuery(connectionStr, sql, dictParams);
            if (isChunk)
            {
                dictParams = new()
                {
                    { "UploadId", uploadId }
                };
                sql = $"DELETE FROM {chunkTableName} WHERE UPLOAD_ID = ~UploadId~";
                ret = DbFactory.ExecuteNonQuery(connectionStr, sql, dictParams);
            }

            return ret;
        }
    }
}