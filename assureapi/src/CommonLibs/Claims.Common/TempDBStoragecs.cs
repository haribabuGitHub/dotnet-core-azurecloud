using System;
using System.Collections.Generic;
using Claims.Db;
using Claims.Models;
using System.IO;
using System.Data.SqlClient;
using System.Data;
using Oracle.ManagedDataAccess.Types;
using Oracle.ManagedDataAccess.Client;
using System.Text.RegularExpressions;

namespace Claims.Common
{
    public class TempDBStoragecs : ITempFileInterface
    {

        public bool Remove(Dictionary<string, string> parms)
        {
            bool bSuccess = false;
            DbConnection objConn1 = null;
            string sTableName = "TEMP_DOCUMENT_STORAGE";
            try
            {
                parms.TryGetValue("sqlFilter", out string ssqlFilter);
                parms.TryGetValue("ConnString", out string sConnString);
                parms.TryGetValue("StorageType", out string sStorageType);
                if (!string.IsNullOrEmpty(sStorageType))
                {
                    sTableName = sStorageType.ToUpper() switch
                    {
                        "PERMANENT" => "PMT_DOCUMENT_STORAGE",
                        _ => "TEMP_DOCUMENT_STORAGE",
                    };
                }

                string sSQL1;
                if (ssqlFilter != string.Empty)
                    sSQL1 = string.Format("DELETE FROM {0} WHERE  {1}", sTableName, ssqlFilter);
                else
                    sSQL1 = string.Format("DELETE FROM {0}", sTableName);
                objConn1 = DbFactory.GetDbConnection(sConnString);
                objConn1.Open();
                objConn1.ExecuteNonQuery(sSQL1);
                bSuccess = true;

            }
            finally
            {
                if (objConn1 != null)
                {
                    objConn1.Close();
                    objConn1.Dispose();
                }
            }

            return bSuccess;
        }

        
        private void AddDocumentType(string sDocumentType, DbWriter objWriter)
        {
            if (!string.IsNullOrEmpty(sDocumentType) && sDocumentType != "None")
                objWriter.Fields.Add("DOCUMENT_TYPE", sDocumentType);
        }

        private void AddModuleName(string sModuleName, DbWriter objWriter)
        {
            if (Regex.IsMatch(sModuleName, @"^-?\d+$"))
            {
                objWriter.Fields.Add("MODULE_ID", sModuleName);
            }
            else
            {
                if (sModuleName != string.Empty)
                {
                    objWriter.Fields.Add("MODULE_NAME", sModuleName);
                }
            }
        }

