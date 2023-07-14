using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using static Claims.Models.Enums;
using System.Threading.Tasks;
using System.Threading;

namespace Claims.Common
{
    public static class FileStorageCommon
    {
        public static StreamedUploadDocumentType GetFilesFromDb(string tableName, string fileConentFieldName, string filename, string connectionStr)
        {
            string sSql;
            StreamedUploadDocumentType FileContent = null;

            sSql = "SELECT FILENAME," + fileConentFieldName + ",IS_CHUNK,UPLOAD_ID FROM " + tableName + " WHERE FILENAME = '" + filename + "'";
            using (DbReader objRdr = DbFactory.GetDbReader(connectionStr, sSql))
            {
                while (objRdr.Read())
                {
                    FileContent = new StreamedUploadDocumentType();
                    FileContent.FileContents = objRdr.GetAllBytes(fileConentFieldName);
                    FileContent.FileName = objRdr.GetString("FILENAME");
                    FileContent.IsChunk = objRdr.GetBoolean("IS_CHUNK");
                    FileContent.UploadId = objRdr.GetString("UPLOAD_ID");
                }
            }

            return FileContent;

        }

        /// <summary>
        /// Retrieve multiple files matching the Criteria
        /// </summary>
        /// <param name="fileUploaddetail">fileUploaddetail</param>
        /// <param name="tempFileConfig">tempFileConfig</param>
        /// <returns>List of StreamedUploadDocumentType containing FileContents, FileName</returns>
        public static List<StreamedUploadDocumentType> GetChunksFromDb(string tableName, string uploadId, string connectionStr, int clientId)
        {
            List<StreamedUploadDocumentType> fileDetails = null;
            string sSql;
            StreamedUploadDocumentType objImport = null;

            sSql = "SELECT FILENAME,CHUNK_NUMBER, FILE_CONTENT,UPLOAD_ID FROM " + tableName + " WHERE UPLOAD_ID = '" + uploadId + "' ORDER BY CHUNK_NUMBER ASC";
            fileDetails = new List<StreamedUploadDocumentType>();
            using (DbReader objRdr = DbFactory.GetDbReader(connectionStr, sSql))
            {
                while (objRdr.Read())
                {
                    objImport = new StreamedUploadDocumentType();
                    objImport.FileName = objRdr["FILENAME"].ToString();
                    objImport.FileContents = objRdr.GetAllBytes("FILE_CONTENT");
                    objImport.UploadId = objRdr["UPLOAD_ID"].ToString();
                    objImport.ChunkNumber = Conversion.ConvertObjToInt(objRdr["CHUNK_NUMBER"], clientId);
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

        public static void DBStorageforOracleWithMemStrm(int iRowId, MemoryStream mStream, string sConnectionString, string sTableName, string FieldContentName, string FieldRowIDName)
        {
            StringBuilder strDocDbCmd = new StringBuilder();
            string strDbmsCmd = string.Empty;
            string strDbmsParam = string.Empty;
            string strDocDbParam = string.Empty;

            strDbmsCmd = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";
            strDbmsParam = "TempBLOB";
            strDocDbParam = "TEXT_Lob";
            strDocDbCmd.Append("UPDATE " + sTableName + " SET " + FieldContentName + "=:TEXT_Lob WHERE " + FieldRowIDName + "=");
            strDocDbCmd.Append(iRowId);
            string connString = TranslateConnectionStringToNative(sConnectionString);
            OracleBlobWriter(mStream, connString, strDbmsCmd, strDbmsParam, strDocDbCmd.ToString(), strDocDbParam);
        }
        public static void DBStorageforSQLWithMemStrm(int iRowId, MemoryStream mStream, string sConnenctionString, string sTableName, string FieldContentName, string FieldRowIDName)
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

                sqlCmd = new SqlCommand("SET NOCOUNT ON;UPDATE " + sTableName + " SET " + FieldContentName + " = 0x0 WHERE " + FieldRowIDName + " =" + iRowId, sqlCon);
                sqlCmd.CommandTimeout = 6000;
                sqlCon.Open();
                sqlCmd.ExecuteNonQuery();
                cmdUploadBinary = new SqlCommand();
                cmdUploadBinary.Connection = sqlCon;
                cmdUploadBinary.CommandTimeout = 6000;
                cmdUploadBinary.CommandText = "UPDATE " + sTableName + " SET " + FieldContentName + ".write(@Bytes,@Offset," + Buffer.Length + ") WHERE " + FieldRowIDName + " =" + iRowId;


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
            finally
            {
                sqlCon.Close();
                br.Close();
                cmdUploadBinary.Dispose();
                sqlCmd.Dispose();
                mStream.Close();

            }
        }
        private static string TranslateConnectionStringToNative(string sConnectionString)
        {
            string strParsedConnectionString = string.Empty, strProviderConnectionString = string.Empty;
            strParsedConnectionString = RemoveNameValuePair(sConnectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";
            strProviderConnectionString = Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase);
            return strProviderConnectionString;
        }
        private static string RemoveNameValuePair(string sSource, string sItemName)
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
        private static void OracleBlobWriter(Stream sourceStream, string connString, string declarationCmd, string declarationParameterName, string updateCmd, string updateParameterName)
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
            finally
            {
                b_Reader.Close();
                sourceStream.Close();
                orclCmd.Dispose();
                orclCon.Close();
            }
        }

        /// RemoveFile form db
        /// </summary>
        /// <param name="FileName">The FileName</param>
        /// <param name="ConnectionStr"> which needs to Connectionstring ,folder path </param>
        /// <returns>retrun Count</returns>
        public static int RemoveFileFromDB(string TableName, string ChunkTableName, string FileName, string ConnectionStr)
        {
            string sSql;
            bool isChunk = false;
            string uploadId = string.Empty;
            int ret;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            dictParams.Add("filename", FileName);
            sSql = string.Format("SELECT IS_CHUNK,UPLOAD_ID FROM " + TableName + " WHERE FILENAME ='{0}'", "~filename~");
            using (DbReader objRdr = DbFactory.GetDbReader(ConnectionStr, sSql))
            {
                while (objRdr.Read())
                {
                    isChunk = objRdr.GetBoolean("IS_CHUNK");
                    uploadId = objRdr.GetString("UPLOAD_ID");
                }
            }


            sSql = string.Format("DELETE FROM " + TableName + " WHERE FILENAME ={0}", "~filename~");
            ret = DbFactory.ExecuteNonQuery(ConnectionStr, sSql, dictParams);
            if (isChunk)
            {
                dictParams = new Dictionary<string, object>();
                dictParams.Add("UploadId", uploadId);
                sSql = string.Format("DELETE FROM " + ChunkTableName + " WHERE UPLOAD_ID ={0}", "~UploadId~");
                ret = DbFactory.ExecuteNonQuery(ConnectionStr, sSql, dictParams);
            }

            return ret;
        }

     
    }
}
