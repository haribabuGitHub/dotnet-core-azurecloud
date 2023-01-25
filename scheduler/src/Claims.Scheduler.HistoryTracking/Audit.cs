
namespace Claims.Scheduler.HistoryTrackingScheduler
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Data;
    using System.Collections;
    using Claims.Db;
    using Claims.Scheduler.HistoryTrackingScheduler.Models;
    using Claims.Security.Encryption;
    using Claims.Common;
    using Claims.ExceptionTypes;

    class Audit
    {
        private readonly AppGlobal global;
        public Audit(AppGlobal global) => this.global = global;

        #region Private Method

        /// <summary>
        /// Get all the indexes of Table in Riskmaster database
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <returns>Hash table :collection of indexes</returns>
        private Hashtable GetTableIndexes(Table table)
        {
            string sIndexName;
            string sIndexColumns;
            Hashtable objIndexColumns = null;
            StringBuilder sbSql = new StringBuilder
            {
                Length = 0
            };
            try
            {
                FetchSqlForIndices(table, sbSql);

                //generating collection of indexexs in hash table as key-valye pair. 
                //Index name would be 'key'  and columns(seperated by comma) included in this index would be 'value'
                using DbReader objDbReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, sbSql.ToString());
                objIndexColumns = new Hashtable();
                while (objDbReader.Read())
                {

                    sIndexName = objDbReader.GetString("INDEX_NAME");
                    sIndexColumns = objDbReader.GetString("COLUMN_NAME");

                    if (objIndexColumns.ContainsKey(sIndexName))
                    {
                        objIndexColumns[sIndexName] = $"{objIndexColumns[sIndexName]},{sIndexColumns}";
                    }
                    else
                    {
                        objIndexColumns.Add(sIndexName, sIndexColumns);
                    }
                }
            }
            catch
            {
                global.LogMessage($"GetTableIndexes() : {sbSql}", Mode.Status);
                throw;
            }

            return objIndexColumns;
        }

        private void FetchSqlForIndices(Table table, StringBuilder sbSql)
        {
            List<string> columns = new List<string>();
            using DbReader dbReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, $"SELECT HTD.COLUMN_NAME FROM HIST_TRACK_COLUMNS HTC INNER JOIN HIST_TRACK_DICTIONARY HTD  ON HTC.COLUMN_ID = HTD.COLUMN_ID WHERE HTD.TABLE_ID = {table.TableId}");
            
            while(dbReader.Read())
            {
                columns.Add($"'{dbReader.GetString("COLUMN_NAME")}'");
            }

            if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
            {
                sbSql.Append(" SELECT SI.NAME INDEX_NAME,");
                sbSql.Append(" SC.NAME COLUMN_NAME ");
                sbSql.Append(" FROM SYS.OBJECTS SO INNER JOIN SYS.COLUMNS SC");
                sbSql.Append(" ON SO.OBJECT_ID = SC.OBJECT_ID");
                sbSql.Append(" INNER JOIN  SYS.INDEXES SI");
                sbSql.Append(" ON SO.OBJECT_ID = SI.OBJECT_ID");
                sbSql.Append(" INNER JOIN SYS.INDEX_COLUMNS SIC");
                sbSql.Append(" ON SO.OBJECT_ID = SIC.OBJECT_ID");
                sbSql.Append(" AND SI.OBJECT_ID = SIC.OBJECT_ID");
                sbSql.Append(" AND SI.INDEX_ID = SIC.INDEX_ID");
                sbSql.Append(" AND SC.COLUMN_ID = SIC.COLUMN_ID");
                sbSql.AppendFormat(" WHERE SO.NAME = '{0}' AND SC.NAME IN ({1}) ORDER BY INDEX_NAME,COLUMN_NAME", table.TableName, String.Join(",", columns));
            }
            else
            {
                sbSql.Append("SELECT");
                sbSql.Append(" UIC.INDEX_NAME, UIC.COLUMN_NAME ");
                sbSql.Append(" FROM USER_IND_COLUMNS UIC, USER_INDEXES UI ");
                sbSql.AppendFormat(" WHERE UIC.INDEX_NAME=UI.INDEX_NAME  AND UIC.TABLE_NAME='{0} AND UIC.COLUMN_NAME IN ({1})' ", table.TableName, String.Join(",", columns));
                sbSql.Append(" ORDER BY UIC.TABLE_NAME, UIC.INDEX_NAME, UIC.COLUMN_POSITION");
            }
        }

        /// <summary>
        /// Generate create table statement 
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <param name="iTableId">Table Id</param>
        /// <returns></returns>
        private string CreateTableStatement(string sTableName, int iTableId)
        {
            string sCreateStatement;
            StringBuilder sbSQL = new StringBuilder();
            using DbConnection objDbConnection = DbFactory.GetDbConnection(global.ClaimsDBConnstring);
            try
            {
                objDbConnection.Open();
                if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sbSQL.Length = 0;
                    sbSQL.Append(" DECLARE @Sql AS VARCHAR(8000) ");
                    sbSQL.AppendFormat(" SET @sql = 'CREATE TABLE {0}_HIST_{1}(RECORD_ID int,DATE_TIMESTAMP VARCHAR(14),OPERATION VARCHAR(10), '  ", sTableName, global.RMDatabaseId.ToString());
                    sbSQL.Append("SELECT @sql = @sql+ COLUMN_NAME + ' ' + DATATYPE +");
                    sbSQL.Append("CASE WHEN DATATYPE = 'varchar' THEN '(' + CAST(COLUMN_SIZE AS VARCHAR(5)) + '), ' ELSE ', ' END ");
                    sbSQL.Append("FROM HIST_TRACK_DICTIONARY ");
                    sbSQL.AppendFormat("WHERE TABLE_ID = {0}", iTableId);
                    sbSQL.Append(" SELECT @Sql");

                    sCreateStatement = objDbConnection.ExecuteString(sbSQL.ToString());
                    //converting varchar(-1)to varchar(max) because for max we have -1 in our HIST_TRACK_DICTIONARY table
                    sCreateStatement = sCreateStatement.Replace("varchar(-1)", "varchar(max)");
                }
                else
                {
                    sbSQL.Length = 0;
                    sbSQL.Append("SELECT ");
                    sbSQL.AppendFormat("'CREATE TABLE {0}_HIST_{1} (RECORD_ID NUMBER(10),DATE_TIMESTAMP VARCHAR2(14),OPERATION VARCHAR2(10),'|| ", sTableName, global.RMDatabaseId.ToString());
                    sbSQL.Append("SUBSTR(MAX(REPLACE(");
                    sbSQL.Append("SYS_CONNECT_BY_PATH( COLUMN_NAME ||' '|| DATATYPE || CASE  WHEN DATATYPE = 'VARCHAR2' OR ");
                    sbSQL.Append("DATATYPE = 'VARCHAR'   THEN ");
                    sbSQL.Append(" '('||COLUMN_SIZE||')' ELSE CASE  WHEN NUMERIC_PRECISION IS NOT NULL AND NUMERIC_PRECISION <> 0 ");
                    sbSQL.Append(" THEN '('||NUMERIC_PRECISION||','|| NUMERIC_SCALE ||')' ELSE ' ' END  END||',',  '/') ");
                    sbSQL.Append(",'/',' ')),2) CREATE_STATEMENT ");
                    sbSQL.Append(" FROM (");
                    sbSQL.Append("SELECT ");
                    sbSQL.Append("A.*, ");
                    sbSQL.Append(" ROW_NUMBER() OVER (PARTITION BY TABLE_ID ORDER BY TABLE_ID ) ROW# ");
                    sbSQL.AppendFormat("FROM HIST_TRACK_DICTIONARY A WHERE TABLE_ID ={0}) ", iTableId);
                    sbSQL.Append(" START WITH ROW#=1 ");
                    sbSQL.Append(" CONNECT BY PRIOR table_id = table_id ");
                    sbSQL.Append(" AND PRIOR ROW# = ROW# -1 ");
                    sbSQL.Append(" GROUP BY TABLE_ID ");
                    sCreateStatement = objDbConnection.ExecuteString(sbSQL.ToString());
                }

                objDbConnection.Close();
            }
            catch (RMAppException)
            {
                global.LogMessage($"Error Audit.CreateTableStatement():  {sbSQL}", Mode.Status);
                throw;
            }
            catch (Exception objEx)
            {
                global.LogMessage($"Error Audit.CreateTableStatement():  {sbSQL}", Mode.Status);
                throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.AuditCreateTableStatementErr"), sTableName.ToUpper()), objEx);
            }

            return sCreateStatement;
        }

        #endregion

        #region Internal Method
        /// <summary>
        /// Create Permanent Audit table in Audt database
        /// </summary>
        /// <param name="p_objTable">Table Object</param>
        internal void CreateAuditTables(Table p_objTable)
        {
            int iTableId;
            string sTableName = p_objTable.TableName;
            StringBuilder sbSql;
            Hashtable objIndexColumns;
            sbSql = new StringBuilder();
            iTableId = p_objTable.TableId;

            //Start : Create Audit table
            // getting Create Table satatement
            sbSql.Append(CreateTableStatement(sTableName, iTableId));

            //Adding one more column RECORD_ID which would be primary key 
            if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                sbSql.Append(" PRIMARY KEY (RECORD_ID))");
            else
            {
                sbSql.AppendFormat("CONSTRAINT {0}_HIST_{1}_pk PRIMARY KEY (RECORD_ID))", sTableName, global.RMDatabaseId);
            }

            //Open connection of Audit database
            try
            {
                using DbConnection objDbConnection = DbFactory.GetDbConnection(this.global.ConnectionStrings.HistoryDataSource);
                objDbConnection.Open();
                DbCommand objCmd = objDbConnection.CreateCommand();
                objCmd.CommandText = sbSql.ToString();
                objCmd.ExecuteNonQuery();
                //End : Create Audit table
            }
            catch (Exception)
            {
                global.LogMessage($"CreateAuditTable() fail : {sbSql}", Mode.Status);
                throw;
            }

            //Start : Create Indexes 
            //Get all the Indexes in Table of Riskmaster database
            objIndexColumns = GetTableIndexes(p_objTable);
            CreateIndicesonAuditTables(p_objTable, sTableName, sbSql, objIndexColumns);
            #endregion
        }

        private void CreateIndicesonAuditTables(Table p_objTable, string sTableName, StringBuilder sbSql, Hashtable objIndexColumns)
        {
            //Create same indexes on newly created audit table
            using DbConnection objDbConnection = DbFactory.GetDbConnection(this.global.ConnectionStrings.HistoryDataSource);
            objDbConnection.Open();

            DbCommand objCmd = objDbConnection.CreateCommand();

            foreach (DictionaryEntry entry in objIndexColumns)
            {
                sbSql.Length = 0;
                //get array of columns as single index may included more than one column
                try
                {
                    string[] sColumnArray = entry.Value.ToString().Split(',');
                    if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                    {
                        sbSql.AppendFormat("CREATE NONCLUSTERED INDEX {0} ON ", entry.Key.ToString());
                    }
                    else
                    {
                        sbSql.AppendFormat("CREATE INDEX {0} ON ", entry.Key.ToString());
                    }
                    sbSql.AppendFormat("{0}_HIST_{1}", sTableName, global.RMDatabaseId);
                    sbSql.Append("(  ");
                    ParseColumns(sbSql, sColumnArray);//End for

                    sbSql.Append(")");
                    objCmd.CommandText = sbSql.ToString();
                    objCmd.ExecuteNonQuery();
                }
                catch (Exception exc)
                {
                    global.IsError = false;
                    global.LogMessage($"CreateIndicesonAuditTables(): {sbSql}  failed query: {exc.Message}", Mode.Status);
                    throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.AuditCreateAuditTablesErr"), p_objTable.TableName.ToUpper()), exc);
                }
                //// End : Create Indexes
            }
        }

        private void ParseColumns(StringBuilder sbSql, string[] sColumnArray)
        {
            for (int iColCount = 0; iColCount < sColumnArray.Length; iColCount++)
            {
                if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    //if not last record
                    if (sColumnArray.Length != (iColCount + 1))
                        sbSql.AppendFormat("{0} ASC , ", sColumnArray[iColCount]);
                    //last record
                    else
                        sbSql.AppendFormat("{0} ASC ", sColumnArray[iColCount]);
                }
                else
                {
                    //if not last record
                    if (sColumnArray.Length != (iColCount + 1))
                        sbSql.AppendFormat("{0}, ", sColumnArray[iColCount]);
                    //last record
                    else
                        sbSql.AppendFormat("{0}", sColumnArray[iColCount]);
                }

            }
        }

        internal void DeleteRecHTDataSource()
        {
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("UPDATE HIST_TRACK_DATASOURCE SET ");
            sbSql.Append("DELETED_FLAG = -1 ");
            sbSql.AppendFormat("WHERE DATABASE_ID ={0}", global.RMDatabaseId);
            using DbConnection objDbconnection = DbFactory.GetDbConnection(this.global.ConnectionStrings.HistoryDataSource);
            objDbconnection.Open();
            objDbconnection.ExecuteNonQuery(sbSql.ToString());
            objDbconnection.Close();
        }

        internal void PurgeDatafromTable()
        {
            string sSql;
            string sFromDate;
            string sTodate;
            int iTableId;
            int iRecordId;
            bool bRecordFound = false;
            List<string> lstTableName;
            DbParameter objParamout = null;

            try
            {
                // Get recrod from HIST_TRACK_PURGE and process each record by
                // calling stored procedure.
                sSql = "SELECT * from HIST_TRACK_PURGE WHERE DELETED_FLAG != -1";
                using DbReader objDbReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, sSql);
                while (objDbReader.Read())
                {
                    try
                    {
                        bRecordFound = true;
                        sFromDate = objDbReader.GetString("FROM_DATE");
                        sTodate = objDbReader.GetString("TO_DATE");
                        iTableId = objDbReader.GetInt32("TABLE_ID");

                        //get list of tables because if iTableId =-1 it meand
                        //we have to purge data from each audit tables
                        lstTableName = Common.GetlistOfTableName(iTableId, global);
                        iRecordId = objDbReader.GetInt32("RECORD_ID");
                        PurgeTables(ref sSql, sFromDate, sTodate, lstTableName, ref objParamout);
                        //soft delete the processed record
                        Common.DeleteRecordofPurgeHistory(iRecordId, this.global);

                    }
                    catch (Exception)
                    {
                        global.IsError = true;
                        throw;
                    }
                }
                if (!bRecordFound)
                {
                    global.Log("Claims.Scheduler.HistoryTracking.NoRecordPurge", Mode.Status);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.AuditPurgeDatafromTableErr"), objEx);
            }
        }

        private void PurgeTables(ref string sSql, string sFromDate, string sTodate, List<string> lstTableName, ref DbParameter objParamout)
        {
            //Open connection of Audit database
            using DbConnection objDbConnection = DbFactory.GetDbConnection(this.global.ConnectionStrings.HistoryDataSource);
            objDbConnection.Open();
            DbCommand objCmd = objDbConnection.CreateCommand();

            //Call stored procedure for each table
            foreach (var sTableName in lstTableName)
            {
                sSql = GetPurgeCommand(sFromDate, sTodate, objCmd, ref objParamout, sTableName);
                objCmd.CommandText = sSql;
                objCmd.ExecuteNonQuery();
                ProcessError(objParamout);
                objCmd.Parameters.Clear();
            }
        }

        private string GetPurgeCommand(string sFromDate, string sTodate, DbCommand objCmd, ref DbParameter objParamout, string sTableName)
        {
            string sSql;
            if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {

                sSql = " BEGIN USP_PURGE_HISTTRK_TABLES('" + sTableName + "','" + sFromDate + "','" + sTodate + "'); END;";
            }
            else
            {
                sSql = "USP_PURGE_HISTTRK_TABLES";
                objCmd.CommandText = sSql;
                objCmd.CommandType = CommandType.StoredProcedure;
                CreateParameters(sFromDate, sTodate, objCmd, out objParamout, sTableName);
            }

            return sSql;
        }

        private static void CreateParameters(string sFromDate, string sTodate, DbCommand objCmd, out DbParameter objParamout, string sTableName)
        {
            DbParameter objParam = objCmd.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.DbType = DbType.String;
            objParam.ParameterName = "@sTableName";
            objParam.Value = sTableName;
            objCmd.Parameters.Add(objParam);

            objParam = objCmd.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.DbType = DbType.String;
            objParam.Size = 50;
            objParam.ParameterName = "@sToDate";
            objParam.Value = sTodate;
            objCmd.Parameters.Add(objParam);

            objParam = objCmd.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.DbType = DbType.String;
            objParam.Size = 100;
            objParam.ParameterName = "@sFromDate";
            objParam.Value = sFromDate;
            objCmd.Parameters.Add(objParam);

            objParamout = objCmd.CreateParameter();
            objParamout.Direction = System.Data.ParameterDirection.Output;
            objParamout.DbType = DbType.String;
            objParamout.Size = 500;
            objParamout.ParameterName = "@out_err";
            objCmd.Parameters.Add(objParamout);
        }

        private static void ProcessError(DbParameter objParamout)
        {
            string serr_msg = string.Empty;
            if (objParamout != null)
            {
                serr_msg = objParamout.Value.ToString();
            }

            if (!string.IsNullOrEmpty(serr_msg))
            {
                Exception exception = new Exception(serr_msg);
                throw exception;
            }
        }

        internal void InsertRecHTDataSource()
        {
            int iNumberOfRecord;
            StringBuilder sbSql = new StringBuilder();

            try
            {
                Common.GetConnStrElements(out string sUserId, out string sPassword, out string sServer, this.global.ClaimsDBConnstring);
                global.LogMessage($"Autdit.GetConnStrElements() userid ={(string.IsNullOrEmpty(sUserId) ? string.Empty : sUserId)} pwd ={(string.IsNullOrEmpty(sPassword) ? string.Empty : sPassword)} claimsdbconn ={(string.IsNullOrEmpty(this.global.ClaimsDBConnstring) ? string.Empty : this.global.ClaimsDBConnstring)}", Mode.Status);
                sUserId = RMCryptography.EncryptString(sUserId);
                sPassword = RMCryptography.EncryptString(sPassword);


                sbSql.Append("SELECT COUNT(*) FROM HIST_TRACK_DATASOURCE ");
                sbSql.AppendFormat("WHERE DATABASE_ID ={0}", this.global.RMDatabaseId);
                iNumberOfRecord = Conversion.CastToType<int>(DbFactory.ExecuteScalar(this.global.ConnectionStrings.HistoryDataSource, sbSql.ToString()).ToString(), out _);

                DbWriter writer = DbFactory.GetDbWriter(this.global.ConnectionStrings.HistoryDataSource);
                writer.Tables.Add("HIST_TRACK_DATASOURCE");
                writer.Fields.Add("DATABASE_NAME", global.RMDatabaseName);
                writer.Fields.Add("DSN", global.DSN);
                writer.Fields.Add("DATABASE_TYPE", Convert.ToInt32(global.DatabaseType));
                writer.Fields.Add("DELETED_FLAG", 0);
                writer.Fields.Add("RM_USERID", sUserId);
                writer.Fields.Add("RM_PASSWORD", sPassword);
                writer.Fields.Add("SERVER_NAME", sServer);

                if (iNumberOfRecord > 0)
                {
                    writer.Where.Add($"DATABASE_ID ={global.RMDatabaseId}");
                }
                else
                {
                    writer.Fields.Add("DATABASE_ID", global.RMDatabaseId);
                }

                writer.Execute();
            }
            catch (Exception ex)
            {
                global.LogMessage($"Audit.InsertRecordHTDataSource(){ex.Message}", Mode.Error);
                throw;
            }

        }
    }
}