        private string GetTableName(string sStorageType)
        {
            string sTableName = "TEMP_DOCUMENT_STORAGE";
            if (!string.IsNullOrEmpty(sStorageType))
            {
                sTableName = sStorageType.ToUpper() switch
                {
                    "PERMANENT" => "PMT_DOCUMENT_STORAGE",
                    _ => "TEMP_DOCUMENT_STORAGE",
                };
            }

            return sTableName;
        }
        public FileStorageOutPut Add(Dictionary<string, string> parms, byte[] file)
        {
            parms.TryGetValue("filename", out string sFileName);
            parms.TryGetValue("ConnString", out string sConnString);
            parms.TryGetValue("StorageType", out string sStorageType);
            string sTableName = GetTableName(sStorageType);
            parms.TryGetValue("ModuleName", out string sModuleName);
            parms.TryGetValue("DocumentType", out string sDocumentType);
            parms.TryGetValue("RelatedId", out string sRelatedId);
            DbWriter objWriter = DbFactory.GetDbWriter(sConnString);
            objWriter.Tables.Add(sTableName);
            objWriter.Fields.Add("FILENAME", sFileName);
            objWriter.Fields.Add("FILE_CONTENT", file);

            MemoryStream stream = new MemoryStream(file);
            AddDocumentType(sDocumentType, objWriter);
            if (!string.IsNullOrEmpty(sRelatedId) && sRelatedId != "0")
                objWriter.Fields.Add("RELATED_ID", Convert.ToInt32(sRelatedId));
            AddModuleName(sModuleName, objWriter);
            int iRowId;
            if (sModuleName != string.Empty)
            {
                int rowid = CheckDataExistance(sFileName, sModuleName, sConnString);
                if (rowid != 0)
                {
                    iRowId = rowid;
                    DBStorageforSQLWithMemStrm(iRowId, stream, sConnString, sTableName);
                }
                else
                {
                    if (DbFactory.GetDatabaseType(sConnString) == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, "SELECT SEQ_DOCUMENT_STORAGE_ROW_ID.NEXTVAL FROM DUAL"));
                        objWriter.Fields.Add("ROW_ID", iRowId);
                        objWriter.Execute();
                        DBStorageforOracleWithMemStrm(iRowId, stream, sConnString, sTableName);
                    }
                    else
                    {
                        objWriter.Fields.Add("ROW_ID", 0, System.Data.ParameterDirection.Output);
                        objWriter.JoinSQL = "SELECT @ROW_ID = SCOPE_IDENTITY();";
                        Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                        iRowId = Convert.ToInt32(retValues["ROW_ID"]);
                        DBStorageforSQLWithMemStrm(iRowId, stream, sConnString, sTableName);
                    }
                }
            }
            else
            {
                if (DbFactory.GetDatabaseType(sConnString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, "SELECT SEQ_DOCUMENT_STORAGE_ROW_ID.NEXTVAL FROM DUAL"));
                    objWriter.Fields.Add("ROW_ID", iRowId);
                    objWriter.Execute();
                    DBStorageforOracleWithMemStrm(iRowId, stream, sConnString, sTableName);
                }
                else
                {
                    objWriter.Fields.Add("ROW_ID", 0, System.Data.ParameterDirection.Output);
                    objWriter.JoinSQL = "SELECT @ROW_ID = SCOPE_IDENTITY();";
                    Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                    iRowId = Convert.ToInt32(retValues["ROW_ID"]);
                    DBStorageforSQLWithMemStrm(iRowId, stream, sConnString, sTableName);
                }
            }

            bool bSuccess = true;
            FileStorageOutPut objOutput = new FileStorageOutPut
            {
                RowId = iRowId,
                Success = bSuccess,
            };
            return objOutput;
        }

        public FileStorageOutPut Add(Dictionary<string, string> parms, FileStream file)
        {
            parms.TryGetValue("filename", out string sFileName);
            parms.TryGetValue("ConnString", out string sConnString);
            parms.TryGetValue("StorageType", out string sStorageType);
            string sTableName = this.GetTableName(sStorageType);
            parms.TryGetValue("ModuleName", out string sModuleName);
            parms.TryGetValue("DocumentType", out string sDocumentType);
            parms.TryGetValue("RelatedId", out string sRelatedId);
            DbWriter objWriter = DbFactory.GetDbWriter(sConnString);
            objWriter.Tables.Add(sTableName);
            objWriter.Fields.Add("FILENAME", sFileName);
            AddDocumentType(sDocumentType, objWriter);
            if (sRelatedId != string.Empty && sRelatedId != "0")
            {
                objWriter.Fields.Add("RELATED_ID", Convert.ToInt32(sRelatedId));
            }

            AddModuleName(sModuleName, objWriter);
            int iRowId;
            if (sModuleName != string.Empty)
            {
                int rowid = CheckDataExistance(sFileName, sModuleName, sConnString);
                if (rowid != 0)
                {
                    iRowId = rowid;
                    DBStorageforSQL(iRowId, file, sConnString, sTableName);
                }
                else
                {
                    if (DbFactory.GetDatabaseType(sConnString) == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, "SELECT SEQ_DOCUMENT_STORAGE_ROW_ID.NEXTVAL FROM DUAL"));
                        objWriter.Fields.Add("ROW_ID", iRowId);
                        objWriter.Execute();
                        DBStorageforOracle(iRowId, file, sConnString, sTableName);
                    }
                    else
                    {
                        objWriter.Fields.Add("ROW_ID", 0, System.Data.ParameterDirection.Output);
                        objWriter.JoinSQL = "SELECT @ROW_ID = SCOPE_IDENTITY();";
                        Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                        iRowId = Convert.ToInt32(retValues["ROW_ID"]);
                        DBStorageforSQL(iRowId, file, sConnString, sTableName);
                    }
                }
            }
            else
            {
                if (DbFactory.GetDatabaseType(sConnString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, "SELECT SEQ_DOCUMENT_STORAGE_ROW_ID.NEXTVAL FROM DUAL"));
                    objWriter.Fields.Add("ROW_ID", iRowId);
                    objWriter.Execute();
                    DBStorageforOracle(iRowId, file, sConnString, sTableName);
                }
                else
                {
                    objWriter.Fields.Add("ROW_ID", 0, System.Data.ParameterDirection.Output);
                    objWriter.JoinSQL = "SELECT @ROW_ID = SCOPE_IDENTITY();";
                    Dictionary<string, object> retValues = objWriter.Execute(DbWriter.ExecuteMode.OutParam);
                    iRowId = Convert.ToInt32(retValues["ROW_ID"]);
                    DBStorageforSQL(iRowId, file, sConnString, sTableName);
                }
            }

            bool bSuccess = true;
            FileStorageOutPut objOutput = new FileStorageOutPut
            {
                RowId = iRowId,
                Success = bSuccess,
            };
            return objOutput;
        }
        
        public int CheckDataExistance(string filename, string moduleid, string constr)
        {
            int result = 0;
            int records = Convert.ToInt32(DbFactory.ExecuteScalar(constr, "SELECT ROW_ID FROM FILE_TYPE,PMT_DOCUMENT_STORAGE WHERE FILE_TYPE.FILETYPE_ID=PMT_DOCUMENT_STORAGE.MODULE_ID AND PMT_DOCUMENT_STORAGE.FILENAME = '" + filename + "' AND PMT_DOCUMENT_STORAGE.MODULE_ID = " + moduleid + ""));
            if (records > 0)
            {
                result = records;
            }
            return result;
        }
        public void DBStorageforSQL(int iRowId, FileStream fs, string sConnenctionString, string sTableName)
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
                br = new System.IO.BinaryReader(fs);
                Offset = 0;               
                Buffer = br.ReadBytes(BUFFER_LENGTH);
                sNewConnString = sConnenctionString[(sConnenctionString.IndexOf(';') + 1)..];
                
                sqlCon = new SqlConnection(sNewConnString);
                sqlCmd = new SqlCommand("SET NOCOUNT ON;UPDATE " + sTableName + " SET FILE_CONTENT = 0x0 WHERE ROW_ID =" + iRowId, sqlCon)
                {
                    CommandTimeout = 6000,
                };
                sqlCon.Open();
                sqlCmd.ExecuteNonQuery();
                cmdUploadBinary = new SqlCommand
                {
                    Connection = sqlCon,
                    CommandTimeout = 6000,
                    CommandText = "UPDATE " + sTableName + " SET FILE_CONTENT.write(@Bytes,@Offset," + Buffer.Length + ") WHERE ROW_ID =" + iRowId
                };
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
                fs.Close();
            }
        }
       
        private static string RemoveNameValuePair(string sSource, string sItemName)
        {
            string[] sPairs = sSource.Split(';');
            for (int i = 0; i < sPairs.Length; i++)
            {
                string[] sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().Equals(sItemName, StringComparison.OrdinalIgnoreCase))
                    return String.Join(";", sPairs, 0, i) + String.Join(";", sPairs, i + 1, ((sPairs.Length - i) - 1));
            }
            return sSource;
        }
        public string TranslateConnectionStringToNative(string sConnectionString)
        {
            string strParsedConnectionString = RemoveNameValuePair(sConnectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";

            string strProviderConnectionString = Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase);
            return strProviderConnectionString;

        }
        public void DBStorageforOracle(int iRowId, FileStream fs, string sConnectionString, string sTableName)
        {
            
            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            int offset = 0;
            byte[] b_Buffer = null;
            int BUFFER_LENGTH = 32768;
            BinaryReader b_Reader = null;
            try
            {
                b_Reader = new System.IO.BinaryReader(fs);                
                orclCon = new OracleConnection(TranslateConnectionStringToNative(sConnectionString));
                
                using (orclCon)
                {
                    orclCon.Open();
                    OracleTransaction orclTrans = orclCon.BeginTransaction();

                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;

                    string strSQL = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";

                    OracleParameter parmData = new OracleParameter
                    {
                        Direction = ParameterDirection.Output,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = "TempBLOB",
                    };
                    orclCmd.Parameters.Add(parmData);
                    orclCmd.CommandText = strSQL;
                    orclCmd.ExecuteNonQuery();

                    OracleBlob myLob = (OracleBlob)orclCmd.Parameters[0].Value;

                    if (b_Buffer is object)
                    {
                        while (b_Buffer.Length > 0)
                        {
                            myLob.Write(b_Buffer, offset, b_Buffer.Length);
                            b_Buffer = b_Reader.ReadBytes(BUFFER_LENGTH);
                        }

                        myLob.Write(b_Buffer, offset, b_Buffer.Length);
                    }
                    
                    if (sTableName == "PMT_DOCUMENT_STORAGE")
                    {
                        strSQL = "UPDATE PMT_DOCUMENT_STORAGE SET FILE_CONTENT=:TEXT_Lob WHERE ROW_ID=" + iRowId;
                    }
                    else
                    {
                        strSQL = "UPDATE TEMP_DOCUMENT_STORAGE SET FILE_CONTENT=:TEXT_Lob WHERE ROW_ID=" + iRowId;
                    }

                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    parmData = new OracleParameter
                    {
                        Direction = ParameterDirection.Input,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = "TEXT_Lob",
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
                orclCmd.Dispose();
                orclCon.Close();
                b_Reader.Close();
                fs.Close();
            }
        }

        public byte[] Get(Dictionary<string, string> parms)
        {
            byte[] file = null;
            parms.TryGetValue("ConnString", out string sConnString);
            string sSql = RetrieveFiles(parms);
            using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSql))
            {
                if (objRdr.Read())
                {
                    file = objRdr.GetAllBytes("FILE_CONTENT");
                }
            }

            return file;
        }

        /// <summary>
        /// Retrieve multiple files matching the Criteria
        /// </summary>
        /// <param name="parms">Parameter storing ConnectionString, StorageType, FileName and Filtercriteria</param>
        /// <returns>List of StreamedUploadDocumentType containing filePath, FileContents, FileName, ModuleName, DocumentType and RelatedId</returns>
        public List<StreamedUploadDocumentType> GetMultiple(Dictionary<string, string> parms)
        {
            parms.TryGetValue("ConnString", out string sConnString);
            string sSql = RetrieveFiles(parms);
            List<StreamedUploadDocumentType> fileDetails = new List<StreamedUploadDocumentType>();
            using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSql))
            {
                while (objRdr.Read())
                {
                    StreamedUploadDocumentType objImport = new StreamedUploadDocumentType
                    {
                        FileName = objRdr["FILENAME"].ToString(),
                        ModuleName = objRdr["MODULE_NAME"].ToString(),
                        DocumentType = objRdr["DOCUMENT_TYPE"].ToString(),
                        FileContents = objRdr.GetAllBytes("FILE_CONTENT")
                    };
                    fileDetails.Add(objImport);
                }
            }

            return fileDetails;
        }

        /// <summary>
        /// Creates the Query based on parameters provided
        /// </summary>
        /// <param name="parms">Parms which need to be passed based on which the Files will be retrieved.</param>
        /// <returns>Query that needs to be executed to fetch the files from DB</returns>
        private string RetrieveFiles(Dictionary<string, string> parms)
        {
            parms.TryGetValue("sqlFilter", out string ssqlFilter);
            parms.TryGetValue("StorageType", out string sStorageType);
            string sSQL;
            if (sStorageType == "Permanent")
            {
                sSQL = "SELECT FILENAME, FILE_CONTENT FROM PMT_DOCUMENT_STORAGE WHERE " + ssqlFilter;
            }
            else
            {
                sSQL = "SELECT FILE_CONTENT FROM TEMP_DOCUMENT_STORAGE WHERE " + ssqlFilter;
            }

            return sSQL;
        }
        
        public void DBStorageforOracleWithMemStrm(int iRowId, MemoryStream ms, string sConnectionString, string sTableName)
        {

            OracleConnection orclCon = null;
            OracleCommand orclCmd = null;
            int offset = 0;
            int BUFFER_LENGTH = 32768; 
            BinaryReader b_Reader = null;
            try
            {
                b_Reader = new System.IO.BinaryReader(ms);                
                orclCon = new OracleConnection(TranslateConnectionStringToNative(sConnectionString));
                
                using (orclCon)
                {
                    orclCon.Open();
                    OracleTransaction orclTrans = orclCon.BeginTransaction();
                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    string strSQL = "DECLARE xx BLOB; BEGIN DBMS_LOB.CREATETEMPORARY(xx, false, 0); :TempBLOB := xx; END;";
                    OracleParameter parmData = new OracleParameter
                    {
                        Direction = ParameterDirection.Output,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = "TempBLOB",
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

                    if (sTableName == "PMT_DOCUMENT_STORAGE")
                    {
                        strSQL = "UPDATE PMT_DOCUMENT_STORAGE SET FILE_CONTENT=:TEXT_Lob WHERE ROW_ID=" + iRowId;
                    }
                    else
                    {
                        strSQL = "UPDATE TEMP_DOCUMENT_STORAGE SET FILE_CONTENT=:TEXT_Lob WHERE ROW_ID=" + iRowId;
                    }

                    orclCmd = orclCon.CreateCommand();
                    orclCmd.Transaction = orclTrans;
                    parmData = new OracleParameter
                    {
                        Direction = ParameterDirection.Input,
                        OracleDbType = OracleDbType.Blob,
                        ParameterName = "TEXT_Lob",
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

                orclCmd.Dispose();
                orclCon.Close();
                b_Reader.Close();
                ms.Close();
            }
        }
        public void DBStorageforSQLWithMemStrm(int iRowId, MemoryStream ms, string sConnenctionString, string sTableName)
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
                br = new System.IO.BinaryReader(ms);
                Offset = 0;

                Buffer = br.ReadBytes(BUFFER_LENGTH);


                sNewConnString = sConnenctionString[(sConnenctionString.IndexOf(';') + 1)..];               
                sqlCon = new SqlConnection(sNewConnString);
                sqlCmd = new SqlCommand("SET NOCOUNT ON;UPDATE " + sTableName + " SET FILE_CONTENT = 0x0 WHERE ROW_ID =" + iRowId, sqlCon)
                {
                    CommandTimeout = 6000
                };
                sqlCon.Open();
                sqlCmd.ExecuteNonQuery();
                cmdUploadBinary = new SqlCommand
                {
                    Connection = sqlCon,
                    CommandTimeout = 6000,
                    CommandText = "UPDATE " + sTableName + " SET FILE_CONTENT.write(@Bytes,@Offset," + Buffer.Length + ") WHERE ROW_ID =" + iRowId
                };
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
                ms.Close();

            }
        }
    }
}
