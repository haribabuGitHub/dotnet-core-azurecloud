using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Text;
using Claims.Models;
using Claims.Cache;
namespace Utilities.Infrastructure
{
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
        private readonly string connString = string.Empty;
        private readonly string userName = string.Empty;
        private readonly int clientId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        private string tcheck;
        private int count;

        /// <summary>
        /// Initializes a new instance of the <see cref="TableManager"/> class.
        /// Default Connection String.
        /// </summary>
        /// <param name="connectionString">Connect.</param>
        public TableManager(string connectionString, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            this.connString = connectionString;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
        }

        public TableManager(string connectionString, string userName, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            this.connString = connectionString;
            this.userName = userName;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
        }

        public void CreateTable(string systemTableName, string userTableName, string tableType, bool allowSoftDelete = false)

        {
            if (systemTableName.Length > 12)
                systemTableName = systemTableName.Substring(0, 12).ToUpper().Trim();
            else
                systemTableName = systemTableName.Substring(0, systemTableName.Length).ToUpper().Trim();
            CreateTable(systemTableName, userTableName, tableType, systemTableName + "_ID", 7, 0, allowSoftDelete);
        }
        /// <summary>
        /// Function taken from Utilities bAddTable
        /// Creates table in the Database
        /// </summary>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="userTableName">User Table Name</param>
        /// <param name="tableType">Table Type. Admin Tracking=8, supplemental= 6, jurisdictional=9</param>
        /// <param name="fieldName">Field Name</param>
        /// <param name="fieldType">Field Type</param>
        /// <param name="fieldSize">Field Size</param>
        public void CreateTable(string systemTableName, string userTableName, string tableType, string fieldName, int fieldType, int fieldSize, bool allowSoftDelete = false)
        {
            StringBuilder sqlString = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sqlCommand = string.Empty;
            int tableId = 0;
            int fieldId = 0;
            int tableCount = 0;
            DbCommand objCmd = null;
            LocalCache objCache = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            try
            {
                if (userTableName.Trim() == string.Empty || systemTableName.Trim() == string.Empty)
                {
                    throw new RMAppException(Globalization.GetString("TableManager.CreateTable.InvalidInput", this.clientId));
                }

                using (objCon = DbFactory.GetDbConnection(this.connString))
                {
                    objCon.Open();
                    objCmd = objCon.CreateCommand();

                    sqlString.Append(string.Format("SELECT COUNT(TABLE_ID) FROM GLOSSARY_TEXT WHERE TABLE_NAME = {0}", "~TABLE_NAME~"));
                    dictParams.Add("TABLE_NAME", userTableName);

                    objCmd.CommandText = sqlString.ToString();
                    tableCount = Conversion.ConvertStrToInteger(DbFactory.ExecuteScalar(this.connString, sqlString.ToString(), dictParams).ToString());

                    if (tableCount > 0)
                    {
                        throw new RMAppException(Globalization.GetString("ADMForms.CreateTable.DataErr", this.clientId));
                    }
                    else
                    {
                        sqlCommand = QueryForCreateTable(ref objCon, systemTableName, fieldName, fieldType, fieldSize, allowSoftDelete);
                        objTrans = objCon.BeginTransaction();
                        objCmd.Transaction = objTrans;
                        objCmd.CommandText = sqlCommand;
                        objCmd.ExecuteNonQuery();

                        this.CreatePrimaryKey(objCmd, systemTableName, fieldName);

                        using (objCache = new LocalCache(this.connString, this.clientId, this.configKeys, this.connectionStrings))
                        {
                            tableId = Claims.Common.Utilities.GetNextUID(this.connString, "GLOSSARY", this.clientId);

                            using (DbWriter writer = DbFactory.GetDbWriter(objCon))
                            {
                                writer.Tables.Add("GLOSSARY");

                                writer.Fields.Add("TABLE_ID", tableId);
                                writer.Fields.Add("SYSTEM_TABLE_NAME", systemTableName);
                                writer.Fields.Add("GLOSSARY_TYPE_CODE", objCache.GetCodeId(tableType, "GLOSSARY_TYPES"));
                                writer.Fields.Add("ATTACHMENTS_FLAG", 0);
                                writer.Fields.Add("RELATED_TABLE_ID", 0);
                                writer.Fields.Add("REQD_REL_TABL_FLAG", 0);
                                writer.Fields.Add("DTTM_LAST_UPDATE", Conversion.ToDbDateTime(DateTime.Now).ToString());
                                writer.Fields.Add("DELETED_FLAG", 0);

                                writer.Execute(objTrans);
                                writer.Reset(true);

                                writer.Tables.Add("GLOSSARY_TEXT");

                                writer.Fields.Add("TABLE_ID", tableId);
                                writer.Fields.Add("TABLE_NAME", userTableName.Trim());
                                writer.Fields.Add("LANGUAGE_CODE", 1033);
                                writer.Fields.Add("ADDED_BY_USER", this.userName);
                                writer.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDateTime(DateTime.Now));
                                writer.Fields.Add("UPDATED_BY_USER", this.userName);
                                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                                writer.Execute(objTrans);
                                writer.Reset(true);

                                fieldId = Claims.Common.Utilities.GetNextUID(this.connString, "SUPP_DICTIONARY", this.clientId);

                                writer.Tables.Add("SUPP_DICTIONARY");

                                writer.Fields.Add("FIELD_ID", fieldId);
                                writer.Fields.Add("SUPP_TABLE_NAME", systemTableName);
                                writer.Fields.Add("SYS_FIELD_NAME", fieldName);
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
                                writer.Fields.Add("UPDATED_BY_USER", this.userName);
                                writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));

                                writer.Execute(objTrans);
                                writer.Reset(true);

                                if (allowSoftDelete)
                                {
                                    fieldId = Claims.Common.Utilities.GetNextUID(this.connString, "SUPP_DICTIONARY", this.clientId);

                                    writer.Tables.Add("SUPP_DICTIONARY");

                                    writer.Fields.Add("FIELD_ID", fieldId);
                                    writer.Fields.Add("SUPP_TABLE_NAME", systemTableName);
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
                                    writer.Fields.Add("UPDATED_BY_USER", this.userName);
                                    writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));

                                    writer.Execute(objTrans);
                                    writer.Reset(true);
                                }
                                objCmd.Transaction.Commit();
                            }

                        }


                    }
                }
            }
            catch (RMAppException)
            {

                objCmd.Transaction.Rollback();


                throw;
            }
            catch (Exception objException)
            {

                objCmd.Transaction.Rollback();


                throw new RMAppException(Globalization.GetString("ADMForms.CreateTable.DataErr", this.clientId), objException);
            }
        }
        /// <summary>
        /// Returns query for creating table in the Database
        /// </summary>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="userTableName">User Table Name</param>
        /// <param name="tableType">Table Type. Admin Tracking=8, supplemental= 6, jurisdictional=9</param>
        /// <param name="fieldName">Field Name</param>
        /// <param name="fieldType">Field Type</param>
        /// <param name="fieldSize">Field Size</param>
        public string QueryForCreateTable(ref DbConnection objCon, string systemTableName, string fieldName, int fieldType, int fieldSize, bool allowSoftDelete = false)
        {
            string sqlCommand = string.Empty;
            // Make the create table query
            switch (objCon.DatabaseType)
            {
                case eDatabaseType.DBMS_IS_ACCESS:

                    sqlCommand = allowSoftDelete ? "CREATE TABLE " + systemTableName + " (" + fieldName + " " + TypeMap(objCon, fieldType, fieldSize) + ", DELETED_FLAG " + TypeMap(objCon, fieldType, fieldSize) +
                        ")" : "CREATE TABLE " + systemTableName + " (" +
                        fieldName + " " + TypeMap(objCon, fieldType, fieldSize) + ")";

                    break;

                case eDatabaseType.DBMS_IS_SQLSRVR:
                case eDatabaseType.DBMS_IS_ORACLE:
                    sqlCommand = allowSoftDelete ? "CREATE TABLE " + systemTableName + " (" +
                        fieldName + " " + TypeMap(objCon, fieldType, fieldSize) +
                        " NOT NULL, DELETED_FLAG " + TypeMap(objCon, fieldType, fieldSize) + ")" : "CREATE TABLE " + systemTableName + " (" +
                        fieldName + " " + TypeMap(objCon, fieldType, fieldSize) +
                        " NOT NULL)";

                    break;
            }
            return sqlCommand;
        }


        /// <summary>
        /// Creates Index on Primary Key
        /// </summary>
        /// <param name="objCmd">DB Command</param>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="keyField">Key Field</param>
        private void CreatePrimaryKey(DbCommand objCmd, string systemTableName, string keyField)
        {
            string keyName = string.Empty;
            string sqlCommand = string.Empty;
            int fieldLength = 0;
            try
            {
                fieldLength = systemTableName.Trim().Length;
                if (fieldLength > 16)
                {
                    fieldLength = 16;
                }

                keyName = systemTableName.ToUpper().Trim().Substring(0, fieldLength) + "_PK";
                sqlCommand = "CREATE UNIQUE INDEX " + keyName + " ON " + systemTableName.ToUpper().Trim() +
                    " (" + keyField.ToUpper().Trim() + ")";
                if (objCmd.Connection.DatabaseType == eDatabaseType.DBMS_IS_ACCESS)
                {
                    sqlCommand = sqlCommand + " WITH PRIMARY";
                }

                objCmd.CommandText = sqlCommand;
                objCmd.ExecuteNonQuery();
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.CreatePrimaryKey.DataErr", this.clientId), objException);
            }
        }

        /// <summary>
        /// Translates RM supplemental type to DB type string
        /// </summary>
        /// <param name="objConnection">Connection Object</param>
        /// <param name="supplementalFieldType">Field Type</param>
        /// <param name="fieldSize">Field Size</param>
        /// <returns>Concatenated String</returns>
        internal static string TypeMap(DbConnection objConnection, int supplementalFieldType, int fieldSize)
        {
            string fieldType = string.Empty;
            switch (supplementalFieldType)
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
                case 42:
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "VARCHAR";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "VARCHAR2";
                            break;
                    }

                    fieldType = fieldType + "(" + fieldSize.ToString() + ")";
                    break;

                case 1:
                case 2:
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "FLOAT";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "NUMBER";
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
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "NUMBER(10,0)";
                            break;
                    }

                    break;

                case 22:
                case 31:
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "INTEGER";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "NUMBER(10,0)";
                            break;
                    }

                    break;

                case 5:
                case 25:
                case 11:
                case 40:
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "TEXT";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "CLOB";
                            break;
                    }

                    break;
                case 23:
                case 35:
                case 36:
                    switch (objConnection.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            fieldType = "VARCHAR(MAX)";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            fieldType = "CLOB";
                            break;
                    }

                    break;
            }

            return fieldType;
        }

        /// <summary>
        /// Delete the table
        /// </summary>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="userTableName">User Table Name</param>
        public void DeleteTable(string systemTableName, string userTableName)
        {
            StringBuilder sqlString = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sqlCommand = string.Empty;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            DbReader objRdr = null;
            string tableId = string.Empty;
            string securityConnString = string.Empty;

            try
            {
                securityConnString = this.connectionStrings.RMXSecurity;
                if (systemTableName.Trim() == string.Empty || userTableName.Trim() == string.Empty)
                {
                    throw new RMAppException(Globalization.GetString("TableManager.DeleteTable.InvalidInput", this.clientId));
                }

                systemTableName = systemTableName.ToUpper().Trim();
                systemTableName = systemTableName.Trim('\'');
                sqlString.Append(string.Format("SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = {0}", "~SYSTEM_TABLE_NAME~"));
                dictParams.Add("SYSTEM_TABLE_NAME", systemTableName);

                using (objRdr = DbFactory.ExecuteReader(this.connString, sqlString.ToString(), dictParams))
                {
                    while (objRdr.Read())
                    {
                        tableId = objRdr.GetInt32(0).ToString();
                    }

                    using (objCon = DbFactory.GetDbConnection(this.connString))
                    {
                        objCon.Open();

                        objCmd = objCon.CreateCommand();
                        objTrans = objCon.BeginTransaction();
                        objCmd.Transaction = objTrans;

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("DELETE FROM GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME = {0}", "~SYSTEM_TABLE_NAME~"));
                        dictParams.Clear();
                        dictParams.Add("SYSTEM_TABLE_NAME", systemTableName);
                        objCmd.CommandText = sqlString.ToString();

                        DbFactory.ExecuteNonQuery(objCmd, dictParams);
                        objCmd.Parameters.Clear();

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("DELETE FROM GLOSSARY_TEXT WHERE GLOSSARY_TEXT.TABLE_ID = {0}", "~TABLE_ID~"));
                        dictParams.Clear();
                        dictParams.Add("TABLE_ID", tableId);
                        objCmd.CommandText = sqlString.ToString();

                        DbFactory.ExecuteNonQuery(objCmd, dictParams);
                        objCmd.Parameters.Clear();

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("UPDATE GLOSSARY SET DTTM_LAST_UPDATE =  {0}", "~DTTM_LAST_UPDATE~"));
                        sqlString.Append(" WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'");
                        dictParams.Clear();
                        dictParams.Add("DTTM_LAST_UPDATE", Conversion.ToDbDateTime(DateTime.Now));

                        objCmd.CommandText = sqlString.ToString();
                        DbFactory.ExecuteNonQuery(objCmd, dictParams);
                        objCmd.Parameters.Clear();

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("DELETE FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = {0}", "~SUPP_TABLE_NAME~"));
                        dictParams.Clear();
                        dictParams.Add("SUPP_TABLE_NAME", systemTableName);

                        objCmd.CommandText = sqlString.ToString();
                        DbFactory.ExecuteNonQuery(objCmd, dictParams);
                        objCmd.Parameters.Clear();

                        switch (objCon.DatabaseType)
                        {
                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                tcheck = string.Format("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME= {0}", "~SUPP_TABLE_NAME~");
                                break;
                            case eDatabaseType.DBMS_IS_ORACLE:
                                tcheck = string.Format("SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME= {0}", "~SUPP_TABLE_NAME~");
                                break;
                        }
                        dictParams.Clear();
                        dictParams.Add("SUPP_TABLE_NAME", systemTableName);
                        object countResult = DbFactory.ExecuteScalar(this.connString, tcheck, dictParams);
                        if (countResult != null && countResult != DBNull.Value)
                        {
                            count = Conversion.ConvertStrToInteger(countResult.ToString());
                            if (count > 0)
                            {
                        sqlCommand = "DROP TABLE " + systemTableName;
                        objCmd.CommandText = sqlCommand;
                        objCmd.ExecuteNonQuery();
                            }
                        }

                        objCmd.Transaction.Commit();
                        object objExecuteQuery = null;
                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("SELECT FUNC_ID FROM FUNCTION_LIST WHERE FUNCTION_NAME= {0}", "~FUNCTION_NAME~"));
                        dictParams.Clear();
                        dictParams.Add("FUNCTION_NAME", userTableName);
                        objExecuteQuery = DbFactory.ExecuteScalar(securityConnString, sqlString.ToString(), dictParams);

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("DELETE FROM FUNCTION_LIST WHERE FUNC_ID ={0}", "~FUNC_ID~"));
                        dictParams.Clear();
                        dictParams.Add("FUNC_ID", Conversion.ConvertObjToStr(objExecuteQuery));
                        objCmd.CommandText = sqlString.ToString();
                        DbFactory.ExecuteNonQuery(securityConnString, sqlString.ToString(), dictParams);

                        sqlString = new StringBuilder();
                        sqlString.Append(string.Format("DELETE FROM GROUP_PERMISSIONS WHERE FUNC_ID ={0}", "~FUNC_ID~"));
                        dictParams.Clear();
                        dictParams.Add("FUNC_ID", Conversion.ConvertObjToStr(objExecuteQuery));
                        objCmd.CommandText = sqlString.ToString();
                        DbFactory.ExecuteNonQuery(this.connString, sqlString.ToString(), dictParams);
                    }
                }
            }
            catch (DataModelException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw;
            }
            catch (RMAppException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.DeleteTable.DataErr", this.clientId), objException);
            }
        }
    }
}