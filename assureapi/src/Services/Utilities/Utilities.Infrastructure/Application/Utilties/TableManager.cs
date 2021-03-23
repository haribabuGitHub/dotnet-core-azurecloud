namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using System.Xml.Xsl;
    using Claims.Cache;
    using Claims.Common;
    using Conversion = Claims.Common.Conversion;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Utilities = Claims.Common.Utilities;
    using RMConfigurator = Claims.Common.RMConfigurator;

    /// <summary>
    ///Purpose :   This is the main class that implements the functionality
    ///				of Admin Tracking, Supplemental and Jurisdictional Tables. Returns XML string for each 
    ///				of the public method called.
    /// </summary>
    public class TableManager
    {
        /// <summary>
        /// Private connection string variable
        /// </summary>
        string m_sConnStr = "";
        string m_sUserName = "";
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        
        /// <summary>
        /// Default Connection String
        /// </summary>
        /// <param name="p_sConnStr">Connect</param>
        public TableManager(string p_sConnStr, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnStr = p_sConnStr;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        public TableManager(string p_sConnStr, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnStr = p_sConnStr;
            m_sUserName = p_sUserName;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

       
        /// <summary>
        /// Overloaded function CreateTable
        /// </summary>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="p_sUserTableName">User Table Name</param>
        /// <param name="p_sTableType">Table Type. Admin Tracking=8, supplemental= 6, jurisdictional=9</param>
        //public void CreateTable(string p_sSysTableName, string p_sUserTableName, string p_sTableType)
        public void CreateTable(string p_sSysTableName, string p_sUserTableName, string p_sTableType, bool p_bAllowSoftDelete = false)
        
        {
            if (p_sSysTableName.Length > 12)
                p_sSysTableName = p_sSysTableName.Substring(0, 12).ToUpper().Trim();
            else
                p_sSysTableName = p_sSysTableName.Substring(0, p_sSysTableName.Length).ToUpper().Trim();
            CreateTable(p_sSysTableName, p_sUserTableName, p_sTableType, p_sSysTableName + "_ID", 7, 0, p_bAllowSoftDelete);
        }

      
        /// <summary>
        /// Function taken from Utilities bAddTable
        /// Creates table in the Database
        /// </summary>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="p_sUserTableName">User Table Name</param>
        /// <param name="p_sTableType">Table Type. Admin Tracking=8, supplemental= 6, jurisdictional=9</param>
        /// <param name="p_sFieldName">Field Name</param>
        /// <param name="p_iFieldType">Field Type</param>
        /// <param name="p_iFieldSize">Field Size</param>
             public void CreateTable(string p_sSysTableName, string p_sUserTableName, string p_sTableType,
            string p_sFieldName, int p_iFieldType, int p_iFieldSize, bool p_sAllowSoftDelete = false)
        {
            
            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            
            
            string sSQL = "";
            int iTableId = 0;
            int iFieldId = 0;
            int iTableCount = 0; 
            DbCommand objCmd = null;
            LocalCache objCache = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            try
            {
                if (p_sUserTableName.Trim() == "" || p_sSysTableName.Trim() == "")
                    throw new RMAppException(Globalization.GetString("TableManager.CreateTable.InvalidInput", m_iClientId));

                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();
                objCmd = objCon.CreateCommand();

                strSQL.Append(string.Format("SELECT COUNT(TABLE_ID) FROM GLOSSARY_TEXT WHERE TABLE_NAME = {0}", "~TABLE_NAME~"));
                dictParams.Add("TABLE_NAME", p_sUserTableName);

                objCmd.CommandText = strSQL.ToString();
                iTableCount = Conversion.ConvertStrToInteger((DbFactory.ExecuteScalar(m_sConnStr, strSQL.ToString(), dictParams)).ToString());
               
                if (iTableCount > 0)
                {
                    throw new RMAppException(Globalization.GetString("ADMForms.CreateTable.DataErr", m_iClientId));
                }
                else
                {
                    //Make the create table query
                    switch (objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            
                            if (p_sAllowSoftDelete)
                            {
                                sSQL = "CREATE TABLE " + p_sSysTableName + " (" +
                                p_sFieldName + " " + TypeMap(objCon, p_iFieldType, p_iFieldSize) +
                                ", DELETED_FLAG " + TypeMap(objCon, p_iFieldType, p_iFieldSize) +
                                ")";
                            }
                            else
                            {
                                sSQL = "CREATE TABLE " + p_sSysTableName + " (" +
                                p_sFieldName + " " + TypeMap(objCon, p_iFieldType, p_iFieldSize) + ")";
                            }      
                               
                                 
                                break;
                        
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                        case eDatabaseType.DBMS_IS_ORACLE:
                        case eDatabaseType.DBMS_IS_DB2:
                        
                                if (p_sAllowSoftDelete)
                                {
                                    sSQL = "CREATE TABLE " + p_sSysTableName + " (" +
                                    p_sFieldName + " " + TypeMap(objCon, p_iFieldType, p_iFieldSize) +
                                    " NOT NULL, DELETED_FLAG " + TypeMap(objCon, p_iFieldType, p_iFieldSize) +")";
                                }
                                else
                                {
                                    sSQL = "CREATE TABLE " + p_sSysTableName + " (" +
                                    p_sFieldName + " " + TypeMap(objCon, p_iFieldType, p_iFieldSize) +
                                    " NOT NULL)";
                                }
                                
                                break;
                    }


                    
                    objTrans = objCon.BeginTransaction();
                    objCmd.Transaction = objTrans;
                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();

                    CreatePrimaryKey(objCmd, p_sSysTableName, p_sFieldName);
                    objCache = new LocalCache(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                    iTableId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "GLOSSARY", m_iClientId);
                    DbWriter writer = DbFactory.GetDbWriter(objCon);
                    writer.Tables.Add("GLOSSARY");
                    writer.Fields.Add("TABLE_ID", iTableId);
                    writer.Fields.Add("SYSTEM_TABLE_NAME",p_sSysTableName);
                    writer.Fields.Add("GLOSSARY_TYPE_CODE", objCache.GetCodeId(p_sTableType, "GLOSSARY_TYPES"));
                    writer.Fields.Add("ATTACHMENTS_FLAG", 0);
                    writer.Fields.Add("RELATED_TABLE_ID", 0);
                    writer.Fields.Add("REQD_REL_TABL_FLAG", 0);
                    writer.Fields.Add("DTTM_LAST_UPDATE",  Conversion.ToDbDateTime(DateTime.Now).ToString());
                    writer.Fields.Add("DELETED_FLAG", 0);
                    writer.Execute(objTrans);
                    writer.Reset(true);
                    writer.Tables.Add("GLOSSARY_TEXT");
                    writer.Fields.Add("TABLE_ID", iTableId);
                    writer.Fields.Add("TABLE_NAME", p_sUserTableName.Trim());
                    writer.Fields.Add("LANGUAGE_CODE", 1033);
                    writer.Fields.Add("ADDED_BY_USER", m_sUserName);
                    writer.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDateTime(DateTime.Now));
                    writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
                    writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                    writer.Execute(objTrans);
                    writer.Reset(true);
                    iFieldId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "SUPP_DICTIONARY", m_iClientId);
                    writer.Tables.Add("SUPP_DICTIONARY");
                    writer.Fields.Add("FIELD_ID", iFieldId);
                    writer.Fields.Add("SUPP_TABLE_NAME", p_sSysTableName );
                    writer.Fields.Add("SYS_FIELD_NAME", p_sFieldName );
                    writer.Fields.Add("DELETE_FLAG", 0);
                    writer.Fields.Add("FIELD_SIZE", 0);
                    writer.Fields.Add("REQUIRED_FLAG", 0);
                    writer.Fields.Add("FAS_REPORTABLE", 0);
                    writer.Fields.Add("LOOKUP_FLAG", 0);
                    writer.Fields.Add("IS_PATTERNED", 0);
                    writer.Fields.Add("CODE_FILE_ID", 0);
                    writer.Fields.Add("GRP_ASSOC_FLAG", 0);
                    writer.Fields.Add("NETVISIBLE_FLAG", 0);
                    writer.Fields.Add("FIELD_TYPE", 7);
                    writer.Fields.Add("UPDATED_BY_USER", m_sUserName );
                    writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                    writer.Execute(objTrans);
                    writer.Reset(true);

                    if (p_sAllowSoftDelete)
                    {
                        iFieldId = Claims.Common.Utilities.GetNextUID(m_sConnStr, "SUPP_DICTIONARY", m_iClientId);

                        writer.Tables.Add("SUPP_DICTIONARY");

                        writer.Fields.Add("FIELD_ID", iFieldId);
                        writer.Fields.Add("SUPP_TABLE_NAME", p_sSysTableName);
                        writer.Fields.Add("SYS_FIELD_NAME", "DELETED_FLAG");
                        writer.Fields.Add("DELETE_FLAG", 0);
                        writer.Fields.Add("FIELD_SIZE", 0);
                        writer.Fields.Add("REQUIRED_FLAG", 0);
                        writer.Fields.Add("FAS_REPORTABLE", 0);
                        writer.Fields.Add("LOOKUP_FLAG", 0);
                        writer.Fields.Add("IS_PATTERNED", 0);
                        writer.Fields.Add("CODE_FILE_ID", 0);
                        writer.Fields.Add("GRP_ASSOC_FLAG", 0);
                        writer.Fields.Add("NETVISIBLE_FLAG", 0);
                        writer.Fields.Add("FIELD_TYPE", 7);
                        writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
                        writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));

                        writer.Execute(objTrans);
                        writer.Reset(true);
                    }
                    
                    objCmd.Transaction.Commit();
                }
            }
            catch (RMAppException p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw new RMAppException(Globalization.GetString("ADMForms.CreateTable.DataErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCmd = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                if (objTrans != null)
                {
                    objTrans.Dispose();
                }
            }
        }


        /// <summary>
        /// Creates Index on Primary Key
        /// </summary>
        /// <param name="p_objCmd">DB Command</param>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="p_sKeyField">Key Field</param>
        private void CreatePrimaryKey(DbCommand p_objCmd, string p_sSysTableName, string p_sKeyField)
        {
            string sKeyName = "";
            string sSql = "";
            int iLen = 0;
            try
            {
                iLen = p_sSysTableName.Trim().Length;
                if (iLen > 16)
                    iLen = 16;

                sKeyName = p_sSysTableName.ToUpper().Trim().Substring(0, iLen) + "_PK";
                sSql = "CREATE UNIQUE INDEX " + sKeyName + " ON " + p_sSysTableName.ToUpper().Trim() +
                    " (" + p_sKeyField.ToUpper().Trim() + ")";
                if (p_objCmd.Connection.DatabaseType == eDatabaseType.DBMS_IS_ACCESS)
                    sSql = sSql + " WITH PRIMARY";

                p_objCmd.CommandText = sSql;
                p_objCmd.ExecuteNonQuery();
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableManager.CreatePrimaryKey.DataErr", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Translates RM supplemental type to DB type string
        /// </summary>
        /// <param name="p_objCon">Connection Object</param>
        /// <param name="p_iSuppFieldType">Field Type</param>
        /// <param name="p_iSize">Field Size</param>
        /// <returns>Concatenated String</returns>
        internal static string TypeMap(DbConnection p_objCon, int p_iSuppFieldType, int p_iSize)
        {
            string sType = "";
            switch (p_iSuppFieldType)
            {
               
                case 0:
                case 3:
                case 4:
                case 10:
                case 12:
                case 13:
                case 38:
                case 39:
                
                case 18:
                case 19:
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "TEXT";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "VARCHAR";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sType = "VARCHAR2";
                            break;
                    }
                   
                    sType = sType + "(" + p_iSize.ToString() + ")";
                    break;
              
                case 1:
                case 2:
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "DOUBLE";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "FLOAT";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sType = "NUMBER";
                            break;
                    }
                    break;
                
                case 6:
                case 7:
                case 8:
                case 9:
                case 14:
                case 15:
                case 16:
                    
                case 41:
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "LONG";
                            break;
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                            sType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sType = "NUMBER(10,0)";
                            break;
                    }
                    break;
                    
                case 22:
                case 31: 
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "LONG";
                            break;
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                            sType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sType = "NUMBER(10,0)";
                            break;
                    }
                    break;
                
                case 5:
                case 25:
                case 11:
                case 40:
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "MEMO";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                            sType = "TEXT";
                            break;
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "CLOB(10M)";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                          
                            sType = "CLOB";
                            break;
                    }
                    break;
                case 23:
                case 35:
                case 36:
                    switch (p_objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_ACCESS:
                            sType = "TEXT";
                            break;
                        case eDatabaseType.DBMS_IS_INFORMIX:
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                        case eDatabaseType.DBMS_IS_SYBASE:
                        case eDatabaseType.DBMS_IS_DB2:
                            sType = "VARCHAR(MAX)";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sType = "CLOB";
                            break;
                    }
                    break;
            }
            return sType;
        }

        /// <summary>
        /// Delete the table
        /// </summary>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="p_sUserTableName">User Table Name</param>
        public void DeleteTable(string p_sSysTableName, string p_sUserTableName)
        {
            
            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            

            string sSQL = "";
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            DbReader objRdr = null;
            string sTableId = "";
           string sSecConnString = string.Empty;
                     
            try
            {            
                sSecConnString = connectionStrings.RMXSecurity; 
                if (p_sSysTableName.Trim() == "" || p_sUserTableName.Trim() == "")
                    throw new RMAppException(Globalization.GetString("TableManager.DeleteTable.InvalidInput", m_iClientId));

                p_sSysTableName = p_sSysTableName.ToUpper().Trim();

                strSQL.Append(string.Format("SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = {0}", "~SYSTEM_TABLE_NAME~"));
                dictParams.Add("SYSTEM_TABLE_NAME", p_sSysTableName);

                objRdr = DbFactory.ExecuteReader(m_sConnStr, strSQL.ToString(), dictParams);

                
                while (objRdr.Read())
                {
                    sTableId = objRdr.GetInt32(0).ToString();
                }
                objRdr.Dispose();
                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();

                objCmd = objCon.CreateCommand();
                objTrans = objCon.BeginTransaction();
                objCmd.Transaction = objTrans;

               
                strSQL = new StringBuilder();
                strSQL.Append(string.Format("DELETE FROM GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME = {0}", "~SYSTEM_TABLE_NAME~"));
                dictParams.Clear();
                dictParams.Add("SYSTEM_TABLE_NAME", p_sSysTableName);
                objCmd.CommandText = strSQL.ToString();

                DbFactory.ExecuteNonQuery(objCmd, dictParams); 
                objCmd.Parameters.Clear();

                strSQL = new StringBuilder();
                strSQL.Append(string.Format("DELETE FROM GLOSSARY_TEXT WHERE GLOSSARY_TEXT.TABLE_ID = {0}", "~TABLE_ID~"));
                dictParams.Clear();
                dictParams.Add("TABLE_ID", sTableId);
                objCmd.CommandText = strSQL.ToString(); 

                    DbFactory.ExecuteNonQuery(objCmd, dictParams); objCmd.Parameters.Clear();


                strSQL = new StringBuilder();
                strSQL.Append(string.Format("UPDATE GLOSSARY SET DTTM_LAST_UPDATE =  {0}", "~DTTM_LAST_UPDATE~"));
                strSQL.Append(" WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'");
                dictParams.Clear();
                dictParams.Add("DTTM_LAST_UPDATE", Conversion.ToDbDateTime(DateTime.Now));

                objCmd.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(objCmd, dictParams); 
                objCmd.Parameters.Clear();

                strSQL = new StringBuilder();
                strSQL.Append(string.Format("DELETE FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = {0}", "~SUPP_TABLE_NAME~"));
                dictParams.Clear();
                dictParams.Add("SUPP_TABLE_NAME", p_sSysTableName);

                objCmd.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(objCmd, dictParams); 
                objCmd.Parameters.Clear();

                
                sSQL = "DROP TABLE " + p_sSysTableName;
                objCmd.CommandText = sSQL;
                objCmd.ExecuteNonQuery();

                objCmd.Transaction.Commit();
                object objExecuteQuery = null;
                strSQL = new StringBuilder();
                strSQL.Append(string.Format("SELECT FUNC_ID FROM FUNCTION_LIST WHERE FUNCTION_NAME= {0}", "~FUNCTION_NAME~"));
                dictParams.Clear();
                dictParams.Add("FUNCTION_NAME", p_sUserTableName);
                objExecuteQuery = DbFactory.ExecuteScalar(sSecConnString,strSQL.ToString(), dictParams);

                strSQL = new StringBuilder();
                strSQL.Append(string.Format("DELETE FROM FUNCTION_LIST WHERE FUNC_ID ={0}", "~FUNC_ID~"));
                dictParams.Clear();
                dictParams.Add("FUNC_ID", Conversion.ConvertObjToStr(objExecuteQuery));
                objCmd.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(sSecConnString,strSQL.ToString(), dictParams);

                strSQL = new StringBuilder();
                strSQL.Append(string.Format("DELETE FROM GROUP_PERMISSIONS WHERE FUNC_ID ={0}", "~FUNC_ID~"));
                dictParams.Clear();
                dictParams.Add("FUNC_ID", Conversion.ConvertObjToStr(objExecuteQuery));
                objCmd.CommandText = strSQL.ToString();
                DbFactory.ExecuteNonQuery(m_sConnStr, strSQL.ToString(), dictParams);
            }
            catch (DataModelException p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw p_objEx;
            }
            catch (RMAppException p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableManager.DeleteTable.DataErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCmd = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }

                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                if (objTrans != null)
                {
                    objTrans.Dispose();
                }
            }
        }
    }


    /// <summary>
    ///Purpose :   Field List
    /// </summary>
    public class FieldList : UtilitiesUIListBase
    {
        /// <summary>
        /// Private database field mapping string array
        /// </summary>
        private string[,] arrFields = {
			{"RowId","FIELD_ID"},
			{"SeqNo","SEQ_NUM"},
			{"SysFieldName","SYS_FIELD_NAME"},
			{"UserPrompt","USER_PROMPT"},                                        
			{"FieldType","FIELD_TYPE"},
			{"Size","FIELD_SIZE"},
			{"Required","REQUIRED_FLAG"},
            {"FASReportable","FAS_REPORTABLE"},
			{"LookUp","LOOKUP_FLAG"},
			{"Delete","DELETE_FLAG"},
			{"IsPattern","IS_PATTERNED"},
			{"Pattern","PATTERN"},
			{"CodeFileId","CODE_FILE_ID"},
			{"GrpAssoFlag","GRP_ASSOC_FLAG"},
			{"AssoField","ASSOC_FIELD"},      
            {"AdminTrackTableName","ADMIN_TRACK_TABLE_NAME"},
            {"AdminTrackDisplayFld","ADMIN_TRACK_DISPLAY_FLD"},
            {"chkBoxSearchable","IS_SEARCHABLE"}
									  };

        private string m_sUserName = "";   
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Default Constructor with Connection String
        /// </summary>
        /// <param name="p_sConnString">Input Connection String parameter</param>
        public FieldList(string p_sConnString, int p_iClientId, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, oUserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            this.Initialize();
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public FieldList(string p_sConnString, string p_sUserName, int p_iClientId, UserLogin oUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId,  oUserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_sUserName = p_sUserName;
            this.Initialize();
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "SUPP_DICTIONARY";
            base.KeyField = "FIELD_ID";
            base.RadioName = "FieldList";
            base.WhereClause = " FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 ";
            base.OrderByClause = " SEQ_NUM, FIELD_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            XmlNodeList objNodLst = null;
            string sSysTableName = "";
            string sTableType = "";
            string sAssocs = "";
            string sGAField = "";
            string sSQL = "";
            string sTmp = "";
            int iSeq = 0;
            int iCodeId = 0;
            LocalCache objCache = null;
            DbReader objRdr = null;
            try
            {
                XMLDoc = p_objXmlDocument;
                objNode = p_objXmlDocument.SelectSingleNode("//TableType");
                if (objNode != null)
                    sTableType = objNode.InnerText;
                objNode = p_objXmlDocument.SelectSingleNode("//SysTableName");
                if (objNode != null)
                    sSysTableName = objNode.InnerText;
                base.WhereClause = base.WhereClause + string.Format(" AND SUPP_TABLE_NAME = {0}","~sSysTableName~");
                base.dictParams.Add("sSysTableName", sSysTableName);
                base.Get();
                base.dictParams.Clear();
                objNodLst = p_objXmlDocument.SelectNodes("//listrow//DisplaySeq");

                foreach (XmlNode objNod in objNodLst)
                {
                    iSeq++;
                    objNod.InnerText = iSeq.ToString();
                }

                objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                objNodLst = p_objXmlDocument.SelectNodes("//listrow//FieldType");
                foreach (XmlNode objNod in objNodLst)
                {
                    ((XmlElement)objNod).SetAttribute("value", objNod.InnerText);
                    if (objNod.InnerText == "6" || objNod.InnerText == "8")
                        objNod.InnerText = TypeToName(objNod.InnerText) + " =>> (" + objCache.GetTableName(Conversion.ConvertStrToInteger(objNod.NextSibling.InnerText)) + ")";
                    else
                        objNod.InnerText = TypeToName(objNod.InnerText);
                }

                objNodLst = p_objXmlDocument.SelectNodes("//listrow//Size");
                foreach (XmlNode objNod in objNodLst)
                {
                    if (((XmlElement)objNod.PreviousSibling.PreviousSibling).GetAttribute("value") != "0")
                        objNod.InnerText = "N/A";
                }

                if (sTableType == "6" || sTableType == "9")
                {
                    objNodLst = p_objXmlDocument.SelectNodes("//listrow//GrpAssoFlag");
                    foreach (XmlNode objNod in objNodLst)
                    {
                        if (objNod.InnerText == "-1")
                        {
                            sAssocs = "";
                            sGAField = objNod.NextSibling.InnerText;
                            sSQL = "SELECT * FROM SUPP_ASSOC WHERE FIELD_ID = " + objNod.ParentNode.SelectSingleNode("RowId").InnerText;
                            objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                            while (objRdr.Read())
                            {
                                iCodeId = objRdr.GetInt32("ASSOC_CODE_ID");
                                if (sTableType == "9")
                                    sTmp = objCache.GetStateCode(iCodeId);
                                else
                                {
                                    string sFirst = "";
                                    string sLast = "";
                                    int iEid, iState, iStateId, iStateRowId;
                                    iEid = sGAField.Length > 4 ? 4 : sGAField.Length;
                                    iState = sGAField.Length > 6 ? 6 : sGAField.Length;
                                    iStateId = sGAField.Length > 8 ? 8 : sGAField.Length;
                                    iStateRowId = sGAField.Length > 12 ? 12 : sGAField.Length;
                                    if (sGAField.IndexOf("_EID") != -1)
                                    {
                                        objCache.GetEntityInfo(iCodeId, ref sFirst, ref sLast);
                                        sTmp = sLast + " " + sFirst;
                                    }
                                    else if ((sGAField.Substring(sGAField.Length - iState, iState) == "_STATE") ||
                                        (sGAField.Substring(sGAField.Length - iStateId, iStateId) == "STATE_ID") ||
                                        (sGAField.Substring(sGAField.Length - iStateRowId, iStateRowId) == "STATE_ROW_ID"))
                                    {
                                        sTmp = UTILITY.GetState(iCodeId.ToString(), ConnectString, m_iClientId, configKeys, connectionStrings);
                                    }
                                    else
                                    {
                                        if (sSysTableName == "ENTITY_SUPP")
                                        {
                                            if (sGAField.Contains("ENTITY.ENTITY_TABLE_ID"))
                                            {
                                                objCache.GetCodeInfoForEntity(iCodeId, ref sFirst, ref sLast);
                                            }
                                            else
                                            {
                                                objCache.GetCodeInfo(iCodeId, ref sFirst, ref sLast);
                                            }
                                        }
                                        else if (string.Compare(sSysTableName, "PI_SUPP", true) == 0)
                                        {
                                            if (sGAField.Contains("ENTITY.ENTITY_TABLE_ID"))
                                            {
                                                objCache.GetCodeInfoForEntity(iCodeId, ref sFirst, ref sLast);
                                            }
                                            else
                                            {
                                                objCache.GetCodeInfo(iCodeId, ref sFirst, ref sLast);
                                            }
                                        }
                                        else
                                        {
                                            objCache.GetCodeInfo(iCodeId, ref sFirst, ref sLast);
                                        } 
                                        sTmp = sFirst + " " + sLast;
                                    }
                                }
                                if (sAssocs == "")
                                    sAssocs = sTmp;
                                else
                                {
                                    if (sTableType == "6")
                                        sAssocs = sAssocs + "," + sTmp;
                                    else
                                        sAssocs = sAssocs + "-" + sTmp;
                                }
                            }
                            objRdr.Close();
                            if (sTableType == "6")
                                sAssocs = sGAField + "=" + sAssocs;
                            objNod.NextSibling.NextSibling.InnerText = sAssocs;
                        }
                    }
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FieldList.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                objNodLst = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
            }
        }

        public XmlDocument SwapField(XmlDocument p_objXmlDoc)
        {
            XmlNode objNode = null;
            int iFieldId1 = 0;
            int iSeqNo1 = 0;
            int iFieldId2 = 0;
            int iSeqNo2 = 0;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            try
            {
                objCon = DbFactory.GetDbConnection(ConnectString);
                objCon.Open();
                objCmd = objCon.CreateCommand();
                objTrans = objCon.BeginTransaction();
                objCmd.Transaction = objTrans;

                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Field1']");
                if (objNode != null)
                {
                    iFieldId1 = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='SeqNo1']");
                if (objNode != null)
                {
                    iSeqNo1 = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Field2']");
                if (objNode != null)
                {
                    iFieldId2 = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='SeqNo2']");
                if (objNode != null)
                {
                    iSeqNo2 = Conversion.ConvertStrToInteger(objNode.InnerText);
                }
                
                objCmd.CommandText = "UPDATE SUPP_DICTIONARY SET SEQ_NUM = " + iSeqNo2 +
                    ", UPDATED_BY_USER = '" + m_sUserName +
                    "', DTTM_RCD_LAST_UPD = " + Conversion.ToDbDateTime(DateTime.Now) +
                    " WHERE FIELD_ID = " + iFieldId1;
                objCmd.ExecuteNonQuery();
                
                objCmd.CommandText = "UPDATE SUPP_DICTIONARY SET SEQ_NUM = " + iSeqNo1 +
                    ", UPDATED_BY_USER = '" + m_sUserName +
                    "', DTTM_RCD_LAST_UPD = " + Conversion.ToDbDateTime(DateTime.Now) +
                    " WHERE FIELD_ID = " + iFieldId2;
                objCmd.ExecuteNonQuery();

                objCmd.Transaction.Commit();
                
                //Claims.DataModel.SupplementalObject.ClearTableDefinitionCache(); // ----- To Do .Net Core implementation
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw new RMAppException(Globalization.GetString("FieldList.SwapField.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                if (objTrans != null)
                {
                    objTrans.Dispose();
                }
                if (objCon != null)
                {
                    objCon.Dispose();
                }
            }
        }

        internal static string TypeToName(string p_sType)
        {
            switch (p_sType)
            {
                case "0":
                    return "String";
                case "1":
                    return "Number";
                case "2":
                    return "Currency";
                case "3":
                    return "Date";
                case "4":
                    return "Time";
                case "5":
                    return "Multi Text/Codes";
                case "6":
                    return "Code";
                case "7":
                    return "Primary Record Index";
                case "8":
                    return "Entity";
                case "9":
                    return "State";
                case "10":
                    return "Claim Number Lookup";
                case "11":
                    return "Free Text";
                case "12":
                    return "Event Number Lookup";
                case "13":
                    return "Vehicle Lookup";
                case "14":
                    return "Multi-Code";
                case "15":
                    return "Multi-State";
                case "16":
                    return "Multi-Entity";
                case "17":
                    return "Grid";
                case "18":
                    return "Policy Tracking Lookup";
                case "19":
                    return "Policy Management Lookup";
                case "25":
                    return "HTML Text";
                case "31":
                    return "checkbox";
                case "22":
                    return "User Lookup";
                case "23":
                    return "Hyperlink";
                case "26":
                    return "Supplemental History Grid";
				case "35":
                    return "Attachment Incident Collection";
                case "36":
                    return "Person Involved Incindent Collection";
                case "41":
                    return "Admin Tracking Lookup";
                default:
                    return "<unknown>";
            }
        }

    }


    /// <summary>
    ///Purpose :   Index List
    /// </summary>
    public class IndexList
    {
        /// <summary>
        /// Connection String variable
        /// </summary>
        string m_sConnStr = "";
        private int m_iClientId = 0;

        /// <summary>
        /// Default Constructor with Connection String
        /// </summary>
        /// <param name="p_sConnString">Input Connection String parameter</param>
        public IndexList(string p_sConnString, int p_iClientId)
        {
            m_sConnStr = p_sConnString;
            m_iClientId = p_iClientId;
        }


        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument GetIndexList(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            string sTableName = "";
            DataSet objDsIndex = null;
            DataSet objDsIndexCol = null;
            XmlElement objNewLstRow = null;
            XmlElement objNewCol = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//SysTableName");
                sTableName = objNode.InnerText;
                objDsIndex = GetIndexes(sTableName);

                objNode = p_objXmlDocument.SelectSingleNode("//IndexList");
                if (objDsIndex.Tables.Count > 0)
                {
                    foreach (DataRow objRow in objDsIndex.Tables[0].Rows)
                    {
                       
                        objNewLstRow = p_objXmlDocument.CreateElement("listrow");
                        objNode.AppendChild(objNewLstRow);  //Listrow created

                        //Add rowid name
                        objNewCol = p_objXmlDocument.CreateElement("RowId");
                        objNewCol.InnerText = objRow["INDEX_NAME"].ToString();
                        objNewLstRow.AppendChild(objNewCol);

                        //Add index name
                        objNewCol = p_objXmlDocument.CreateElement("IndexName");
                        objNewCol.InnerText = objRow["INDEX_NAME"].ToString();
                        objNewLstRow.AppendChild(objNewCol);

                        //Add field list
                        objNewCol = p_objXmlDocument.CreateElement("IndexField");
                        objNewCol.InnerText = objRow["INDEX_KEYS"].ToString();
                        objNewLstRow.AppendChild(objNewCol);

                        //Add Unique
                        objNewCol = p_objXmlDocument.CreateElement("Unique");
                        objNewLstRow.AppendChild(objNewCol);
                        if (objRow["INDEX_DESCRIPTION"].ToString().ToUpper().IndexOf("UNIQUE") > 0)
                            objNewCol.InnerText = "Yes";
                        else
                            objNewCol.InnerText = "No";

                    }
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IndexList.GetIndexList.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                objNewLstRow = null;
                objNewCol = null;
                if (objDsIndex != null)
                {
                    objDsIndex.Dispose();
                    objDsIndex = null;
                }
                if (objDsIndexCol != null)
                {
                    objDsIndexCol.Dispose();
                    objDsIndexCol = null;
                }
            }
        }

        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument CreateIndex(XmlDocument p_objXmlDocument)
        {
            string sTableName = "";
            string sIndexName = "";
            string sIndexFields = "";
            XmlNode objNode = null;
            DbConnection objCon = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                sTableName = objNode.InnerText;

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='IndexName']");
                sIndexName = objNode.InnerText;
                if (sIndexName.Length > 18)
                    sIndexName = sIndexName.Substring(0, 18);

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedFieldList']");
                sIndexFields = objNode.InnerText;

                objCon = DbFactory.GetDbConnection(m_sConnStr);
                objCon.Open();

                objCon.ExecuteNonQuery("CREATE INDEX " + sIndexName + " ON " + sTableName + " (" + sIndexFields + ")");

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IndexList.CreateIndex.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                if (objCon != null)
                    objCon.Dispose();
            }
        }


       
        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument GetAddIndex(XmlDocument p_objXmlDocument)
        {
            string sTableName = "";
            XmlNode objNode = null;
            DataSet objDs = null;
            XmlElement objNew = null;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                sTableName = objNode.InnerText;

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AvlFieldsList']");

                objDs = DbFactory.GetDataSet(m_sConnStr, "SELECT * FROM " + sTableName + " WHERE 1=2", m_iClientId);
                foreach (DataColumn objCol in objDs.Tables[0].Columns)
                {
                    objNew = p_objXmlDocument.CreateElement("option");
                    objNew.SetAttribute("value", objCol.ColumnName);
                    objNew.InnerText = objCol.ColumnName;
                    objNode.AppendChild(objNew);
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("IndexList.CreateIndex.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objDs != null)
                {
                    objDs.Dispose();
                    objDs = null;
                }
                objNew = null;
            }
        }

        private DataSet GetIndexes(string p_sTableName)
        {
            DbConnection objConn = null;
            
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string sSQL = "";
            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                switch (objConn.DatabaseType)
                {
                    case eDatabaseType.DBMS_IS_ACCESS:
                        break;
                    case eDatabaseType.DBMS_IS_INFORMIX:
                        break;
                    case eDatabaseType.DBMS_IS_SQLSRVR:
                        sSQL = "SP_HELPINDEX " + p_sTableName;
                        break;
                    case eDatabaseType.DBMS_IS_SYBASE:
                        break;
                    case eDatabaseType.DBMS_IS_ORACLE:
                        sSQL = string.Format("SELECT INDEX_NAME,UNIQUENESS FROM USER_INDEXES WHERE TABLE_NAME={0}", "~p_sTableName~");
                        dictParams.Add("p_sTableName", p_sTableName);
                        DataSet objDsIndxNam = DbFactory.ExecuteDataSet(m_sConnStr, sSQL, dictParams, m_iClientId);
                        dictParams.Clear();
                        DataSet objDsIndxCol = null;
                        DataSet objRetDs = new DataSet();
                        DataTable oDT = new DataTable("USER_IND_COLUMNS");
                        DataColumn oDC = new DataColumn("INDEX_NAME", System.Type.GetType("System.String"));
                        oDT.Columns.Add(oDC);
                        oDC = new DataColumn("INDEX_DESCRIPTION", System.Type.GetType("System.String"));
                        oDT.Columns.Add(oDC);
                        oDC = new DataColumn("INDEX_KEYS", System.Type.GetType("System.String"));
                        oDT.Columns.Add(oDC);
                        objRetDs.Tables.Add(oDT);

                        foreach (DataRow objRow in objDsIndxNam.Tables[0].Rows)
                        {
                            DataRow objNewR = objRetDs.Tables[0].NewRow();
                            sSQL = string.Format("SELECT COLUMN_NAME FROM USER_IND_COLUMNS WHERE INDEX_NAME={0}", "~INDEX_NAME~");
                            dictParams.Add("INDEX_NAME", objRow["INDEX_NAME"].ToString());
                            string sKeys = "";
                            objDsIndxCol = DbFactory.ExecuteDataSet(m_sConnStr, sSQL, dictParams, m_iClientId);
                            dictParams.Clear();
                            foreach (DataRow oR in objDsIndxCol.Tables[0].Rows)
                            {
                                if (sKeys == "")
                                    sKeys = oR["COLUMN_NAME"].ToString();
                                else
                                    sKeys = sKeys + "," + oR["COLUMN_NAME"].ToString();
                            }

                            objNewR["INDEX_NAME"] = objRow["INDEX_NAME"].ToString();
                            if (objRow["UNIQUENESS"].ToString().IndexOf("NONUNIQUE") > 0)
                                objNewR["INDEX_DESCRIPTION"] = "";
                            else
                                objNewR["INDEX_DESCRIPTION"] = objRow["UNIQUENESS"].ToString();
                            objNewR["INDEX_KEYS"] = sKeys;
                            objRetDs.Tables[0].Rows.Add(objNewR);
                        }
                        if (objDsIndxCol != null)
                        {
                            objDsIndxCol.Dispose();
                        }
                        if (objDsIndxNam != null)
                        {
                            objDsIndxNam.Dispose();
                        }
                        return objRetDs;
                    case eDatabaseType.DBMS_IS_DB2:
                        break;
                }
                return DbFactory.GetDataSet(m_sConnStr, sSQL, m_iClientId);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }


        private DataSet GetIndexCols(string p_sTableName, string p_sIndexName)
        {
            DbConnection objConn = null;
            string sSQL = "";
            try
            {
                objConn = DbFactory.GetDbConnection(m_sConnStr);
                objConn.Open();
                switch (objConn.DatabaseType)
                {
                    case eDatabaseType.DBMS_IS_ACCESS:
                        break;
                    case eDatabaseType.DBMS_IS_INFORMIX:
                        break;
                    case eDatabaseType.DBMS_IS_SQLSRVR:
                        sSQL = "SELECT SYSINDEXES.ID TABLE_ID, SYSINDEXES.INDID INDEX_ID ," +
                            "SYSINDEXKEYS.COLID COLUMN_ID,SYSCOLUMNS.NAME COLUMN_NAME " +
                            "FROM SYSINDEXKEYS,SYSCOLUMNS,SYSOBJECTS,SYSINDEXES WHERE " +
                            "SYSINDEXKEYS.INDID=SYSINDEXES.INDID AND SYSINDEXES.NAME='" +
                            p_sIndexName + "' AND SYSINDEXKEYS.ID=SYSOBJECTS.ID AND " +
                            "SYSINDEXKEYS.COLID=SYSCOLUMNS.COLID AND SYSCOLUMNS.ID=SYSOBJECTS.ID " +
                            "AND SYSOBJECTS.NAME='" + p_sTableName + "'";
                        break;
                    case eDatabaseType.DBMS_IS_SYBASE:
                        break;
                    case eDatabaseType.DBMS_IS_ORACLE:
                        break;
                    case eDatabaseType.DBMS_IS_DB2:
                        break;
                }
                return DbFactory.GetDataSet(m_sConnStr, sSQL, m_iClientId);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }
    }


    /// <summary>
    ///Purpose :   Datafield Form
    /// </summary>
    public class TableField : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private string[,] arrFields = {
			{"RowId", "FIELD_ID"},
			{"SeqNo", "SEQ_NUM"},
			{"SuppTblName", "SUPP_TABLE_NAME"},
			{"SysFieldName", "SYS_FIELD_NAME"},
			{"FieldType", "FIELD_TYPE"},
			{"FieldSize", "FIELD_SIZE"},
			{"RequiredFlag", "REQUIRED_FLAG"},
            {"FASReportableflag","FAS_REPORTABLE"},
			{"DeleteFlag", "DELETE_FLAG"},
			{"LookupFlag", "LOOKUP_FLAG"},
			{"IsPattern", "IS_PATTERNED"},
			{"Pattern", "PATTERN"},
			{"CodeFileId", "CODE_FILE_ID"},
			{"GrpAssoFlag", "GRP_ASSOC_FLAG"},
			{"AssoField", "ASSOC_FIELD"},
			{"HelpContext", "HELP_CONTEXT_ID"},
			{"NetVisibleFlag", "NETVISIBLE_FLAG"},
			{"UserPrompt", "USER_PROMPT"},
            {"MultiSelect", "MULTISELECT"},
            {"chkhtmltextconfig", "HTMLTXTCNFG"},
             {"chkBoxSearchable","IS_SEARCHABLE"},
			 {"LineOfBusinessSuppGrid","LINE_OF_BUSINESS"},
            {"AdminTrackTableName","ADMIN_TRACK_TABLE_NAME"},
            {"AdminTrackDisplayFld","ADMIN_TRACK_DISPLAY_FLD"}
									  };

        private string m_sUserName = "";    

        private int m_iClientId = 0;
        #region Private variables
        private string m_netViewFormsConnString = "";
        private string m_sUserId = "";
        private string m_sPassword = "";
        private string m_sDSNName = "";
        private string m_sDSNId = "";
        private string m_sSecurityDSN = "";
        private string m_sConnStr = "";

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion
        
        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public TableField(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        
        public TableField(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_sUserName = p_sUserName;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="p_sUserId">User ID</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDSNName">DSN Name</param>
        /// <param name="p_sDSNId">DSN Id</param>
        /// <param name="p_sConnString">Connection String</param>
        public TableField(string p_sUserId, string p_sPassword, string p_sDSNName, string p_sDSNId, string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys) 
        { 
            m_iClientId = p_iClientId;
            ConnectString = p_sConnString;
            m_sConnStr = p_sConnString;
            m_sUserName = p_sUserId;
            m_sDSNName = p_sDSNName;
            m_sUserId = p_sUserId;
            m_sPassword = p_sPassword;
            m_sDSNId = p_sDSNId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_sSecurityDSN = ConnectionStringKeys.RMXSecurity;
            m_netViewFormsConnString = ConnectionStringKeys.ViewDataSource;
           
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "SUPP_DICTIONARY";
            KeyField = "FIELD_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }


        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>

        public XmlDocument Get(XmlDocument p_objXmlDocument, UserLogin p_userLogin)
        {
            XmlNode objNod = null;
            XmlElement objNewElm = null;
            XmlNode objNodCodeLst = null;
            XmlNode objListType = null;
            XmlNode objTemp = null;
            DbReader objRdr = null;
            LocalCache objCache = null;
            string sTableType = "";
            string sSQL = "";
            string sRowId = "";
            string sSourceField = "";
            string sSourceFieldTemp = "";
            XmlNodeList objNodeList = null;
            string sSysFieldName = string.Empty;
            string sSysTableName = string.Empty;            
            SysSettings objSysSettings = null;
            XmlNode objEnhNode = null;
            ColLobSettings oLobSettings = null;
            LocalCache m_objLocalCache = null;
            XmlNode objTempNode = null;

            bool bIsPolEnhALAllowed = false;
            bool bIsPolEnhPCAllowed = false;
            bool bIsPolEnhGLAllowed = false;
            bool bIsPolEnhWCAllowed = false;
            bool bIsPolTrackAllowed = false;
            XmlNode objTrackNode = null;
            int iUserOrGroup = 0;
            try
            {
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='TableType']");
                if (objNod != null)
                    sTableType = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNod != null)
                    sRowId = objNod.InnerText;
                if((!string.IsNullOrEmpty(sRowId) && sRowId.Trim()!="0"))
                {
                    sSQL = "SELECT DTTM_RCD_LAST_UPD FROM SUPP_DICTIONARY WHERE FIELD_ID =" + sRowId;
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);

                    while (objRdr.Read())
                    {
                        p_objXmlDocument.SelectSingleNode("//internal[@name='DttmLastUpdtd']").InnerText = objRdr.GetValue(0).ToString();
                    }
                }
                objSysSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);

                objTempNode = null;

                objTempNode = p_objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']");
                if (objTempNode != null)
                {
                    if (Conversion.ConvertStrToBool(objSysSettings.UseMultiCurrency.ToString()))
                    {
                        p_objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']").InnerText = "true";
                    }
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']");
                if (objNod != null)
                {
                    objListType = p_objXmlDocument.SelectSingleNode("//control[@name='ListType']");
                    if (objListType.InnerText != "")
                    {
                        sSourceField = p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']/@value").InnerText;
                        objNodeList = p_objXmlDocument.SelectNodes("//control[@name='SourceField']//option");
                        foreach (XmlNode objNode in objNodeList)
                        {
                            sSourceFieldTemp = ((XmlElement)objNode).GetAttribute("value");
                            if (sSourceFieldTemp == sSourceField)
                            {
                                if (sSourceField.IndexOf("'") >= 0)
                                {
                                    objListType.InnerText = objListType.InnerText.Replace("'", "`");
                                    ((XmlElement)objNode).SetAttribute("value", objListType.InnerText);
                                    ((XmlElement)objNod).SetAttribute("value", objListType.InnerText);
                                }
                                break;
                            }
                        }
                        p_objXmlDocument.SelectSingleNode("//control[@name='AssoField']").InnerText = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@value='" + objListType.InnerText + "']")).GetAttribute("fieldname");

                        if (objListType.InnerText.IndexOf("`") >= 0)
                        {
                            XmlNode objNodeOption = p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@value='" + objListType.InnerText + "']");
                            objListType.InnerText = objListType.InnerText.Replace("`", "'");
                            ((XmlElement)objNodeOption).SetAttribute("value", objListType.InnerText);
                            ((XmlElement)objNod).SetAttribute("value", objListType.InnerText);
                        }
                        objNodCodeLst = p_objXmlDocument.SelectSingleNode("//control[@name='GAList']");
                        SourceFieldChanged(p_objXmlDocument);
                        objNodCodeLst.InnerText = "";
                        objListType.InnerText = "";
                        objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                        if (objNod != null)
                        {
                            if (((XmlElement)objNod).GetAttribute("value") == "")
                            {

                                ((XmlElement)objNod).SetAttribute("value", p_objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']").InnerText);
                                objTemp = p_objXmlDocument.SelectSingleNode("//form");
                                ((XmlElement)objTemp).Attributes["title"].Value = "Modify Field";
                                objTemp = p_objXmlDocument.SelectSingleNode("//group");
                                ((XmlElement)objTemp).Attributes["title"].Value = "Add/Edit Field";
                            }
                        }
                        return p_objXmlDocument;
                    }
                    if (sTableType == "6")
                    {
                        if (p_objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText != "FIELDTYPE")
                        {
                            FillListWithGAFields(p_objXmlDocument);
                            if (sRowId == "")
                            {
                                p_objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = "";
                                return p_objXmlDocument;
                            }
                        }
                    }
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                if (objNod != null)
                {
                    if (((XmlElement)objNod).GetAttribute("value") != "")
                    {
                        if (objNod != null)
                        {
                            if (((XmlElement)objNod).GetAttribute("value") != "")
                            {

                                objTemp = p_objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                                objTemp.InnerText = ((XmlElement)objNod).GetAttribute("value");
                            }
                        }
                        LoadCodeFile(p_objXmlDocument, ((XmlElement)objNod).GetAttribute("value"));
                        if (p_objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText == "FIELDTYPE")
                        {
                            p_objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = "";
                            return p_objXmlDocument;
                        }
                    }
                }
                XMLDoc = p_objXmlDocument;
               
                base.Get();

              
                if (objSysSettings.HistTrackEnable)
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
                    if (objNod != null)
                    {
                        sSysFieldName = objNod.InnerText;
                    }
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                    if (objNod != null)
                    {
                        sSysTableName = objNod.InnerText;
                    }

                    if (sSysFieldName != string.Empty && sSysTableName != string.Empty)
                    {
                        sSQL = string.Format(@"SELECT COUNT(HC.COLUMN_ID) FROM HIST_TRACK_TABLES HT 
                                            INNER JOIN HIST_TRACK_DICTIONARY HD ON HT.TABLE_ID=HD.TABLE_ID 
                                            INNER JOIN HIST_TRACK_COLUMNS HC ON HC.COLUMN_ID=HD.COLUMN_ID 
                                            WHERE HT.TABLE_NAME = '{0}' AND HD.COLUMN_NAME = '{1}'", sSysTableName, sSysFieldName);
                        objNod = p_objXmlDocument.SelectSingleNode("//control[@name='hdnHistoryTracking']");
                        if (objNod != null)
                        {
                            objNod.InnerText = Convert.ToBoolean(DbFactory.ExecuteScalar(ConnectString, sSQL)).ToString();
                        }
                    }
                }
                
                
                if (((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value") != "")
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                    if (objNod != null)
                    {
                        if (((XmlElement)objNod).GetAttribute("value") != "")
                        {
                            if (objNod != null)
                            {
                                if (((XmlElement)objNod).GetAttribute("value") != "")
                                {

                                    objTemp = p_objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                                    objTemp.InnerText = ((XmlElement)objNod).GetAttribute("value");
									
                                    if (objTemp.InnerText == "22")
                                    {
                                        if (sRowId != string.Empty)
                                        {
                                            sSQL = String.Format("Select USER_GROUP_IND from SUPP_USERGROUP_DICT WHERE FIELD_ID = {0}", sRowId);
                                            object objReturnVal = DbFactory.ExecuteScalar(ConnectString, sSQL);

                                            if (objReturnVal != null)
                                                iUserOrGroup = Conversion.ConvertObjToInt(objReturnVal, m_iClientId);

                                            objTemp = p_objXmlDocument.SelectSingleNode("//control[@name='ddUsersGroups']");
                                            ((XmlElement) objTemp).SetAttribute("value", iUserOrGroup.ToString());
                                        }
                                    }
                                    
                                    if (((XmlElement)objNod).GetAttribute("value") == "23")
                                    {
                                        sSQL = String.Format("SELECT WEB_LINK_ID FROM SUPP_DICTIONARY WHERE FIELD_ID = {0}", sRowId);
                                        objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                                        while (objRdr.Read())
                                        {
                                            ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']")).SetAttribute("value", objRdr.GetInt32(0).ToString());
                                        }
                                    }
                                    
                                }
                            }
                        }
                    }

                    LoadCodeFile(p_objXmlDocument, ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value"));
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                if (objNod != null)
                {
                    objNod.InnerText = "";
                    
                    for (int iCtr = 0; iCtr <= 19; iCtr++)
                    {
                        objNewElm = p_objXmlDocument.CreateElement("option");
                        objNewElm.SetAttribute("value", iCtr.ToString());
                        objNewElm.InnerText = FieldList.TypeToName(iCtr.ToString());
                        objNod.AppendChild(objNewElm);
                    }
					
                    objNewElm = p_objXmlDocument.CreateElement("option");
                    objNewElm.SetAttribute("value", "26");
                    objNewElm.InnerText = FieldList.TypeToName("26");
                    objNod.AppendChild(objNewElm);
                }

                bIsPolTrackAllowed = p_userLogin.IsAllowed(Security.UserPermissions.RMB_POLMGT);
                objTrackNode = p_objXmlDocument.SelectSingleNode("//internal[@name='TrackPolFlag']");
                m_objLocalCache = new LocalCache(base.ConnectString, m_iClientId, configKeys, connectionStrings);
                oLobSettings = new ColLobSettings(base.ConnectString,m_iClientId);
                if (objTrackNode != null)
                {
                    if (bIsPolTrackAllowed == true)
                    {
                        if (!(oLobSettings[m_objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            oLobSettings[m_objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            oLobSettings[m_objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            oLobSettings[m_objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1))
                        {
                            p_objXmlDocument.SelectSingleNode("//internal[@name='TrackPolFlag']").InnerText = "1";
                        }
                    }
                }
                bIsPolEnhALAllowed = p_userLogin.IsAllowed(Security.UserPermissions.RMB_POLMGTAL_ENH);
                bIsPolEnhPCAllowed = p_userLogin.IsAllowed(Security.UserPermissions.RMB_POLMGTPC_ENH);
                bIsPolEnhGLAllowed = p_userLogin.IsAllowed(Security.UserPermissions.RMB_POLMGTGL_ENH);
                bIsPolEnhWCAllowed = p_userLogin.IsAllowed(Security.UserPermissions.RMB_POLMGTWC_ENH);

                objEnhNode = p_objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']");
                if (objEnhNode !=  null)
                {
                    if (bIsPolEnhALAllowed || bIsPolEnhPCAllowed || bIsPolEnhGLAllowed || bIsPolEnhWCAllowed)
                    {
                        if (oLobSettings[m_objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            oLobSettings[m_objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            oLobSettings[m_objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            oLobSettings[m_objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1)
                        {
                            p_objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']").InnerText = "1";
                        }
                    }
                }
                if (sTableType == "6" && sRowId != "")
                {
                    if (p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option") != null)
                    {
                        ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option[@fieldname='" + p_objXmlDocument.SelectSingleNode("//control[@name='AssoField']").InnerText + "']")).GetAttribute("value"));
                    }
                    SourceFieldChanged(p_objXmlDocument);
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='GAList']");
                    if (objNod != null)
                    {
                        sSQL = "SELECT ASSOC_CODE_ID FROM SUPP_ASSOC WHERE FIELD_ID = " + sRowId;
                        objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                        while (objRdr.Read())
                        {
                            objNewElm = p_objXmlDocument.CreateElement("Item");
                            objNewElm.SetAttribute("value", objRdr.GetInt32(0).ToString());
                            switch (((XmlElement)objNod).GetAttribute("type"))
                            {
                                case "codelist":
                                    objNewElm.InnerText = PopulateValueForCode(
                                        ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).GetAttribute("value")
                                        , objRdr.GetInt32(0).ToString());
                                    break;
                                case "orglist":
                                    objNewElm.InnerText = UTILITY.GetOrg(objRdr.GetInt32(0).ToString(), ConnectString, m_iClientId, configKeys, connectionStrings);
                                    break;
                                case "eidlookup":
                                    string sFirstEid = "";
                                    string sLastEid = "";
                                    if (objCache == null)
                                    {
                                        objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                                    }
                                    objCache.GetEntityInfo(objRdr.GetInt32(0), ref sFirstEid, ref sLastEid);
                                    objNewElm.InnerText = sLastEid;
                                    //if (sFirstEid != "" )
                                    if (sFirstEid != "" && sLastEid != "")
                                        objNewElm.InnerText += ", " + sFirstEid;
                                    else if (sLastEid == "" && sFirstEid != "")
                                        objNewElm.InnerText = sFirstEid;
                                    else
                                        objNewElm.InnerText = sLastEid;
                                    ((XmlElement)objNod).SetAttribute("codeid", Conversion.ConvertObjToStr(objRdr.GetInt32(0)));
                                    break;
                                case "entitylookup":
                                    string sFirst = "";
                                    string sLast = "";
                                    objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                                    objCache.GetEntityInfo(objRdr.GetInt32(0), ref sFirst, ref sLast);
                                    objNewElm.InnerText = sLast;
                                    if (sFirst != "")
                                        objNewElm.InnerText += ", " + sFirst;
                                    break;

                            }

                            objNod.AppendChild(objNewElm);
                        }
                        objRdr.Dispose();
                        XmlNode objTmp = p_objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
                        string sAssoField = objTmp.InnerText;
                        if (sAssoField.IndexOf("'") >= 0)
                        {
                            sAssoField = sAssoField.Replace("'", "`");
                        }

                        XmlNode objTmp2 = p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@fieldname='" + sAssoField + "']");
                        if (objTmp2 != null)
                        {
                            sAssoField = ((XmlElement)objTmp2).GetAttribute("value");
                            ((XmlElement)objNod).SetAttribute("codetable", sAssoField);
                            ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", sAssoField);
                        }
                        else
                        {
                            ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", sAssoField);
                            ((XmlElement)objNod).SetAttribute("codetable", sAssoField);
                        }

                        if (sAssoField.IndexOf("`") >= 0)
                        {
                            sAssoField = sAssoField.Replace("`", "'");
                            ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", sAssoField);
                        }

                        objTmp2 = null;
                        SourceFieldChanged(p_objXmlDocument);
                    }
                }
                if (sTableType == "9")
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='lblGroup']");
                    if (objNod != null)
                    {
                        ((XmlElement)objNod).SetAttribute("sectiontitle", "Jurisdiction Association");
                    }
                }

                if (sTableType == "9" && sRowId != "" && p_objXmlDocument.SelectSingleNode("//control[@name='GrpAssoFlag']").InnerText == "-1")
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='Juridiction']");
                    if (objNod != null)
                    {
                        sSQL = "SELECT ASSOC_CODE_ID FROM SUPP_ASSOC WHERE FIELD_ID = " + sRowId;
                        objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                        while (objRdr.Read())
                        {
                            objNewElm = p_objXmlDocument.CreateElement("Item");
                            objNewElm.SetAttribute("value", objRdr.GetInt32(0).ToString());
                            objNewElm.InnerText = UTILITY.GetState(objRdr.GetInt32(0).ToString(), ConnectString, m_iClientId, configKeys, connectionStrings);
                            objNod.AppendChild(objNewElm);
                        }
                        objRdr.Dispose();
                    }
                }

                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableField.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                objNod = null;
                objNewElm = null;
                objNodCodeLst = null;
                objListType = null;
                objEnhNode = null;
                objTrackNode = null;
                if (oLobSettings != null)
                {
                    oLobSettings = null;
                }
                if (m_objLocalCache != null)
                {
                    m_objLocalCache = null;
                }
                objSysSettings = null;
            }
        }

        private string CullTableName(string p_spassed, char p_delim)
        {
            if (p_delim != ' ')
            {
                if (p_spassed.IndexOf(p_delim.ToString()) > -1)
                {
                    return p_spassed.Split(p_delim)[0];
                }
                else
                    return p_spassed;
            }
            else
            {
                if (p_spassed.IndexOf("$") > -1)
                {
                    return p_spassed.Split('$')[0];
                }
                else if (p_spassed.IndexOf('*') > -1)
                {
                    if (p_spassed.IndexOf("JUDGES") > -1 || p_spassed.IndexOf("ATTORNEYS") > -1 || p_spassed.IndexOf("EMPLOYEES") > -1 || p_spassed.IndexOf("LEASE_COMPANY") > -1 || p_spassed.IndexOf("ATTORNEY_FIRMS") > -1)
                        return "LOOKUP";
                    else
                        return p_spassed.Split('*')[0];
                }
                else if (p_spassed.IndexOf("STATE_ID") > -1 || p_spassed.IndexOf("STATE_ROW_ID") > -1 || p_spassed.IndexOf("DRIVLIC_STATE") > -1)
                {
                    p_spassed = "STATES";
                    return p_spassed;
                }             
                else if (p_spassed.IndexOf("SUPERVISOR_EID") > -1 || p_spassed.IndexOf("CO_ATTORNEY_EID") > -1 || p_spassed.IndexOf("JUDGE_EID") > -1 || p_spassed.IndexOf("LEASING_CO_EID") > -1 || p_spassed.IndexOf("ATTORNEY.PARENT_EID") > -1)
                {
                    return "LOOKUP";
                }
                else
                    return p_spassed;
            }
        }

        /// <summary>
        /// SourceFieldChanged
        /// </summary>
        /// <param name="p_objXmlDoc">input xml document</param>
        private void SourceFieldChanged(XmlDocument p_objXmlDoc)
        {
            string sTableName = "";
            XmlNode objNod = null;
            LocalCache objCache = null;
            DbReader objRdr = null;
            int iTypeCode = 0;
            try
            {
                objNod = p_objXmlDoc.SelectSingleNode("//control[@name='GAList']");
                if (objNod != null)
                {
                    sTableName = ((XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='SourceField']")).GetAttribute("value");
                    sTableName = CullTableName(sTableName, ' ');
                    objRdr = DbFactory.GetDbReader(ConnectString, "SELECT GLOSSARY_TYPE_CODE FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + sTableName + "'");
                    if (objRdr.Read() || sTableName == "LOOKUP" || sTableName == "ORGH")
                    {
                        if (sTableName == "LOOKUP" || sTableName == "ORGH")
                            iTypeCode = 0;
                        else
                            iTypeCode = objRdr.GetInt32("GLOSSARY_TYPE_CODE");
                        switch (iTypeCode)
                        {
                            case 4:
                            case 7:
                                ((XmlElement)objNod).SetAttribute("type", "entitylookup");
                                
                                break;
                            case 5:
                                ((XmlElement)objNod).SetAttribute("type", "orglist");
                                break;
                            default:
                                switch (sTableName)
                                {
                                    case "STATES":
                                    case "ORGH":
                                    case "ENTITY":
                                          ((XmlElement)objNod).SetAttribute("codetable", sTableName);
                                          ((XmlElement)objNod).SetAttribute("type", "codelist");
                                        break;

                                    case "LOOKUP":
                                        ((XmlElement)objNod).SetAttribute("codetable", sTableName);
                                        ((XmlElement)objNod).SetAttribute("type", "eidlookup");
                                    break;

                                    default:
                                    if (iTypeCode == 2 || iTypeCode == 3)
                                    {
                                        ((XmlElement)objNod).SetAttribute("codetable", sTableName);
                                        ((XmlElement)objNod).SetAttribute("type", "codelist");
                                    }
                                    break;
                                }

                                break;
                        }
                    }
                }

            }
            finally
            {
                objNod = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
            }
        }

        /// <summary>
        /// LoadCodeFile
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="p_sFieldType"></param>
        private void LoadCodeFile(XmlDocument p_objXmlDoc, string p_sFieldType)
        {
            string sSQL = "";
            DbReader objRdr = null;
            XmlNode objCodeFileNode = null;
            XmlElement objNewElm = null;
            SysSettings objSettings = null;
            string sSeperator = string.Empty;
            LocalCache objCache=null;
            try
            {
                objCodeFileNode = p_objXmlDoc.SelectSingleNode("//control[@name='CodeFileId']");
                objCodeFileNode.InnerText = "";
                if (p_sFieldType == "6" || p_sFieldType == "5" || p_sFieldType == "14")
                {
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                    sSQL = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                        "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND (GLOSSARY.DELETED_FLAG <> 1 OR GLOSSARY.DELETED_FLAG IS NULL) AND  GLOSSARY.GLOSSARY_TYPE_CODE IN (" +
                        "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME='GLOSSARY_TYPES' AND " +
                        "GLOSSARY.TABLE_ID=CODES.TABLE_ID AND CODES.SHORT_CODE IN ('2','3','10')) AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " + // Changed 1064 to 10: MITS 19126:smishra25
                        "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                }
                else if (p_sFieldType == "8" || p_sFieldType == "16" || p_sFieldType == "35" || p_sFieldType == "36")
                {
                    sSQL = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                        "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE IN ('4','5','7','11') AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " +
                        "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Entity File");
                }
                else if (p_sFieldType == "23")
                {
                    sSQL = "SELECT SYS_SETTINGS.ROW_ID,SYS_SETTINGS.ITEM FROM SYS_SETTINGS WHERE SYS_SETTINGS.USE_AS_SUPPLEMENTAL_LINK = -1";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "HyperLink");
                }
                else if (p_sFieldType == "2")
                {
                    objSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                    if (Conversion.ConvertStrToBool(objSettings.UseMultiCurrency.ToString()))
                    {
                        sSQL = "SELECT CODE_ID,SHORT_CODE FROM CODES INNER JOIN GLOSSARY ON CODES.TABLE_ID=GLOSSARY.TABLE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME='CURRENCY_TYPE' AND CODES.DELETED_FLAG=0  ";
                        ((XmlElement)objCodeFileNode).SetAttribute("title", "currencycodes");
                    }
                    else
                    {
                        return;
                    }
                }
                else if (p_sFieldType == "41")
                {
                    if (DbFactory.IsOracleDatabase(ConnectString))
                    {
                        sSeperator = "||";
                    }
                    else
                    {
                        sSeperator = "+";
                    }
                    objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                    sSQL = string.Format("SELECT GT.TABLE_ID, G.SYSTEM_TABLE_NAME {0} '~' {0} GT.TABLE_NAME FROM GLOSSARY G INNER JOIN GLOSSARY_TEXT GT ON G.TABLE_ID = GT.TABLE_ID WHERE DELETED_FLAG=0 AND GLOSSARY_TYPE_CODE={1} ORDER BY GT.TABLE_NAME",
                        sSeperator, objCache.GetCodeId("8", "GLOSSARY_TYPES"));
                }
                else
                    return;
                objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                while (objRdr.Read())
                {
                    objNewElm = p_objXmlDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", objRdr.GetInt32(0).ToString());
                    objNewElm.InnerText = objRdr.GetString(1);
                    objCodeFileNode.AppendChild(objNewElm);
                }
            }
            finally
            {
                objNewElm = null;
                objCodeFileNode = null;
                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to save it</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            string sTableType = ""; 
            XmlNode objNod = null;
            int iRowId = 0;
            int iFieldType = 0;
            int iFieldSize = 0;
            int iIsPatterned = 0;
            int iReq = 0;
            int iFASReportable = 0;
            int iMultiSelect = 0;
            int iUserGroups = 0;
            int iChkhtmltextConfig = 0;
            int iSearchable = 0;
            int iLookup = 0;
            int iCodeFileId = 0;
            int iCurrencyType = 0;
            int iGroupAsso = 0;
            int iNetVisible = 0;
            int iDelete = 0;
            int iHelpId = 0;
            bool isAdmin = false; 
            int iColumnNumber = 0;
            string sDttmLastUpd = string.Empty;
            string sSysTableName = "";
            string sSysFieldName = "";
            string sUserFieldName = "";
            string sGroupAsso = "";
            string sGroupAssoField = "";
            string sPattern = "";
            string[] arrGAListHidden = null;
            int varHideLOB_GC = -1;
            int varHideLOB_WC = -1;
            int varHideLOB_VA = -1;
            int varHideLOB_NOC= -1;
            int varHideLOB_HC = -1;
			string sLOB = string.Empty;
            int varHideLOB_PC = -1;
            string sColumns = "";
            LocalCache objCache = null; 
            SysSettings objSettings = null;
            string sAdminTrackTableName = string.Empty;
            string sAdminTrackDisplayFld = string.Empty;
            try
            {
                XMLDoc = p_objXmlDocument;
                p_objXmlDocument.InnerXml = p_objXmlDocument.InnerXml.Replace("'", "''");

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='TableType']");
                if (objNod != null)
                    sTableType = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNod != null)
                    iRowId = Conversion.ConvertStrToInteger(objNod.InnerText);

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                if (objNod != null)
                    iFieldType = Conversion.ConvertStrToInteger(((XmlElement)objNod).GetAttribute("value"));

                if (iFieldType == 0)
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                    if (objNod != null)
                        iFieldType = Conversion.ConvertStrToInteger(((XmlElement)objNod).InnerText);
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='ColCount']");
                if (objNod != null)
                    if (objNod.InnerText != null || objNod.InnerText != "")
                        iColumnNumber = Conversion.ConvertStrToInteger(objNod.InnerText);

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='Columns']");
                if (objNod != null)
                    sColumns = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                if (objNod != null)
                    sSysTableName = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
                if (objNod != null)
                    sSysFieldName = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='UserPrompt']");
                if (objNod != null)
                    sUserFieldName = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FieldSize']");
                if (objNod != null)
                    iFieldSize = Conversion.ConvertStrToInteger(objNod.InnerText);

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='RequiredFlag']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iReq = -1;
                    else
                        iReq = 0;
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='FASReportableflag']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iFASReportable = -1;
                    else
                        iFASReportable = 0;
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='MultiSelect']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iMultiSelect = -1;
                    else
                        iMultiSelect = 0;
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='ddUsersGroups']");
                if (objNod != null)
                {
                    iUserGroups = Convert.ToInt32(((XmlElement)objNod).GetAttribute("value"));
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='chkhtmltextconfig']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iChkhtmltextConfig = -1;
                    else
                        iChkhtmltextConfig = 0;
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='NetVisibleFlag']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iNetVisible = -1;
                    else
                        iNetVisible = 0;
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='chkBoxSearchable']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iSearchable = -1;
                    else
                        iSearchable = 0;
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='DeleteFlag']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iDelete = -1;
                    else
                        iDelete = 0;
                }

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='IsPattern']");
                if (objNod != null)
                    iIsPatterned = Conversion.ConvertStrToInteger(objNod.InnerText);

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='Pattern']");
                if (objNod != null)
                    sPattern = ((XmlElement)objNod).GetAttribute("value");

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='LookupFlag']");
                if (objNod != null)
                {
                    if (objNod.InnerText.ToLower().Trim().Equals("true"))
                        iLookup = -1;
                    else
                        iLookup = 0;
                }
                if (iFieldType == 9 || iFieldType == 15)
                {
                    objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                    iCodeFileId = objCache.GetTableId("STATES");
                }
                else if(iFieldType == 2)
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']");
                    if (objNod != null)
                        iCurrencyType = Conversion.ConvertStrToInteger(((XmlElement)objNod).GetAttribute("value"));

                    if(iCurrencyType==0)
                    {
                        objSettings = new SysSettings(m_sConnStr, m_iClientId, configKeys, connectionStrings);
                        iCurrencyType = objSettings.BaseCurrencyType;
                    }
                    iCodeFileId = iCurrencyType;  
                }
                 else
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']");
                    if (objNod != null)
                        iCodeFileId = Conversion.ConvertStrToInteger(((XmlElement)objNod).GetAttribute("value"));
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
                if (objNod != null)
                    sGroupAssoField = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='GAListHidden']");
                if (objNod != null)
                    sGroupAsso = objNod.InnerText;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='LineOfBusinessSuppGrid']/@value");
                if (objNod != null)
                {
                    sLOB = objNod.InnerText;
                }
                int LOB;
                if (string.IsNullOrEmpty(sLOB))
                {
                    LOB = 0;
                }
                else
                {
                    bool bIsSuccess = false;
                    LOB = Conversion.CastToType<int>(sLOB, out bIsSuccess);
                    if (iFieldType == 26 && LOB != 0)
                    {
                        sGroupAsso = sLOB;
                        iGroupAsso = -1;
                        sGroupAssoField = "CLAIM.LINE_OF_BUS_CODE";
                    }
                }
                if (sGroupAssoField == "CLAIM.LINE_OF_BUS_CODE")
                {
                    arrGAListHidden = sGroupAsso.Split(' ');
                    for (int iCtr = 0; iCtr < arrGAListHidden.Length; iCtr++)
                    {
                        switch (arrGAListHidden[iCtr])
                        {
                            case "241":    //for GC
                                varHideLOB_GC = 0;
                                break;
                            case "243":   //for WC
                                varHideLOB_WC = 0;
                                break;
                            case "242":  //for VA
                                varHideLOB_VA = 0;
                                break;
                            case "844":  //for NOC
                                varHideLOB_NOC = 0;
                                break;
                                
                            case "845":  //for PC
                                varHideLOB_PC = 0;
                                break;
                            case "847":  //for HC
                                varHideLOB_HC = 0;
                                break;
                        }
                    }
                }
                else
                {
                    varHideLOB_GC = 0;
                    varHideLOB_WC = 0;
                    varHideLOB_VA = 0;
                    varHideLOB_NOC = 0;
                    varHideLOB_PC = 0;
                    varHideLOB_HC = 0;
                }

				if(sTableType=="9")
                {
                    objNod = p_objXmlDocument.SelectSingleNode("//control[@name='JuridictionHidden']");
                    if (objNod != null)
                        sGroupAsso = objNod.InnerText;
                }

                if (sTableType == "8")
                {
                    isAdmin = true;
                }
                else
                {
                    isAdmin = false;
                }
                if (sGroupAsso == "")
                    iGroupAsso = 0;
                else
                    iGroupAsso = -1;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='HelpContext']");
                if (objNod != null)
                    iHelpId = Conversion.ConvertStrToInteger(objNod.InnerText);
                objNod = p_objXmlDocument.SelectSingleNode("//internal[@name='DttmLastUpdtd']");
                if (objNod != null)
                    sDttmLastUpd = objNod.InnerText;
                bool objflag;

                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='AdminTrackTableName']");
                if (objNod != null)
                {
                    sAdminTrackTableName = objNod.InnerText;
                }
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='AdminTrackDisplayFld']");
                if (objNod != null)
                {
                    sAdminTrackDisplayFld = objNod.InnerText;
                }
                objflag = CreateField(iRowId, sSysTableName, sSysFieldName, sUserFieldName, iFieldType, iFieldSize, iReq,
                  iIsPatterned, iLookup, iCodeFileId, iGroupAsso, sGroupAsso, iNetVisible, iDelete, sGroupAssoField, sPattern, iHelpId, sColumns, iColumnNumber,
                 LOB, varHideLOB_WC, varHideLOB_GC, varHideLOB_VA, varHideLOB_NOC, varHideLOB_PC, isAdmin, iFASReportable, iMultiSelect, iUserGroups, iChkhtmltextConfig, varHideLOB_HC, sDttmLastUpd, iSearchable, iCurrencyType, sAdminTrackTableName, sAdminTrackDisplayFld);
                objNod = p_objXmlDocument.SelectSingleNode("//internal[@name='Duplicate_Flag']");
                if (objNod!=null)
                {
                 if (objflag == false)
                {
                        objNod.InnerText = "Yes";
                }
                else
                    objNod.InnerText = "No";
                }
                return XMLDoc;
            }
            catch (RMAppException p_objEx)
            {

                throw new RMAppException(p_objEx.Message, p_objEx);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableField.Save.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNod = null;
            }
        }

        /// <summary>
        /// GetGAForStateTable
        /// </summary>
        /// <param name="p_sStateTableName">tablename</param>
        /// <returns>ga state</returns>
        private string GetGAForStateTable(string p_sStateTableName)
        {
            switch (p_sStateTableName)
            {
                case "WC_":
                case "_SUPP":
                    return "CLAIM.FILING_STATE_ID";
                default:
                    return "";
            }
        }

        /// <summary>
        /// Function upgrades aspx of specified form in NET_VIEW_FORMS table
        /// </summary>
        /// <param name="xmlToUpgrade">Form Name to be upgraded</param>
        /// <returns></returns>
        public bool UpgradeXmlToAspx(string sXmlName, bool pIsPowerviewable, int iAdmintrackingTableType = 0)
        {
            XmlDocument xdoc = new XmlDocument();
            XmlDocument xUXdoc = new XmlDocument();
            XmlDocument xdocAdmin = new XmlDocument();
            StringBuilder convertedAspx;
            int iUpdate = 0;
            int iAdminTableRows = 0;
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbParameter objParamXml = null;

            DbParameter objParamUXXml = null;

            DbParameter objParamCaption = null;
            DbConnection oConn = null;
            StringBuilder sbSql = new StringBuilder("");
            StringBuilder sbSelectSql = new StringBuilder("");
            StringBuilder sbAdminTablesCount = new StringBuilder("");
            string sSQLAdminTablesList = string.Empty;
            DataSet ds = null;
            ArrayList retAdminTables = new ArrayList();
            bool bSuccess = false;
            string sPageName = "";
            string sFormName = "";
            PowerViewMode CurrentMode = PowerViewMode.SUPP;
            UpgradeSection CurrentSection = UpgradeSection.ONLYSUPP;
            bool isTopDown = default(bool);
            bool isReadOnly = default(bool);
            XmlElement objElm = null;
            bool bIsSucess = false;
            bool isPowerview = false;
            string pvViewXml = string.Empty;
            string pvUXXml = string.Empty;

            try
            {

                sbSelectSql.Append("SELECT FORM_NAME,VIEW_XML,VIEW_ID,UX_VIEW_XML FROM NET_VIEW_FORMS WHERE FORM_NAME NOT LIKE '%LIST.XML' AND FORM_NAME NOT LIKE '%.XSL' AND FORM_NAME NOT LIKE '%.SCC' AND DATA_SOURCE_ID ='" + m_sDSNId + "'");
                if (sXmlName != "")
                {
                    sbSelectSql.Append("AND FORM_NAME = '");
                    sbSelectSql.Append(sXmlName);
                    sbSelectSql.Append("'");
                }
                ds = DbFactory.GetDataSet(m_netViewFormsConnString, sbSelectSql.ToString(), m_iClientId);
                oConn = DbFactory.GetDbConnection(m_netViewFormsConnString); ;
                PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(m_iClientId, configKeys, connectionStrings);
                XmlDocument objJurisData = new XmlDocument();
                int i = 0;

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    oConn.Open();
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        if (i < ds.Tables[0].Rows.Count)
                        {
                            string rowval = Conversion.ConvertObjToStr(ds.Tables[0].Rows[i]["VIEW_XML"]);
                            if (rowval != null && rowval != "")
                            {
                                isPowerview = false;
                                sFormName = row["FORM_NAME"].ToString();
                                sbSql.Remove(0, sbSql.Length);
                                xdoc.LoadXml(row["VIEW_XML"].ToString());
                                objElm = (XmlElement)xdoc.GetElementsByTagName("form")[0];
                                if (objElm != null && objElm.Attributes["readonly"] != null)
                                    isReadOnly = Conversion.CastToType<bool>(objElm.Attributes["readonly"].Value, out bIsSucess);
                                if (row["VIEW_ID"].ToString() == "0" || !pIsPowerviewable) 
                                {
                                    if (row["FORM_NAME"].ToString().IndexOf("admintracking") < 0)
                                    {
                                        UTILITY.AddSuppDefinitionPowerViewUpgrade(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xdoc, false, ref  retAdminTables, null, CurrentMode, "", CurrentSection, m_iClientId, configKeys, connectionStrings, iAdmintrackingTableType);
                                    }
                                    else if (sFormName.IndexOf("admintracking.xml") > -1)
                                    {
                                        UTILITY.AddSuppDefinitionPowerViewUpgrade(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xdoc, true, ref retAdminTables, null, CurrentMode, "", CurrentSection, m_iClientId, configKeys, connectionStrings, iAdmintrackingTableType);
                                        XslCompiledTransform XctModify = new XslCompiledTransform();
                                        RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                                        XsltSettings sets = new XsltSettings(true, true);
                                        var resolver = new XmlUrlResolver();
                                        string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\xmlTransform.xslt");
                                        XctModify.Load(sPath, sets, resolver);
                                        foreach (string[] arrItem in retAdminTables)
                                        {
                                            xUXdoc = new XmlDocument();
                                            xdocAdmin.LoadXml(xdoc.OuterXml);
                                            xUXdoc.LoadXml(row["UX_VIEW_XML"].ToString());
                                            sbSql.Remove(0, sbSql.Length);
                                            sbAdminTablesCount.Remove(0, sbAdminTablesCount.Length);
                                            ((XmlElement)xdocAdmin.GetElementsByTagName("form")[0]).SetAttribute("supp", arrItem[0].ToString());
                                            ((XmlNode)xdocAdmin.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = "admintracking|" + arrItem[0].ToString();
                                            UTILITY.AddSuppDefinitionPowerViewUpgrade(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xdocAdmin, false,  ref retAdminTables, null, CurrentMode, "", CurrentSection, m_iClientId, configKeys, connectionStrings, iAdmintrackingTableType);
                                            this.SetTopDownAndReadOnly(xdoc, out isTopDown, out isReadOnly);
                                            this.SetTopDownAndReadOnly(xUXdoc, out isTopDown, out isReadOnly);
                                            ((XmlElement)xUXdoc.GetElementsByTagName("form")[0]).SetAttribute("supp", arrItem[0].ToString());
                                            ((XmlNode)xUXdoc.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = String.Format("admintracking|{0}", arrItem[0].ToString());
                                            UTILITY.AddSuppDefinitionPowerViewUpgrade(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xUXdoc, false, ref retAdminTables, null, CurrentMode, "", CurrentSection, m_iClientId, configKeys, connectionStrings, iAdmintrackingTableType);
                                            XsltArgumentList xslArg = new XsltArgumentList();
                                            StringWriter sw = new StringWriter();
                                            
                                            MemoryStream objXmlStream = new MemoryStream();
                                            XmlWriter objXmlWriter = new XmlTextWriter(objXmlStream, System.Text.Encoding.UTF8);
                                            XctModify.Transform(xUXdoc, xslArg, sw);
                                            XmlDocument objUpdXml = new XmlDocument();
                                            objUpdXml.LoadXml(sw.ToString());
                                            pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, xdocAdmin, sFormName.Insert(sFormName.IndexOf('.'), arrItem[0].ToString()), out convertedAspx);
                                            cmd = oConn.CreateCommand();
                                            sbAdminTablesCount.AppendFormat("SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME = '{0}' AND DATA_SOURCE_ID = '{1}'", string.Format("admintracking|{0}.xml", arrItem[0]), m_sDSNId);
                                            cmd.CommandText = sbAdminTablesCount.ToString();
                                            iAdminTableRows = Convert.ToInt32(cmd.ExecuteScalar()); 
                                            if (iAdminTableRows <= 0)
                                            {
                                                cmd = oConn.CreateCommand();

                                                objParamXml = cmd.CreateParameter();
                                                objParamXml.Direction = ParameterDirection.Input;
                                                objParamXml.Value = xdocAdmin.OuterXml;
                                                objParamXml.ParameterName = "XML";
                                                objParamXml.SourceColumn = "VIEW_XML";

                                                objParam = cmd.CreateParameter();
                                                objParam.Direction = ParameterDirection.Input;
                                                objParam.Value = convertedAspx.ToString();
                                                objParam.ParameterName = "ASPX";
                                                objParam.SourceColumn = "PAGE_CONTENT";

                                                objParamCaption = cmd.CreateParameter();
                                                objParamCaption.Direction = ParameterDirection.Input;
                                                objParamCaption.Value = Convert.ToString(arrItem[1]);
                                                objParamCaption.ParameterName = "PRMCAPTION";
                                                objParamCaption.SourceColumn = "CAPTION";

                                                objParamUXXml = cmd.CreateParameter();
                                                objParamUXXml.Direction = ParameterDirection.Input;
                                                objParamUXXml.Value = objUpdXml.OuterXml;
                                                objParamUXXml.ParameterName = "UXVIEWXML";
                                                objParamUXXml.SourceColumn = "UX_VIEW_XML";

                                                cmd.Parameters.Add(objParamCaption);
                                                cmd.Parameters.Add(objParamXml);
                                                cmd.Parameters.Add(objParam);
                                                cmd.Parameters.Add(objParamUXXml);

                                                sSQLAdminTablesList = "INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,VIEW_XML,PAGE_CONTENT,PAGE_NAME,LAST_UPDATED,DATA_SOURCE_ID,UX_VIEW_XML) VALUES (" +
                                                                      "0" + ",'" + "admintracking|" + arrItem[0] + ".xml" +
                                                                      "'," + "1" + ",~PRMCAPTION~," +
                                                                      "~XML~,~ASPX~,'" + "admintracking" + arrItem[0] + ".aspx" + "','" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + m_sDSNId + "',~UXVIEWXML~)";
                                                cmd.CommandText = sSQLAdminTablesList;
                                                iUpdate = cmd.ExecuteNonQuery();
                                            }
                                            else
                                            {
                                                cmd = oConn.CreateCommand();
                                                objParamXml = cmd.CreateParameter();
                                                objParamXml.Direction = ParameterDirection.Input;
                                                objParamXml.Value = xdocAdmin.OuterXml;
                                                objParamXml.ParameterName = "XML";
                                                objParamXml.SourceColumn = "VIEW_XML";
                                                objParam = cmd.CreateParameter();
                                                objParam.Direction = ParameterDirection.Input;
                                                objParam.Value = convertedAspx.ToString();
                                                objParam.ParameterName = "ASPX";
                                                objParam.SourceColumn = "PAGE_CONTENT";

                                                objParamUXXml = cmd.CreateParameter();
                                                objParamUXXml.Direction = ParameterDirection.Input;
                                                objParamUXXml.Value = objUpdXml.OuterXml;
                                                objParamUXXml.ParameterName = "UXVIEWXML";
                                                objParamUXXml.SourceColumn = "UX_VIEW_XML";


                                                cmd.Parameters.Add(objParamXml);
                                                cmd.Parameters.Add(objParam);
                                                cmd.Parameters.Add(objParamUXXml);

                                                sPageName = sFormName.Replace("xml", "aspx");
                                                sbSql.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + "admintracking" + arrItem[0] + ".aspx" + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + "admintracking|" + arrItem[0] + ".xml" + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + m_sDSNId + "'");
                                                cmd.CommandText = sbSql.ToString();
                                                iUpdate = cmd.ExecuteNonQuery();
                                            }
                                        }
                                        continue;
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else if (!row["VIEW_ID"].ToString().Equals("0") && pIsPowerviewable)
                                {
                                    xUXdoc = new XmlDocument();
                                    xUXdoc.LoadXml(row["UX_VIEW_XML"].ToString());
                                    UTILITY.UpdateSuppDefinition(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xdoc, xUXdoc, CurrentMode, m_iClientId, configKeys);
                                    pvViewXml = xdoc.OuterXml;
                                    pvUXXml = xUXdoc.OuterXml;
                                    isPowerview = true;
                                }

                                this.SetTopDownAndReadOnly(xdoc, out isTopDown, out isReadOnly);

                                pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, xdoc, row["FORM_NAME"].ToString(), out convertedAspx);
                                if (isPowerview)
                                {
                                    cmd = oConn.CreateCommand();
                                    objParamXml = cmd.CreateParameter();
                                    objParamXml.Direction = ParameterDirection.Input;
                                    objParamXml.Value = pvViewXml;
                                    objParamXml.ParameterName = "XML";
                                    objParamXml.SourceColumn = "VIEW_XML";

                                    objParam = cmd.CreateParameter();
                                    objParam.Direction = ParameterDirection.Input;
                                    objParam.Value = convertedAspx.ToString();
                                    objParam.ParameterName = "ASPX";
                                    objParam.SourceColumn = "PAGE_CONTENT";

                                    objParamUXXml = cmd.CreateParameter();
                                    objParamUXXml.Direction = ParameterDirection.Input;
                                    objParamUXXml.Value = pvUXXml;
                                    objParamUXXml.ParameterName = "UXVIEWXML";
                                    objParamUXXml.SourceColumn = "UX_VIEW_XML";

                                    cmd.Parameters.Add(objParamXml);
                                    cmd.Parameters.Add(objParam);
                                    cmd.Parameters.Add(objParamUXXml);

                                    sPageName = sFormName.Replace("xml", "aspx");
                                    sbSql.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + sPageName.Replace("|", "") + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + row["FORM_NAME"].ToString() + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + m_sDSNId + "'");
                                    cmd.CommandText = sbSql.ToString();
                                    iUpdate = cmd.ExecuteNonQuery();
                                }
                                else
                                {
                                    cmd = oConn.CreateCommand();
                                    objParam = cmd.CreateParameter();
                                    objParam.Direction = ParameterDirection.Input;
                                    objParam.Value = convertedAspx.ToString();
                                    objParam.ParameterName = "ASPX";
                                    objParam.SourceColumn = "PAGE_CONTENT";
                                    cmd.Parameters.Add(objParam);

                                    sPageName = row["FORM_NAME"].ToString().Replace("xml", "aspx");
                                    sbSql.Append("UPDATE NET_VIEW_FORMS SET PAGE_CONTENT = ~ASPX~,PAGE_NAME = '" + sPageName.Replace("|", "") + "',LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "' WHERE FORM_NAME = '" + row["FORM_NAME"].ToString() + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + m_sDSNId + "'");
                                    cmd.CommandText = sbSql.ToString();
                                    iUpdate = cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        i++;
                    }
                }
                else
                {
                    bSuccess = false;
                    return bSuccess;
                }

                bSuccess = true;
                return bSuccess;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpgradeXmlToAspx.Error", m_iClientId), ex);
            }
            finally
            {
                oConn.Close();
                cmd = null;
                if (oConn != null)
                    oConn.Dispose();
                if (ds != null)
                    ds.Dispose();

            }
        }

        /// <summary>
        /// Check form is readonly and is Top Down.
        /// </summary>
        /// <param name="xdoc">Xml Form Document.</param>
        /// <param name="isTopDown">Is Top Down.</param>
        /// <param name="isReadOnly">Is Read Only.</param>
        private void SetTopDownAndReadOnly(XmlDocument xdoc, out bool isTopDown, out bool isReadOnly)
        {
            isTopDown = default(bool);
            isReadOnly = default(bool);
            XmlElement objForm = default(XmlElement);

            if (xdoc.GetElementsByTagName("form").Count > 0)
            {
                objForm = (XmlElement)xdoc.GetElementsByTagName("form").Item(0);
                if (!object.ReferenceEquals(objForm, null))
                {
                    if (objForm.HasAttribute("LayOut"))
                    {
                        isTopDown = !objForm.GetAttribute("LayOut").Equals("0");
                    }
                    if (objForm.HasAttribute("readonly") && !object.ReferenceEquals(objForm.Attributes["readonly"], null) && Conversion.ConvertStrToBool(objForm.Attributes["readonly"].Value))
                    {
                            isReadOnly = !objForm.GetAttribute("readonly").Equals("0");
                    }
                }
            }
        }

        /// <summary>
        /// Function upgrades/inserts aspx of specified form in JURIS_VIEWS table
        /// </summary>
        /// <param name="sStateSuppName">The state name for which the upgrade needs to be run</param>
        /// <returns>It returns whether the conversion was successful</returns>
        public bool UpgradeXmlToAspxJuris(string sStateSuppName)
        {
            XmlDocument xdoc = new XmlDocument();
            XmlDocument xdocAdmin = new XmlDocument();
            StringBuilder convertedAspx;
            int iUpdate = 0;
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbConnection oConn = null;
            StringBuilder sbSql = new StringBuilder("");
            StringBuilder sbSelectSql = new StringBuilder("");
            StringBuilder sbAdminTablesCount = new StringBuilder("");
            string sSQLAdminTablesList = string.Empty;
            DataSet ds = null;
            ArrayList retAdminTables = new ArrayList();
            bool bSuccess = false;
            string sFormName = "";
            XmlDocument objJuris = null;
            XmlNodeList objJurisData = null;
            XmlDocument objIndividualStateData = null;
            int iStateId = 0;
            object objDataSourceDB = null;
            StringBuilder sResponse = new StringBuilder();
            PowerViewMode CurrentMode = PowerViewMode.JURIS;
            UpgradeSection CurrentSection = UpgradeSection.ONLYJURIS;

            try
            {
                oConn = DbFactory.GetDbConnection(m_netViewFormsConnString); ;
                PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(m_iClientId, configKeys, connectionStrings);
                oConn.Open();
                objJuris = new XmlDocument();
                UTILITY.AddSuppDefinitionPowerViewUpgrade(m_sUserId, m_sPassword, m_netViewFormsConnString, m_sDSNName, xdoc, false, ref  retAdminTables, objJuris, CurrentMode, sStateSuppName,CurrentSection,m_iClientId, configKeys, connectionStrings);
                objJurisData = objJuris.SelectNodes("/JurisData/*");

                foreach (XmlNode objJurisNode in objJurisData)
                {
                    sbSql.Remove(0, sbSql.Length);

                    iStateId = Int32.Parse(objJurisNode.Attributes["StateId"].Value);
                    objIndividualStateData = new XmlDocument();
                    objIndividualStateData.LoadXml(objJurisNode.OuterXml);

                    pvUpgrade.UpgradeXmlTagToAspxFormJuris(false, false, objIndividualStateData, sFormName, out convertedAspx);

                    sResponse.Append("<%@ Import Namespace=\"System.Data\" %> <%@ Import Namespace=\"System.Xml\" %> <%@ Register Assembly=\"AjaxControlToolkit\" Namespace=\"AjaxControlToolkit\" TagPrefix=\"cc1\" %>");
                    sResponse.Append("<%@ Register Src=\"~/UI/Shared/Controls/CodeLookUp.ascx\" TagName=\"CodeLookUp\" TagPrefix=\"uc\" %>");
                    sResponse.Append("<%@ Register Src=\"~/UI/Shared/Controls/UserControlDataGrid.ascx\" TagName=\"UserControlDataGrid\" TagPrefix=\"dg\" %>");
                    sResponse.Append("<%@ Register Src=\"~/UI/Shared/Controls/MultiCodeLookup.ascx\" TagName=\"MultiCode\" TagPrefix=\"uc\" %>");
                    sResponse.Append("<%@ Register Src=\"~/UI/Shared/Controls/PleaseWaitDialog.ascx\" TagName=\"PleaseWaitDialog\"   TagPrefix=\"uc\" %>");
                    sResponse.Append("<%@ Register Assembly=\"MultiCurrencyCustomControl\" Namespace=\"MultiCurrencyCustomControl\" TagPrefix=\"mc\" %>");
                    sResponse.Append(convertedAspx.ToString());

                    sbSql.Append("SELECT DATA_SOURCE_ID FROM JURIS_VIEWS WHERE DATA_SOURCE_ID = " + m_sDSNId + " AND STATE_ID = " + iStateId.ToString());
                    cmd = oConn.CreateCommand();
                    cmd.CommandText = sbSql.ToString();
                    objDataSourceDB = cmd.ExecuteScalar();
                    cmd = oConn.CreateCommand();
                    objParam = cmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = sResponse.ToString();
                    objParam.ParameterName = "ASPX";
                    objParam.SourceColumn = "PAGE_CONTENT";
                    cmd.Parameters.Add(objParam);
                    sbSql.Remove(0, sbSql.Length);
                    if (objDataSourceDB == null)
                    {
                        sbSql.Append("INSERT INTO JURIS_VIEWS(DATA_SOURCE_ID, STATE_ID, LAST_UPDATED, PAGE_CONTENT) VALUES(" + m_sDSNId + "," + iStateId.ToString() + ",'" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "', ~ASPX~ )");
                    }
                    else
                    {
                        sbSql.Append("UPDATE JURIS_VIEWS SET LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "', PAGE_CONTENT=~ASPX~ WHERE DATA_SOURCE_ID = " + m_sDSNId + "AND STATE_ID = " + iStateId.ToString());
                    }

                    convertedAspx.Remove(0, convertedAspx.Length);
                    sResponse.Remove(0, convertedAspx.Length);
                    cmd.CommandText = sbSql.ToString();
                    iUpdate = cmd.ExecuteNonQuery();
                }
                bSuccess = true;
                return bSuccess;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpgradeXmlToAspx.Error", m_iClientId), ex);
            }
            finally
            {
                oConn.Close();
                cmd = null;
                if (oConn != null)
                    oConn.Dispose();
                if (ds != null)
                    ds.Dispose();

            }
        }



        /// <summary>
        /// Creates a Field in the Database Table
        /// </summary>
        /// <param name="p_iFieldId">Field Id</param>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="p_sSysFieldName">System Field Name</param>
        /// <param name="p_sUserFieldName">User Field Name</param>
        /// <param name="p_iFieldType">Field Type</param>
        /// <param name="p_iFieldSize">Field Size</param>
        /// <param name="p_iReqd">Required Flag</param>
        /// <param name="p_iIsPatterned">Patterned</param>
        /// <param name="p_iLkp">Lookup Flag</param>
        /// <param name="p_iCodFilId">Code Field Id</param>
        /// <param name="p_iIsReq">Required</param>
        /// <param name="p_iGrpAss">Asso Flag</param>
        /// <param name="p_iLob_HC">Hide in HC Flag</param>
        /// <param name="p_sGrpAssoArr">Asso Data</param>       
        private bool CreateField(int p_iFieldId, string p_sSysTableName, string p_sSysFieldName, string p_sUserFieldName,
           int p_iFieldType, int p_iFieldSize, int p_iReqd, int p_iIsPatterned, int p_iLkp,
           int p_iCodFilId, int p_iGrpAss, string p_sGrpAssoArr, int p_iNetVisible, int p_iDelete,
           string p_sGrpAssoField, string p_sPattern, int p_iHelpId, string sColumns, int iColumnNumber, int LOB, int p_iLob_WC, int p_iLob_GC, int p_iLob_VA, int p_iLob_NOC, int p_iLob_PC, bool isAdmin, int p_iFASreportable, int p_iMultiSelect, int p_iUserGroups, int p_ihtmltextConfig, int p_iLob_HC, string p_sDttmLastUpd, int p_iSearchable,int p_iCurrencyType,		   
            string p_sAdminTrackTableName, string p_sAdminTrackDisplayFld)
        {
            string[] arrId;
            string sFieldName = "";
            string sSQL = "";
            string sSQLSrch = "";  
            string sSQLDisp = "";   
            int iFieldSize = 0;
            int iHelpId = 0;
            int iFieldId = 0;
            bool bPrevDeletedStatus = false; 
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            LocalCache objCache = null;
            DbReader objreader = null;   
            int iWebLinkRowId = 0; 
            bool rColumn = true;
            
            try
            {

                objCon = DbFactory.GetDbConnection(ConnectString);
                objCon.Open();
                objCmd = objCon.CreateCommand();
                objTrans = objCon.BeginTransaction();
                objCmd.Transaction = objTrans;
                objCache = new LocalCache(ConnectString, m_iClientId, configKeys, connectionStrings);
                if (p_iFieldId == 0)
                {
                    sFieldName = ExtendFieldName(p_sSysFieldName, p_iFieldType);
                    string sQuery = "SELECT SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + p_sSysTableName + "'";
                    sQuery = sQuery + " AND SYS_FIELD_NAME = '" + sFieldName + "'";
                    objCmd.CommandText = sQuery;
                    objreader = DbFactory.GetDbReader(ConnectString, sQuery);
                    if (objreader.Read())
                    {
                        return false;
                    }
                }
                else 
                {
                    string sQuery = "SELECT DTTM_RCD_LAST_UPD FROM SUPP_DICTIONARY WHERE FIELD_ID = " + p_iFieldId;
                    objreader = DbFactory.GetDbReader(ConnectString, sQuery);
                    while(objreader.Read())
                    {
                        if (string.Compare(p_sDttmLastUpd, objreader.GetValue("DTTM_RCD_LAST_UPD").ToString()) != 0)
                        {
                            throw new RMAppException(String.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.RecordAlreadyChanged", m_iClientId), p_sUserFieldName));
                        }
                    }
                }
                if (p_iFieldId == 0)
                {
                    sFieldName = ExtendFieldName(p_sSysFieldName, p_iFieldType);
                    switch (p_iFieldType)
                    {
                        case 0:
                            iFieldSize = p_iFieldSize;
                            break;
                        case 3:
                            iFieldSize = 8;
                            break;
                        case 4:
                            iFieldSize = 6;
                            break;
                        case 10:
                        case 12:
                        case 18:
                        case 19:
                            iFieldSize = 25;
                            break;
                        case 13:
                            iFieldSize = 20;
                            break;
                        case 15:
                            p_iCodFilId = objCache.GetTableId("STATES");
                            break;
                        case 23:
                            iWebLinkRowId = p_iCodFilId;
                            p_iCodFilId = 0;
                            break;

                        case 38:
                            iFieldSize = 100;
                            break;
                        case 39:
                            iFieldSize = 50;
                            break;
                        default:
                            iFieldSize = 0;
                            break;
                    }

                    if ((p_iFieldType < 14 || p_iFieldType > 17) && p_iFieldType != 22)
                    {
                        if (p_iFieldType != 26)
                        {
                            if (p_iFieldType == 6 || p_iFieldType == 31)
                            {
                                switch (objCon.DatabaseType)
                                {
                                    case eDatabaseType.DBMS_IS_ACCESS:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD COLUMN " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " DEFAULT 0";
                                        break;
                                    case eDatabaseType.DBMS_IS_INFORMIX:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD ( " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " DEFAULT 0)";
                                        break;
                                    case eDatabaseType.DBMS_IS_SQLSRVR:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " DEFAULT 0 WITH VALUES NULL";
                                        break;
                                    case eDatabaseType.DBMS_IS_SYBASE:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " DEFAULT 0";
                                        break;
                                    case eDatabaseType.DBMS_IS_ORACLE:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD (" +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " DEFAULT 0 NULL)";
                                        break;
                                    case eDatabaseType.DBMS_IS_DB2:
                                        sSQL = "CREATE TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " WITH DEFAULT 0";
                                        break;
                                }
                            }
                            else
                            {

                                switch (objCon.DatabaseType)
                                {
                                    case eDatabaseType.DBMS_IS_ACCESS:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD COLUMN " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize);
                                        break;
                                    case eDatabaseType.DBMS_IS_INFORMIX:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD ( " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + ")";
                                        break;
                                    case eDatabaseType.DBMS_IS_SQLSRVR:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " NULL";
                                        break;
                                    case eDatabaseType.DBMS_IS_SYBASE:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " NULL";
                                        break;
                                    case eDatabaseType.DBMS_IS_ORACLE:
                                        sSQL = "ALTER TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD (" +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize) + " NULL)";
                                        break;
                                    case eDatabaseType.DBMS_IS_DB2:
                                        sSQL = "CREATE TABLE " + p_sSysTableName.ToUpper().Trim() + " ADD " +
                                            sFieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, p_iFieldType, iFieldSize);
                                        break;
                                }
                            }
                            objCmd.CommandText = sSQL;
                            objCmd.ExecuteNonQuery();
                        }
                    }


                    iFieldId = Claims.Common.Utilities.GetNextUID(ConnectString, "SUPP_DICTIONARY", m_iClientId);

                    iHelpId = Claims.Common.Utilities.GetNextUID(ConnectString, "HELP_DEF", m_iClientId);

                    sSQL = "INSERT INTO SUPP_DICTIONARY(FIELD_ID,SEQ_NUM,SUPP_TABLE_NAME,USER_PROMPT,SYS_FIELD_NAME," +
                   "DELETE_FLAG,FIELD_TYPE,FIELD_SIZE,REQUIRED_FLAG,IS_PATTERNED,LOOKUP_FLAG," +
                   "CODE_FILE_ID,HELP_CONTEXT_ID,GRP_ASSOC_FLAG,NETVISIBLE_FLAG,ASSOC_FIELD,PATTERN,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,LINE_OF_BUSINESS," +
                   "HIDE_LOB_GC_FLAG,HIDE_LOB_WC_FLAG,HIDE_LOB_VA_FLAG,HIDE_LOB_NO_FLAG,HIDE_LOB_PC_FLAG,FAS_REPORTABLE,MULTISELECT,HTMLTXTCNFG,HIDE_LOB_HC_FLAG,WEB_LINK_ID,IS_SEARCHABLE,CURRENCY_CODE,ADMIN_TRACK_TABLE_NAME,ADMIN_TRACK_DISPLAY_FLD)" +
                   "VALUES ( " + iFieldId + "," + iFieldId + ",'" + p_sSysTableName.ToUpper().Trim() + "','" +
                   p_sUserFieldName + "','" + sFieldName + "',0," + p_iFieldType + "," +
                   iFieldSize + "," + p_iReqd + "," + p_iIsPatterned + "," +
                   p_iLkp + "," + p_iCodFilId + "," + iHelpId + "," + p_iGrpAss + "," + p_iNetVisible + ",'" +
                   p_sGrpAssoField + "','" + p_sPattern + "','" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",'" + LOB.ToString() + "'," + p_iLob_GC + "," + p_iLob_WC + "," +
                   p_iLob_VA + "," + p_iLob_NOC + "," + p_iLob_PC + "," + p_iFASreportable + "," + p_iMultiSelect + "," + p_ihtmltextConfig + "," + p_iLob_HC + "," + iWebLinkRowId + "," + p_iSearchable + "," + p_iCurrencyType +
                   ",'" + p_sAdminTrackTableName + "', '" + p_sAdminTrackDisplayFld + "')";

                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();

                    if (p_iFieldType == 22)
                    {
                        sSQLSrch = "INSERT INTO SUPP_USERGROUP_DICT(FIELD_ID,USER_GROUP_IND)"
                           + "VALUES ( " + iFieldId + ", " + p_iUserGroups + ")";


                        objCmd.CommandText = sSQLSrch;
                        objCmd.ExecuteNonQuery();
                    }
                    sSQLDisp = "SELECT DISPLAY_CAT FROM SEARCH_DICTIONARY WHERE DISPLAY_CAT='OSHA Supplemental' ";

                    objCmd.CommandText = sSQLDisp;
                    objreader = DbFactory.GetDbReader(m_sConnStr, sSQLDisp);



                    if (!objreader.Read())
                    {
                        if (p_iFieldType == 6 && p_sSysTableName == "EVENT_X_OSHA_SUPP")
                        {

                            sSQLSrch = "INSERT INTO SEARCH_DICTIONARY(FIELD_ID,CAT_ID,FIELD_NAME,FIELD_DESC,FIELD_TABLE,DISPLAY_CAT,CODE_TABLE,FIELD_TYPE)"
                            + "VALUES ( '" + iFieldId + "',1,'" + sFieldName + "','" + p_sUserFieldName + "','"
                            + p_sSysTableName.ToUpper().Trim() + "','OSHA Supplemental', 'YES_NO',3)";


                            objCmd.CommandText = sSQLSrch;
                            objCmd.ExecuteNonQuery();
                        }


                    }
                }
                else
                {
                    
                    if (p_iDelete == 0)
                    {
                        sSQL = "SELECT DELETE_FLAG FROM SUPP_DICTIONARY WHERE FIELD_ID=" + p_iFieldId;
                        objCmd.CommandText = sSQL;
                        bPrevDeletedStatus = Convert.ToBoolean(objCmd.ExecuteScalar());
                    }

                    if (p_iFieldType == 23)
                    {
                        iWebLinkRowId = p_iCodFilId;
                        p_iCodFilId = 0;
                    }
                    iFieldId = p_iFieldId;
                    iHelpId = p_iHelpId;
                    sSQL = "UPDATE SUPP_DICTIONARY SET USER_PROMPT='" + p_sUserFieldName + "',DELETE_FLAG=" + p_iDelete +
                      ",REQUIRED_FLAG=" + p_iReqd + ",FAS_REPORTABLE=" + p_iFASreportable + ",IS_PATTERNED=" + p_iIsPatterned + ", LOOKUP_FLAG=" + p_iLkp +
                      ",CODE_FILE_ID=" + p_iCodFilId + ",HELP_CONTEXT_ID=" + iHelpId + ",GRP_ASSOC_FLAG=" + p_iGrpAss + ", HTMLTXTCNFG=" + p_ihtmltextConfig +
                      ",NETVISIBLE_FLAG=" + p_iNetVisible + ",ASSOC_FIELD='" + p_sGrpAssoField +
                      "',PATTERN='" + p_sPattern + "',UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" +
                      Conversion.ToDbDateTime(DateTime.Now) + " ,LINE_OF_BUSINESS = '" + LOB.ToString() + "' ,CURRENCY_CODE =" + p_iCurrencyType + ",HIDE_LOB_GC_FLAG=" + p_iLob_GC + ",HIDE_LOB_WC_FLAG=" + p_iLob_WC + ",HIDE_LOB_VA_FLAG=" + p_iLob_VA + ",HIDE_LOB_NO_FLAG=" + p_iLob_NOC + ",HIDE_LOB_PC_FLAG=" + p_iLob_PC + ",HIDE_LOB_HC_FLAG=" + p_iLob_HC + ",WEB_LINK_ID=" + iWebLinkRowId + ",IS_SEARCHABLE=" + p_iSearchable
                      + ", ADMIN_TRACK_DISPLAY_FLD='" + p_sAdminTrackDisplayFld + "'" +
                      " WHERE FIELD_ID=" + p_iFieldId; 
                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();

                    sSQLSrch = "UPDATE SEARCH_DICTIONARY SET FIELD_DESC='" + p_sUserFieldName + "' WHERE FIELD_ID=" + p_iFieldId;

                    objCmd.CommandText = sSQLSrch;
                    objCmd.ExecuteNonQuery();

                }        
                
                sSQL = "DELETE FROM SUPP_ASSOC WHERE FIELD_ID=" + iFieldId;
                objCmd.CommandText = sSQL;
                objCmd.ExecuteNonQuery();

                arrId = p_sGrpAssoArr.Split(' ');
                for (int iCtr = 0; iCtr < arrId.Length; iCtr++)
                {
                    if (arrId[iCtr] != "")
                    {
                        sSQL = "INSERT INTO SUPP_ASSOC(FIELD_ID,ASSOC_CODE_ID,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES (" + iFieldId + "," + arrId[iCtr] + ",'" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                        objCmd.CommandText = sSQL;
                        objCmd.ExecuteNonQuery();
                    }
                }

                objCmd.Transaction.Commit();

                if (!isAdmin)
                {
                    UpdateHistoryTrackingMetaData(p_iFieldId, p_sSysTableName.ToUpper().Trim(), p_sUserFieldName, p_iFieldId == 0 ? sFieldName : p_sSysFieldName, p_iFieldType, p_iFieldId == 0 ? iFieldSize : p_iFieldSize, p_iDelete, bPrevDeletedStatus, p_iCodFilId);
                }
                
                if (iColumnNumber != 0 && sColumns != "")
                    rColumn = UpdateGrid(iColumnNumber, sColumns, p_sSysTableName, sFieldName, p_iFieldId, p_iFieldType);

                //Claims.DataModel.SupplementalObject.ClearTableDefinitionCache(); // ---->NET Core Implemeantaion
            }

            catch (DataException p_objEx)
            {
               
                throw p_objEx;
            }
            catch (RMAppException p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCmd = null;
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                if (objCache != null)
                    objCache.Dispose();
                if (objTrans != null)
                    objTrans.Dispose();
                if (objreader != null)       
                    objreader.Dispose();
                
            }
            return true;
        }

    
        /// <summary>
        /// Getting Database DataType on basis of RM FieldType
        /// </summary>
        /// <param name="p_iFieldType"></param>
        /// <param name="p_iFieldSize"></param>
        /// <param name="p_sDBType"></param>
        /// <param name="p_iColumnSize"></param>
        /// <param name="p_iNumericPrecision"></param>
        /// <param name="p_iNumericScale"></param>
       private void GetDbDataTypeAndSize(int p_iFieldType,int p_iFieldSize,ref string p_sDBType,ref int p_iColumnSize,ref int p_iNumericPrecision,ref int p_iNumericScale)
        {

            DbConnection objConn = null;
            objConn = DbFactory.GetDbConnection(m_sConnStr);

            p_sDBType = string.Empty;
            p_iColumnSize = 0;
            p_iNumericPrecision = 0;
            p_iNumericScale = 0;

            switch(p_iFieldType)
               {
                   case 0:
                   case 3:
                   case 4:
                   case 10:
                   case 12:
                   case 13:
                       if(objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                       {
                           p_sDBType = "VARCHAR2";
                       }
                       else
                       {
                           p_sDBType = "VARCHAR";
                       }
                       p_iColumnSize = p_iFieldSize;
                       break ;
                   case 1:
                   case 2:
                       if(objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                       {
                           p_sDBType = "NUMBER";
                           p_iNumericPrecision = 0;  
                       }
                       else
                       {
                           p_sDBType = "FLOAT";
                           p_iNumericPrecision = 53;
                       }
                       p_iNumericScale = 0;
                       break;
                   case 6:
                   case 7:
                   case 8:
                   case 9:
                   case 14:
                   case 15:
                   case 16:
                       if (objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                       {
                           p_sDBType = "NUMBER";
                       }
                       else
                       {
                           p_sDBType = "INT";
                       }
                       p_iNumericPrecision = 10;
                       p_iNumericScale = 0;
                       break;               
                case 22:
                case 31:
                       switch (objConn.DatabaseType)
                       {
                           case eDatabaseType.DBMS_IS_SQLSRVR:
                               p_sDBType = "INT";
                            break;
                           case eDatabaseType.DBMS_IS_ORACLE:
                               p_sDBType = "NUMBER";
                               break;
                       }
                       p_iNumericPrecision = 10;
                       p_iNumericScale = 0;
                       break;
                case 23:
                       switch (objConn.DatabaseType)
                       {
                           case eDatabaseType.DBMS_IS_SQLSRVR:
                               p_sDBType = "VARCHAR(MAX)";
                               break;
                           case eDatabaseType.DBMS_IS_ORACLE:
                               p_sDBType = "CLOB";
                               break;
                       }
                       break;
                
                case 5:
                case 25:
                case 11:
                case 34:
                       switch (objConn.DatabaseType)
                       {
                           case eDatabaseType.DBMS_IS_SQLSRVR:
                               p_sDBType = "TEXT";
                               break;
                           case eDatabaseType.DBMS_IS_ORACLE:
                               p_sDBType = "CLOB";
                               break;
                       }
                       break;
               }
            
        }

        /// <summary>
        /// In case History Tracking is ON,then on creation or updation of Supplemental Field,
        /// an entry should be created or updated in HIST_TRACK_DICTIONARY. 
        /// </summary>
        /// <param name="p_iFieldId"></param>
        /// <param name="p_sSysTableName"></param>
        /// <param name="p_sUserFieldName"></param>
        /// <param name="p_sFieldName"></param>
        /// <param name="p_iFieldType"></param>
        /// <param name="p_iFieldSize"></param>
        /// <param name="p_iDelete"></param>
        /// <param name="bPrevDeleted"></param>
        /// <param name="p_iRelatedTableId"></param>
        private void UpdateHistoryTrackingMetaData(int p_iFieldId, string p_sSysTableName, string p_sUserFieldName, string p_sFieldName, int p_iFieldType, int p_iFieldSize, int p_iDelete, bool bPrevDeleted,int p_iRelatedTableId)
       {
           DbConnection objConn = null;
           string sSql = string.Empty;
           SysSettings objSysSettings = null;           
           
           int iTableId = 0;
           int iColumnId=0;
           string sDBDataType=string.Empty ;                          
           string sRelatedTableName = "";
           int iColumnSize=0 ;
           int iNumericPrecision = 0;
           int iNumericScale = 0;           
           
           try
           {             
               objSysSettings = new SysSettings(ConnectString,m_iClientId, configKeys, connectionStrings);
               objConn = DbFactory.GetDbConnection(m_sConnStr);

               //Memo and FreeText types will not be supported by History Tracking Feature
               if (p_iFieldType == 5 || p_iFieldType == 11 || p_iFieldType == 17)
                   return;                        

               objConn.Open();

               //Getting Table Id FROM HIST_TRACK_TABLES
               sSql =string.Format("SELECT TABLE_ID FROM HIST_TRACK_TABLES WHERE TABLE_NAME = {0}", Claims.Common.Utilities.FormatSqlFieldValue(p_sSysTableName));
               iTableId = Convert.ToInt32(objConn.ExecuteScalar(sSql));              

               //Getting related Table name in case of code/entity/state fields
               switch (p_iFieldType)
               {
                   case 6:
                   case 8:
                   case 9:
                   case 14:
                   case 15:
                   case 16:
                       sSql = string.Format("SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", p_iRelatedTableId);
                       sRelatedTableName = Convert.ToString(objConn.ExecuteScalar(sSql));                   
                       break;
                   default:                       
                       break;
               }
               p_sFieldName = p_sFieldName.ToUpper();

               if (p_iFieldId == 0) //New Supplemental Field
               {
                  //Getting Database DataType on basis of RMX Field Type
                   GetDbDataTypeAndSize(p_iFieldType,p_iFieldSize,ref sDBDataType,ref iColumnSize,ref iNumericPrecision,ref iNumericScale) ;     

                   //Inserting the record in HIST_TRACK_DICTIONARY
                   if (objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                   {
                       sSql = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                              COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                              (HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})", 
                                              Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName), Claims.Common.Utilities.FormatSqlFieldValue(p_sUserFieldName), 
                                              iTableId, Claims.Common.Utilities.FormatSqlFieldValue(sDBDataType), iColumnSize, iNumericPrecision,
                                              iNumericScale, p_iFieldType, Claims.Common.Utilities.FormatSqlFieldValue(sRelatedTableName));
                   }
                   else
                   {
                       sSql = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,COLUMN_SIZE,
                                               NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                               ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName),
                                               Claims.Common.Utilities.FormatSqlFieldValue(p_sUserFieldName), iTableId, 
                                               Claims.Common.Utilities.FormatSqlFieldValue(sDBDataType), iColumnSize, iNumericPrecision, 
                                               iNumericScale, p_iFieldType, Claims.Common.Utilities.FormatSqlFieldValue(sRelatedTableName)); 
                   }                 
                  
                   objConn.ExecuteNonQuery(sSql);                  
                   
                   if (objSysSettings.HistTrackEnable)
                   {
                       ModifyAuditTable(iTableId, p_sSysTableName , p_sFieldName,p_iFieldType,p_iFieldSize);
                   }
               }
               else
               {
                   //In case of updating an existing Supplemental Field,there are three cases
                   //1.When User is simply updating the user friendly name/Code Table Name
                   //2.When user id unchecking the deleted flag
                   //3.When user is deleting the field
                                      
                   if (p_iDelete == 0)
                   {//User has only changed the user prompt name
                       if (bPrevDeleted == false)
                       {
                           //In case User is simply updating the user friendly name/Code Table Name
                           sSql = string.Format(@"UPDATE HIST_TRACK_DICTIONARY SET USER_PROMPT = {0},SYSTEM_TABLE_NAME={1}
                                                WHERE COLUMN_NAME ={2} AND TABLE_ID = {3}", Claims.Common.Utilities.FormatSqlFieldValue(p_sUserFieldName),
                                                Claims.Common.Utilities.FormatSqlFieldValue(sRelatedTableName),
                                                Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName), iTableId);
                           objConn.ExecuteNonQuery(sSql);                          
                       }
                       else
                       {//User has unchecked the Deleted Flag.In this case,we have to insert entry in hist_track_dictionary
                           GetDbDataTypeAndSize(p_iFieldType, p_iFieldSize, ref sDBDataType, ref iColumnSize, ref iNumericPrecision, ref iNumericScale);                           
                           //Inserting the record in HIST_TRACK_DICTIONARY
                           if (objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                           {
                               sSql = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,
                                                    DATATYPE,COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME)
                                                    VALUES(HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})",
                                                    Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName), Claims.Common.Utilities.FormatSqlFieldValue(p_sUserFieldName),
                                                    iTableId, Claims.Common.Utilities.FormatSqlFieldValue(sDBDataType), iColumnSize, iNumericPrecision,
                                                    iNumericScale, p_iFieldType, Claims.Common.Utilities.FormatSqlFieldValue(sRelatedTableName));
                           }
                           else
                           {
                               sSql = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                                    COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                                    ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName), 
                                                    Claims.Common.Utilities.FormatSqlFieldValue(p_sUserFieldName), iTableId, 
                                                    Claims.Common.Utilities.FormatSqlFieldValue(sDBDataType), iColumnSize, iNumericPrecision, 
                                                    iNumericScale, p_iFieldType, Claims.Common.Utilities.FormatSqlFieldValue(sRelatedTableName));
                           } 
                           objConn.ExecuteNonQuery(sSql);
                           

                           //Altering Audit table in case this field is not the part of corresponding AUDIT TABLE
                           if (objSysSettings.HistTrackEnable)
                           {
                               ModifyAuditTable(iTableId, p_sSysTableName, p_sFieldName, p_iFieldType, p_iFieldSize);
                           }
                       }                      
                   }
                   else
                   { //User has deleted that field

                       //Getting Column Id from HIST_TRACK_DICTIONARY
                       sSql = string.Format(@"SELECT COLUMN_ID FROM HIST_TRACK_DICTIONARY WHERE COLUMN_NAME ={0} AND TABLE_ID = {1}",
                                              Claims.Common.Utilities.FormatSqlFieldValue(p_sFieldName), iTableId);
                       iColumnId = Convert.ToInt32(objConn.ExecuteScalar(sSql));                      

                       //Deleting from HIST_TRACK_DICTIONARY and HIST_TRACK_COLUMNS                      

                       sSql = string.Format("DELETE FROM HIST_TRACK_COLUMNS WHERE COLUMN_ID ={0}", iColumnId);
                       bool bSelected = Convert.ToBoolean(objConn.ExecuteNonQuery(sSql));

                       sSql = string.Format("DELETE FROM HIST_TRACK_DICTIONARY WHERE COLUMN_ID ={0}", iColumnId);
                       objConn.ExecuteNonQuery(sSql);
                       

                       //If Tracking was ON on that column,then UPDATED_FLAG of HIST_TRACK_TABLES needs to be set
                       if (bSelected)
                       {
                           sSql = string.Format(@"UPDATE HIST_TRACK_TABLES SET UPDATED_FLAG=-1,UPDATED_BY_USER='{1}',
                                                DTTM_RCD_LAST_UPD='{2}' WHERE TABLE_ID = {0} AND ENABLED_FLAG = -1", 
                                                iTableId, m_sUserName, System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                           objConn.ExecuteNonQuery(sSql);                           
                       }
                   }
               }
               objConn.Close();
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("TableManager.UpdateHistoryTrackingMetaData.Error", m_iClientId), p_objEx);
           }
           finally
           {
               if (objConn != null)
               {
                   objConn.Dispose();
                   objConn = null;
               }
               objSysSettings = null; 
           }
       }

        /// <summary>
        /// In case History Tracking is ON and audit table for that table has already been created then
        /// an additional column needs to be added
        /// </summary>
        /// <param name="p_iTableId"></param>
        /// <param name="p_sTableName"></param>
        /// <param name="p_sFieldName"></param>
        /// <param name="p_iFieldType"></param>
        /// <param name="p_iFieldSize"></param>
       private void ModifyAuditTable(int p_iTableId, string p_sTableName, string p_sFieldName, int p_iFieldType, int p_iFieldSize)
       {
           string sSql = string.Empty;      
           bool bCreatedAuditTable = false;           
           string sHistTrackConnStr = string.Empty;
           int iDatabaseId = 0;
           DataSet objDS = null;
           StringBuilder sbSql = null;
           try
           {
               sSql= string.Format("SELECT CREATED_TABLE_FLAG FROM HIST_TRACK_TABLES WHERE TABLE_ID = {0}", p_iTableId);
               using (DbConnection objRMConn = DbFactory.GetDbConnection(ConnectString))
               {
                   objRMConn.Open();
                   bCreatedAuditTable = Convert.ToBoolean(objRMConn.ExecuteScalar(sSql));
                   if (bCreatedAuditTable)
                   {                       
                       if (objRMConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                       {
                           sSql = string.Format("SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='{0}'", objRMConn.Database);
                       }
                       else
                       {
                           sSql = string.Format("SELECT USER_ID FROM USER_USERS");
                       }
                       iDatabaseId = Convert.ToInt32(objRMConn.ExecuteScalar(sSql));
                   }
                   objRMConn.Close();
               }               

               if (bCreatedAuditTable)
               {
                   sHistTrackConnStr = connectionStrings.HistoryDataSource;
                   using (DbConnection objAuditConn = DbFactory.GetDbConnection(sHistTrackConnStr))
                   {
                       objAuditConn.Open();
                       sSql= string.Format("SELECT * FROM {0}_HIST_{1} WHERE 0 = 1", p_sTableName, iDatabaseId);
                       objDS = DbFactory.GetDataSet(sHistTrackConnStr, sSql, m_iClientId);                                             

                       if (!objDS.Tables[0].Columns.Contains(p_sFieldName))
                       {
                           sbSql = new StringBuilder();
                           sbSql = sbSql.AppendFormat("ALTER TABLE {0}_HIST_{1} ADD {2} {3}", p_sTableName, iDatabaseId, p_sFieldName, TableManager.TypeMap(objAuditConn, p_iFieldType, p_iFieldSize));
                           if (p_iFieldType == 6)
                           {
                              sbSql = sbSql.Append(" DEFAULT 0");                               
                           }
                           sbSql = sbSql.Append(" NULL");

                           objAuditConn.ExecuteNonQuery(sbSql.ToString());                          
                       }
                       objAuditConn.Close();
                   }                   
               }             
           }
           catch (RMAppException p_objEx)
           {
               throw p_objEx;
           }
           catch (Exception p_objEx)
           {
               throw new RMAppException(Globalization.GetString("TableManager.ModifyAuditTable.Error", m_iClientId), p_objEx);
           }
       }

      
        /// <summary>
        /// Adds Field Type to the Field Name
        /// </summary>
        /// <param name="p_sFieldName">Field Name</param>
        /// <param name="p_iFieldType">Field Type</param>
        /// <returns>String containing concatenated field name</returns>
        private string ExtendFieldName(string p_sFieldName, int p_iFieldType)
        {
            int iLen = p_sFieldName.Length;
            if (iLen > 11)
                iLen = 11;
            switch (p_iFieldType)
            {
                case 0:
                    return p_sFieldName.Substring(0, iLen) + "_TEXT";
                case 1:
                    return p_sFieldName.Substring(0, iLen) + "_NUM";
                case 2:
                    return p_sFieldName.Substring(0, iLen) + "_AMT";
                case 3:
                    return p_sFieldName.Substring(0, iLen) + "_DATE";
                case 4:
                    return p_sFieldName.Substring(0, iLen) + "_TIME";
                case 5:
                    return p_sFieldName.Substring(0, iLen) + "_TXCD";
                case 6:
                    return p_sFieldName.Substring(0, iLen) + "_CODE";
                case 8:
                    return p_sFieldName.Substring(0, iLen) + "_EID";
                case 9:
                    return p_sFieldName.Substring(0, iLen) + "_STATE";
                case 10:
                case 12:
                case 13:
                case 18:
                case 19:
                    return p_sFieldName.Substring(0, iLen) + "_TEXT";
                case 11:
                    return p_sFieldName.Substring(0, iLen) + "_MEMO";
                case 17:
                    return p_sFieldName.Substring(0, iLen) + "_GRID";
                case 31:
                    return p_sFieldName.Substring(0, iLen) + "_FLAG"; 
                case 22:
                    return p_sFieldName.Substring(0, iLen) + "_USRGRP";
                case 25:
                    return p_sFieldName.Substring(0, iLen) + "_HTML";
                case 26:
                    return p_sFieldName.Substring(0, iLen) + "_SHG";
                default:
                    return p_sFieldName.Substring(0, iLen);
            }
        }

        private void FillListWithGAFields(XmlDocument p_objXmlDoc)
        {
            string sGAFileName = "";
            string sSysTableName = "";
            string sTableName = "";
            string sFieldName = "";
            string sDesc = "";
            XmlNode objNode = null;
            XmlNode objNodGA = null;
            XmlElement objNewElm = null;
            LocalCache objCache = null; 

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='SysTableName']");
                sSysTableName = objNode.InnerText;

                objNodGA = p_objXmlDoc.SelectSingleNode("//control[@name='SourceField']");
                objNodGA.InnerText = "";

                sGAFileName = String.Format("{0}\\RMSUPPGA.XML", UTILITY.GetAppFilesDirectory("TableMaintenance", configKeys));

                objNewElm = p_objXmlDoc.CreateElement("option");
                objNewElm.SetAttribute("value", "0");
                objNewElm.SetAttribute("fieldname", "");
                objNewElm.InnerText = "None";
                objNodGA.AppendChild(objNewElm);

                if (File.Exists(sGAFileName))
                {
                    XElement oSuppGA = XElement.Load(sGAFileName);
                    XElement oPageGA = oSuppGA.XPathSelectElement(string.Format("//page[@supptablename='{0}']", sSysTableName));
                    if (oPageGA == null)
                        return;

                    IEnumerable<XElement> oFormGAFields = null;
                    if (string.Equals(sSysTableName, "ENTITY_SUPP", StringComparison.InvariantCultureIgnoreCase))
                    {
                        oFormGAFields = from el in oPageGA.Elements("field")
                                                              select el;
                    }
                    else
                    {
                        oFormGAFields = from el in oPageGA.Elements("field")
                                                              orderby (string)el.Attribute("description")
                                                              select el;
                    }
                    
                    foreach (XElement oField in oFormGAFields)
                    {
                        sFieldName = oField.Attribute("name").Value;
                        sTableName = oField.Attribute("codetable").Value;
                        sDesc = oField.Attribute("description").Value;
                        objNewElm = p_objXmlDoc.CreateElement("option");
                        objNewElm.SetAttribute("value", sTableName + "*" + sDesc);
                        objNewElm.SetAttribute("fieldname", sFieldName);
                        objNewElm.InnerText = sDesc;
                        objNodGA.AppendChild(objNewElm);
						if (string.Compare("LINE_OF_BUSINESS", sTableName, true) == 0 &&
                          string.Compare("Line of Business", sDesc, true) == 0 &&
                          string.Compare("CLAIM.LINE_OF_BUS_CODE", sFieldName, true) == 0)
                        {
                            objCache = new LocalCache(ConnectString,m_iClientId, configKeys, connectionStrings);
                            XmlNode noValueNode = p_objXmlDoc.SelectSingleNode("//control[@name='LineOfBusinessSuppGrid']");
                            if (noValueNode != null)
                            {
                                XmlElement noValue = p_objXmlDoc.CreateElement("option");
                                noValue.SetAttribute("value", "0");
                                noValue.InnerText = string.Empty;
                                noValueNode.AppendChild(noValue);
                                UTILITY.LoadListWithCodes(ConnectString, p_objXmlDoc, "LineOfBusinessSuppGrid", objCache.GetTableId("LINE_OF_BUSINESS"),m_iClientId, configKeys, connectionStrings);
                                noValueNode = p_objXmlDoc.SelectSingleNode("//control[@name='DisplayLOB']");
                                ((XmlElement)noValueNode).SetAttribute("value", "1");
                            }
                        }
                    }
                    string sSql = string.Empty;
                    DbReader objRdr = null;
                    List<int> tableidlist= new List<int>();
                    List<string> sysFieldName = new List<string>();
                    List<string> sysUserPrompt = new List<string>();
                    sSql = "SELECT CODE_FILE_ID,SYS_FIELD_NAME,USER_PROMPT FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME ='" + sSysTableName + "' and FIELD_TYPE in (6,9) and DELETE_FLAG = 0";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSql);

                    while (objRdr.Read())
                    {
                        tableidlist.Add(objRdr.GetInt32("CODE_FILE_ID"));
                        sysFieldName.Add(objRdr.GetString("SYS_FIELD_NAME"));
                        sysUserPrompt.Add(objRdr.GetString("USER_PROMPT"));
                    }
                    if (objRdr != null)
                        objRdr.Dispose();

                    for (int i = 0; i < tableidlist.Count; i++)
                    {
                        sSql = "SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = '"+ tableidlist[i] + "'";//codetable
                        objRdr = DbFactory.GetDbReader(ConnectString, sSql);
                        if (objRdr.Read())
                        {
                            if (!objRdr.IsDBNull(0))
                            {
                                sTableName = objRdr.GetValue(0).ToString();

                            }
                        }
                        if (objRdr != null)
                            objRdr.Dispose();


                        objNewElm = p_objXmlDoc.CreateElement("option");
                        objNewElm.SetAttribute("value", sTableName + "*" + sysUserPrompt[i]);
                        objNewElm.SetAttribute("fieldname", sSysTableName + "." + sysFieldName[i]);
                        objNewElm.InnerText = sysUserPrompt[i];
                        objNodGA.AppendChild(objNewElm);
                    }

                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.FillListWithGAField.Error", m_iClientId), ex);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                    objCache = null;
                }
            }
        }

        
        private string PopulateValueForCode(string p_sTableName, string p_id)
        {
            string sTblName = CullTableName(p_sTableName, '.');
            switch (CullTableName(sTblName, ' '))
            {
                case "STATES":
                    return UTILITY.GetState(p_id, ConnectString, m_iClientId, configKeys, connectionStrings);
                case "ENTITY":   
                    return UTILITY.GetEntityCode(p_id, ConnectString,m_iClientId, configKeys, connectionStrings); 
                case "EVENT":
                     LocalCache objCache = new LocalCache(ConnectString,m_iClientId, configKeys, connectionStrings);
                     string sFirst = "";
                     string sLast="";
                     objCache.GetEntityInfo(long.Parse(p_id) , ref sFirst, ref sLast);
                     objCache = null;
                     return sLast + sFirst;
                default:
                     return UTILITY.GetCode(p_id, ConnectString, m_iClientId, configKeys, connectionStrings);
            }
        }
        /// <summary>
        /// Adds Columns to the Grid
        /// </summary>
        /// <param name="iColumnNumber">Number of Columns</param>
        /// <param name="sColumns">Columns</param>
        /// <param name="p_sSysTableName">System Table Name</param>
        /// <param name="sFieldName">System Field Name</param>
        /// <param name="iFieldId">Field ID</param>
        /// <param name="p_objErrOut">Error object</param>
        /// <returns>true/false for success/failure</returns>
        public bool UpdateGrid(int iColumnNumber, string sColumns, string p_sSysTableName, string sFieldName, int iFieldId, int fieldType) 
        {
            string sSQL = "";
            string[] sColCaption = new string[iColumnNumber];
            long lField = 0;
            long lColNum = 0;
            long lColId = 0;
            int iDupColCount = 0;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbReader objRdr = null;
            bool bColumnToDelete = false;

            try
            {
                sColCaption = sColumns.Split(',');
                if (iFieldId == 0)
                {
                    sSQL = "SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME = '" + sFieldName.Trim() + "' AND SUPP_TABLE_NAME = '" + p_sSysTableName.Trim() + "'";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);

                    while (objRdr.Read())
                    {
                        lField = objRdr.GetInt32("FIELD_ID");
                    }
                    if (objRdr != null)
                        objRdr.Dispose();
                    if (lField == 0)
                        return false;
                }
                objCon = DbFactory.GetDbConnection(ConnectString);
                objCon.Open();
                objCmd = objCon.CreateCommand();

                for (int i = 0; i < iColumnNumber; i++)
                {

                    iDupColCount = 0;
                    if (iFieldId == 0)
                        sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + lField + "' AND COL_HEADER = '" + sColCaption[i] + "' AND DELETED_FLAG <> -1";
                    else
                        sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + iFieldId + "' AND COL_HEADER = '" + sColCaption[i] + "' AND DELETED_FLAG <> -1";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        iDupColCount++;
                    }
                    if (objRdr != null)
                        objRdr.Dispose();
                    if (iDupColCount != 0)
                        continue;
                    if (iFieldId == 0)
                        lColNum = GetNextColNum(lField);
                    else
                        lColNum = GetNextColNum(iFieldId);
                    lColId = Claims.Common.Utilities.GetNextUID(ConnectString, "SUPP_GRID_DICT", m_iClientId);
                    if (iFieldId == 0)
                        sSQL = "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + lColId + "," + lField + ",'" + sColCaption[i] + "'," + lColNum + ",0)";
                    else
                        sSQL = "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + lColId + "," + iFieldId + ",'" + sColCaption[i] + "'," + lColNum + ",0)";
                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();
                }
                if (iFieldId != 0)
                {
                    sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + iFieldId + "' AND DELETED_FLAG <> -1";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        bColumnToDelete = true;
                        for (int i = 0; i < iColumnNumber; i++)
                        {

                            if (sColCaption[i].Equals(objRdr["COL_HEADER"].ToString()))
                            {
                                bColumnToDelete = false;
                                break;
                            }

                        }
                        if (bColumnToDelete)
                        {
                            sSQL = "UPDATE SUPP_GRID_DICT SET DELETED_FLAG = -1 WHERE FIELD_ID=" + iFieldId + " AND COL_HEADER='" + objRdr["COL_HEADER"].ToString().Replace("'", "''") + "'";
                            objCmd.CommandText = sSQL;
                            objCmd.ExecuteNonQuery();
                            if (fieldType != 26) 
                            {
                            sSQL = "DELETE FROM SUPP_GRID_VALUE WHERE FIELD_ID=" + iFieldId + " AND COL_NUM =" + Conversion.ConvertStrToInteger(objRdr["COL_NO"].ToString());
                            objCmd.CommandText = sSQL;
                            objCmd.ExecuteNonQuery();
							}

                        }
                    }
                    if (objRdr != null)
                        objRdr.Dispose();
                   
                    int nColumns = 0;
                    int noOfrows = 0;
                    int j = 0, n = -1; ;
                    string strRows = string.Empty;
                    List<int> lstcols= new List<int>();
                    sSQL = "SELECT COUNT(DISTINCT ROW_NUM) FROM SUPP_GRID_VALUE WHERE FIELD_ID=" + iFieldId + "";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        noOfrows = objRdr.GetInt32(0);
                    }
                    if (objRdr != null)
                        objRdr.Dispose();
                    
                    for (int k = 0; k < noOfrows; k++)
                    {
                        
                        if (k == noOfrows - 1)
                        {
                            strRows = strRows + "" + ++n + "";
                        }
                        else
                        strRows = strRows + "" + ++n + "" + ",";
                    }
                    sSQL = "SELECT DISTINCT COL_NUM FROM SUPP_GRID_VALUE WHERE FIELD_ID= "+ iFieldId+"";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        lstcols.Add(Convert.ToInt32(objRdr["COL_NUM"])); //rsriharsha changed for RMA-29109
                    }
                    if (objRdr != null)
                        objRdr.Dispose();

                    sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + iFieldId + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                    objRdr = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        sSQL = "UPDATE SUPP_GRID_DICT SET COL_NO = '" + nColumns + "' WHERE FIELD_ID=" + iFieldId + " AND COL_HEADER='" + objRdr["COL_HEADER"].ToString() + "'";
                        objCmd.CommandText = sSQL;
                        objCmd.ExecuteNonQuery();
                        if (lstcols!= null && lstcols.Count >j)
                        {
                            sSQL = "UPDATE SUPP_GRID_VALUE SET COL_NUM = '" + nColumns + "' WHERE FIELD_ID=" + iFieldId + " AND ROW_NUM IN ( " + strRows + ")" + "AND COL_NUM =" + lstcols[j] + ""; ;
                            objCmd.CommandText = sSQL;
                            objCmd.ExecuteNonQuery();
                        }

                        nColumns++;
                        j++;
                    }
                    if (objRdr != null)
                        objRdr.Dispose();

                }

                objCon.Close();
                return true;

            }
            catch (DataException p_objEx)
            {
                throw p_objEx;
            }
            catch (RMAppException p_objEx)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", m_iClientId), p_objEx);
            }
            finally
            {
                objCmd = null;
                if (objCon != null)
                {
                    objCon.Dispose();
                    objCon = null;
                }
                if (objRdr != null)
                    objRdr.Dispose();

            }
        }
        /// <summary>
        /// To fetch the next column number from SUPP_GRID_DICT
        /// </summary>
        /// <param name="lField">Field ID</param>
        /// <returns>Next Column Number</returns>
        public long GetNextColNum(long lField)
        {
            DbReader objRdr = null;
            string sSQL = "";
            long lColNum = 0;
            long lTemp = 0;
            int count = 0;

            try
            {

                sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID='" + lField + "'";
                objRdr = DbFactory.GetDbReader(ConnectString, sSQL);

                while (objRdr.Read())
                {
                    count++;
                    lTemp = objRdr.GetInt32("COL_NO");
                    if (lColNum < lTemp)
                        lColNum = lTemp;
                }

                if (count == 0)
                    return 0;
                return lColNum + 1;

            }
            catch (DataException p_objEx)
            {
                throw p_objEx;
            }
            catch (RMAppException p_objEx)
            {

                throw p_objEx;
            }
            catch (Exception p_objEx)
            {

                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", m_iClientId), p_objEx);
            }
            finally
            {

                if (objRdr != null)
                {
                    objRdr.Dispose();
                    objRdr = null;
                }

            }

        }
        /// <summary>
        /// To fetch grid parameters and column captions
        /// </summary>
        /// <param name="p_objErrOut">Error adaptor object</param>
        /// <param name="p_objXmlDocument">Output XML</param>
        /// <returns>max,min cols and column captions</returns>
        public XmlDocument GetGridInformation(XmlDocument p_objXmlDocument)
        {
            DbConnection objDbConnection = null;
            StringBuilder sbSql = null;
            DbReader objReader = null;
            XmlNode objNod = null;
            string sSQL = null;
            string sFieldName = null;
            string sSysTableName = null;
            string sExistingColumns = "";
            string sLOB = string.Empty;
            int iRowId = 0;
            int lField = 0;
            int iFieldType = 0;
            LocalCache objCache = null;

            try
            {
                if (p_objXmlDocument.SelectSingleNode("/XMLCol/SupplementalFieldList") != null)
                {
                    DbReader objSuppReader = null;
                    XmlNode objSuppNod = null;
                    XmlElement objChld = null;
                    objSuppNod = p_objXmlDocument.SelectSingleNode("/XMLCol/SysTableName");
                    if (objSuppNod != null)
                        sSysTableName = objSuppNod.InnerText;
                    objSuppNod = p_objXmlDocument.SelectSingleNode("/XMLCol/LOB");
                    if (objSuppNod != null)
                        sLOB = objSuppNod.InnerText;

                    objCache = new LocalCache(ConnectString,m_iClientId, configKeys, connectionStrings);
                    sSQL = "SELECT DISTINCT A.FIELD_ID, A.USER_PROMPT,A.SEQ_NUM FROM "
                      + " SUPP_DICTIONARY A LEFT JOIN SUPP_ASSOC B "
                      + " ON B.FIELD_ID = A.FIELD_ID WHERE FIELD_TYPE <> 7 "
                      + " AND FIELD_TYPE <> 20  AND "
                      + " SUPP_TABLE_NAME = '" + sSysTableName + "'  AND FIELD_TYPE <> 26 "
                      + " AND FIELD_TYPE <> 17 AND A.DELETE_FLAG=0 ";

                    if (string.IsNullOrEmpty(sLOB))
                    {
                        sSQL += "AND (B.ASSOC_CODE_ID not in "
                        + " (SELECT CODES.CODE_ID FROM CODES,CODES_TEXT WHERE "
                        + " CODES.TABLE_ID = " + objCache.GetTableId("LINE_OF_BUSINESS")
                        + " AND CODES.CODE_ID = CODES_TEXT.CODE_ID "
                        + " AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0)"
                        + " OR B.ASSOC_CODE_ID = 0 OR B.ASSOC_CODE_ID IS NULL)";
                    }
                    else
                    {
                        sSQL += " AND (B.ASSOC_CODE_ID =  " + sLOB + " OR B.ASSOC_CODE_ID = 0 "
                            + " OR B.ASSOC_CODE_ID IS NULL) "; 
                    }
                    sSQL += " ORDER BY A.SEQ_NUM, A.FIELD_ID";

                    objSuppReader = DbFactory.GetDbReader(ConnectString, sSQL);
                    objSuppNod = p_objXmlDocument.SelectSingleNode("/XMLCol/SupplementalFieldList");
                    while (objSuppReader.Read())
                    {
                        objChld = p_objXmlDocument.CreateElement("option");
                        objChld.SetAttribute("value", objSuppReader.GetInt32("FIELD_ID").ToString());
                        objChld.InnerText = objSuppReader.GetString("USER_PROMPT");
                        objSuppNod.AppendChild(objChld);
                    }
                }

                objNod = p_objXmlDocument.SelectSingleNode("/XMLCol/FieldType");
                if (objNod != null)
                    iFieldType = Conversion.ConvertStrToInteger(objNod.InnerText);
                
                objNod = p_objXmlDocument.SelectSingleNode("/XMLCol/RowId");
                if (objNod != null)
                    iRowId = Conversion.ConvertStrToInteger(objNod.InnerText);

                objNod = p_objXmlDocument.SelectSingleNode("/XMLCol/SysFieldName");
                if (objNod != null)
                    sFieldName = objNod.InnerText;
                sFieldName = ExtendFieldName(sFieldName, iFieldType); //RMA-29109

                objNod = p_objXmlDocument.SelectSingleNode("/XMLCol/SysTableName");
                if (objNod != null)
                    sSysTableName = objNod.InnerText;

                if (iRowId == 0)
                {
                    sSQL = "SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME = '" + sFieldName.Trim() + "' AND SUPP_TABLE_NAME = '" + sSysTableName.Trim() + "'";
                    objReader = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objReader.Read())
                    {
                        lField = objReader.GetInt32("FIELD_ID");
                    }
                    if (objReader != null)
                        objReader.Dispose();
                    if (lField != 0)
                    {
                        p_objXmlDocument.SelectSingleNode("/XMLCol/DuplicateField").InnerText = "Duplicate";
                        return p_objXmlDocument;
                    }

                }
                else
                {

                    sSQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + iRowId + "' AND DELETED_FLAG <> -1 ORDER BY COL_NO";
                    objReader = DbFactory.GetDbReader(ConnectString, sSQL);
                    while (objReader.Read())
                    {
                        sExistingColumns = sExistingColumns + objReader["COL_HEADER"].ToString() + ",";
                    }
                    if (objReader != null)
                        objReader.Dispose();
                    if (sExistingColumns != "")
                        sExistingColumns = sExistingColumns.Remove(sExistingColumns.Length - 1);
                    p_objXmlDocument.SelectSingleNode("/XMLCol/ExistingColumns").InnerText = sExistingColumns;


                }

                sbSql = new StringBuilder();
                sbSql.Append("SELECT * FROM GRID_SYS_PARMS");
                objReader = DbFactory.GetDbReader(ConnectString, sbSql.ToString());
                if (objReader != null)
                {
                    if (objReader.Read())
                    {

                        p_objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = objReader["MIN_COLS"].ToString();
                        p_objXmlDocument.SelectSingleNode("/XMLCol/MaxCols").InnerText = objReader["MAX_COLS"].ToString();


                    }
                    if (objReader != null)
                    {
                        objReader.Dispose();
                    }
                }

                else
                {

                    p_objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
                    p_objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("INSERT INTO GRID_SYS_PARMS VALUES ('1','1','1','1')");
                    objDbConnection = DbFactory.GetDbConnection(ConnectString);
                    if (objDbConnection != null)
                    {
                        objDbConnection.Open();
                        objDbConnection.ExecuteNonQuery(sbSql.ToString());
                        objDbConnection.Close();
                    }
                }




                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TableManager.GetGridInformation.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                    objReader = null;
                }
                p_objXmlDocument = null;
                if (objDbConnection != null)
                    objDbConnection.Dispose();


            }


        }

        public void UpdateAllFASFields(string p_suppTableName, string p_CheckUncheck)
        {
            try
            {
                if (p_CheckUncheck == "true")
                {
                    string sql = "UPDATE SUPP_DICTIONARY SET FAS_REPORTABLE= -1 WHERE SUPP_TABLE_NAME='" + p_suppTableName + "'";
                    DbFactory.ExecuteNonQuery(ConnectString, sql);
                }
                else
                {
                    string sql = "UPDATE SUPP_DICTIONARY SET FAS_REPORTABLE= 0 WHERE SUPP_TABLE_NAME='" + p_suppTableName + "'";
                    DbFactory.ExecuteNonQuery(ConnectString, sql);
                }
            }
            catch
            { //no need to handle
            }

        }
        
    }
}
