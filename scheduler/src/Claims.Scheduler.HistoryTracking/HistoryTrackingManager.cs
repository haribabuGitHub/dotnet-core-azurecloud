namespace Claims.Scheduler.HistoryTrackingScheduler
{
    using Claims.Db;
    using Claims.Scheduler.HistoryTrackingScheduler.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Data;
    using System.Data.SqlClient;
    using Microsoft.Practices.EnterpriseLibrary.Data;
    using Claims.Common;
    using Claims.ExceptionTypes;

    public class HistoryTrackingManager
    {
        bool m_bHistTrackEnable = false;
        bool m_bHistTrackStatus = false;
        private readonly AppGlobal global;

        public HistoryTrackingManager(AppGlobal global) => this.global = global;

        #region Internal Method

        /// <summary>
        /// This function is the entry point of 
        /// CDC setup
        /// </summary>
        internal void ProcessCDCSetup()
        {
            Publisher objPublisher;
            Subscriber objSubscriber;
            Audit objAudit;
            List<Table> lstTableList;

            try
            {
                objPublisher = new Publisher(this.global);
                objSubscriber = new Subscriber(this.global);
                objAudit = new Audit(this.global);
                objSubscriber.GetCDCFlagStatus(ref m_bHistTrackEnable, ref m_bHistTrackStatus);

                //// list of tables which has to be processed. Only those tables would be processed 
                //// which has its updated flag = -1
                lstTableList = objSubscriber.GetListofTables(true);

                //CDC Enable flag is on
                if (m_bHistTrackEnable)
                {

                    //// Start :Enable CDC on Database level
                    //// CDC is enabled first time if m_bHistTrackEnable =-1 and m_bHistTrackStatus =0
                    if (!m_bHistTrackStatus)
                    {
                        EnableCDCDbLevel(objPublisher, objSubscriber, objAudit);
                    }
                    //// End :Enable CDC on Database level

                    //// Start :Enable or Disable CDC on Table level

                    if (lstTableList.Count > 0)
                    {
                        if (this.global.IsError)
                        {
                            this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerProcessAborted", Mode.Error);
                            throw new RMAppException(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerCDCProcessAborted"));
                        }

                        EnableDisableCDCTableLevel(objPublisher, objSubscriber, objAudit, lstTableList);

                        //Change the data retention criteria of 'changetable'.
                        //CDC create a clean up job which delete data from 'changetable'
                        //on the basis of retention criteria. By default retention period is 3 days in sql. It
                        //means data which are older than 3 days would get deleted sp_cdc_enable_table cleanup job. Using ChangeRetentionCriteria()
                        //function we change this retention criteria to 8 days.
                        objPublisher.ChangeRetentionCriteria();
                    }
                    //End :Enable or Disable CDC on Table level
                }


                //Start:Disable CDC on DB level
                //CDC Enable flag is off               
                if (!m_bHistTrackEnable && m_bHistTrackStatus)
                {
                    try
                    {
                        DisableCDCDbLevel(objPublisher, objSubscriber, objAudit, lstTableList);

                    }
                    catch (Exception)
                    {
                        global.Log("Claims.Scheduler.HistoryTracking.CDCManagerDisableCDCErr", Mode.Error);
                        global.IsError = true;
                        throw;
                    }
                }
                //End:Disable CDC on DB level         
            }

            catch (Exception)
            {
                global.IsError = true;
                throw;
            }

        }

        private void DisableCDCDbLevel(Publisher objPublisher, Subscriber objSubscriber, Audit objAudit, List<Table> lstTableList)
        {
            if (global.IsError)
            {

                global.Log("Claims.Scheduler.HistoryTracking.CDCManagerProcessAborted", Mode.Error);
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerCDCProcessAborted"));
            }

            global.Log("Claims.Scheduler.HistoryTracking.CDCManagerDisableCDCMsg", Mode.Status);


            if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                //First disabling CDC on each table,then on database level
                foreach (Table objTable in lstTableList)
                {

                    objPublisher.AbortTableInstantiation(objTable.TableName);
                    objPublisher.DropChangeTable(objTable.TableName);
                    //reset  UPDATED_FLAG  and ENABLED_FLAG of Table
                    objSubscriber.SetTableFlagStatus("UPDATED_FLAG", objTable.TableId, false);
                    objSubscriber.SetTableFlagStatus("ENABLED_FLAG", objTable.TableId, false);
                    objSubscriber.PurgeHistTrackClmns(objTable);
                }

                objPublisher.DropChangeSet();
            }
            else
            {
                //First disabling CDC on each table,then on database level
                foreach (Table objTable in lstTableList)
                {
                    objPublisher.DropChangeTable(objTable.TableName);
                    //reset  UPDATED_FLAG  and ENABLED_FLAG of Table
                    objSubscriber.SetTableFlagStatus("UPDATED_FLAG", objTable.TableId, false);
                    objSubscriber.SetTableFlagStatus("ENABLED_FLAG", objTable.TableId, false);
                    objSubscriber.PurgeHistTrackClmns(objTable);

                }
                objPublisher.DisableCDC();
            }
            //Reset HIST_TRACK_STATUS flag after full disable of CDC
            objSubscriber.SetCDCFlagStatus("HIST_TRACK_STATUS", false);
            objAudit.DeleteRecHTDataSource();
        }

        private void EnableDisableCDCTableLevel(Publisher objPublisher, Subscriber objSubscriber, Audit objAudit, List<Table> lstTableList)
        {
            //Start foreach 
            foreach (Table objTable in lstTableList)
            {
                try
                {
                    this.global.LogMessage(String.Format($"{this.global.GlobalString("Claims.Scheduler.HistoryTracking.ProcessTableInfo")}", objTable.TableName), Mode.Status);

                    //// Start: Enable CDC on table level
                    //// Creating a new setup or in case of edit, drop existing
                    //// setup and create new setup
                    //// It will require new setup if updated flag=-1 , enabled flag =-1 and column count >0
                    if (objTable.IsCDCEnabled && objTable.ColoumnList.Count > 0)
                    {
                        EnableCDCTableLevel(objPublisher, objSubscriber, objAudit, objTable);
                    }

                    //// End : Enable CDC on table level
                    //// Start: Disable CDC on table level
                    if (!objTable.IsCDCEnabled)
                    {
                        DisableCDCTableLevel(objPublisher, objTable);
                    }
                    //// End : Disable CDC on table level

                    //// After successfull processing of table
                    //// reset  UPDATED_FLAG of Table
                    objSubscriber.SetTableFlagStatus("UPDATED_FLAG", objTable.TableId, false);
                }
                catch (Exception)
                {

                    global.LogMessage(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerTableProcessErr"), objTable.TableName.ToUpper()), Mode.Error);
                    global.IsError = true;
                    throw;
                }
            }//End  foreach 
        }

        private void DisableCDCTableLevel(Publisher objPublisher, Table objTable)
        {
            //drop existing setup
            if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                objPublisher.AbortTableInstantiation(objTable.TableName);
                objPublisher.DropChangeTable(objTable.TableName);
            }
            else
            {
                objPublisher.DropChangeTable(objTable.TableName);
            }
        }

        private void EnableCDCTableLevel(Publisher objPublisher, Subscriber objSubscriber, Audit objAudit, Table objTable)
        {
            if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                //// Create Permanent Audit Table if it does not exist
                if (!objTable.IsTableCreated)
                {
                    objAudit.CreateAuditTables(objTable);
                    objSubscriber.SetTableFlagStatus("CREATED_TABLE_FLAG", objTable.TableId, true);
                }

                //// drop existing setup and create new setup
                objPublisher.AbortTableInstantiation(objTable.TableName);
                objSubscriber.EnableSuppLogging(objTable.TableName);
                objPublisher.InstantiateSourceTable(objTable.TableName);
                objPublisher.CreateChangeTable(objTable);
            }
            else
            {
                //// Create Permanent Audit Table if it does not exist
                if (!objTable.IsTableCreated)
                {
                    objAudit.CreateAuditTables(objTable);
                    ////Set Created flag =-1 after creating Audit table.
                    objSubscriber.SetTableFlagStatus("CREATED_TABLE_FLAG", objTable.TableId, true);
                }

                //// drop existing setup and               
                //// create new setup
                objPublisher.CreateChangeTable(objTable);
            }
        }

        private void EnableCDCDbLevel(Publisher objPublisher, Subscriber objSubscriber, Audit objAudit)
        {
            if (this.global.IsError)
            {
                this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerProcessAborted", Mode.Error);
                throw new RMAppException(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerCDCProcessAborted"));
            }
            try
            {
                this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerEnableInit", Mode.Status);

                if (!IsCDCEnabled())
                {
                    objPublisher.EnableCDC();
                }
                objAudit.InsertRecHTDataSource();
                m_bHistTrackStatus = true;

                //// After processing of first time, set the HIST_TRACK_STATUS flag
                objSubscriber.SetCDCFlagStatus("HIST_TRACK_STATUS", m_bHistTrackStatus);
            }
            catch (Exception)
            {
                this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerEnableErr", Mode.Error);
                this.global.IsError = true;
                throw;
            }
        }

        public bool IsCDCEnabled()
        {
            bool isCDCEnabled = false;
            try
            {
                using DbReader objReader = DbFactory.ExecuteReader(global.ClaimsDBConnstring, $"select is_cdc_enabled from sys.databases where name = '" + global.RMDatabaseName + "'");
                while (objReader.Read())
                {
                    isCDCEnabled = objReader.GetBoolean("is_cdc_enabled");
                }
            }
            catch (Exception)
            {
                this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerEnableErr", Mode.Error);
                this.global.IsError = true;
                throw;
            }
            return isCDCEnabled;
        }

        /// <summary>
        /// This function populate all the data from 
        /// change tables to permanent history tracking tables
        /// </summary>
        internal void PopulateAuditTables()
        {
            List<Table> lstTableList;
            Subscriber objSubscriber;
            string sSql;
            int iMaxNumRecordToRead;
            int iMaxNumRecordToWrite;

            try
            {
                objSubscriber = new Subscriber(this.global);
                //Get CDC Flags status
                objSubscriber.GetCDCFlagStatus(ref m_bHistTrackEnable, ref m_bHistTrackStatus);
                //Data will be populated only if HistTrackStatus =true
                if (m_bHistTrackStatus)
                {
                    global.Log("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataInit", Mode.Status);
                    //Maximum number of records retrieved in one read
                    iMaxNumRecordToRead = Conversion.CastToType<int>(RMConfigurationManager.GetAppkeys("MaxNumRecordToRead", global.ClaimsDBConnstring, global.ClientId, this.global.ConfigJson), out bool m_blnSuccess);
                    //Maximum number of record to be inserted in one trasaction
                    iMaxNumRecordToWrite = Conversion.CastToType<int>(RMConfigurationManager.GetAppkeys("MaxNumRecordToWrite", global.ClaimsDBConnstring, global.ClientId, this.global.ConfigJson), out m_blnSuccess);
                    //get list of table for which we have to poulate data 
                    //from change table to permanent audit table
                    lstTableList = objSubscriber.GetListofTables(false);

                    if (lstTableList.Count > 0)
                    {
                        bool bCommandColumnExists = false;
                        string strCdcTableName = string.Empty;
                        string strQry = string.Empty;
                        if (global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                        {
                            strCdcTableName = string.Format("HIST_{0}_CT", lstTableList[0].TableName);
                            strQry = string.Format("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '__$COMMAND_ID'", strCdcTableName);
                            bCommandColumnExists = Convert.ToInt32(DbFactory.ExecuteScalar(global.ClaimsDBConnstring, strQry.ToString())) > 0;
                        }

                        foreach (Table objTable in lstTableList)
                        {
                            try
                            {
                                global.LogMessage(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.ProcessHistTrackTableInfo"), objTable.TableName), Mode.Status);

                                //// get SELECT sql statement using which we will retrive data from change table
                                sSql = Common.GetSourceDataSql(objTable, iMaxNumRecordToRead, bCommandColumnExists, this.global);
                                ExecuteAuditSql(sSql, iMaxNumRecordToWrite, bCommandColumnExists, objTable);
                            }
                            catch (Exception)
                            {
                                global.IsError = true;
                                throw;
                            }
                        }//End foreach
                    }//End if
                }

            }
            catch (Exception)
            {
                global.IsError = true;
                throw;
            }
        }

        private void ExecuteAuditSql(string sSql, int iMaxNumRecordToWrite, bool bCommandColumnExists, Table objTable)
        {
            if (!string.IsNullOrEmpty(sSql))
            {
                if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    PopulateOraData(sSql, objTable);
                }
                else
                {
                    PopulateSqlData(sSql, objTable, iMaxNumRecordToWrite, bCommandColumnExists);
                }
            }
        }

        /// <summary>
        /// Purge Data from Audit tables
        /// </summary>
        internal void PurgeDataFromAuditTables()
        {
            Audit objAudit;
            try
            {
                if (!global.IsError)
                {
                    global.Log("Claims.Scheduler.HistoryTracking.CDCManagerPurgeDataInit", Mode.Status);
                    objAudit = new Audit(global);
                    global.Log("Claims.Scheduler.HistoryTracking.CDCManagerPurgeTableData", Mode.Status);
                    objAudit.PurgeDatafromTable();
                }
            }
            catch (Exception)
            {
                global.IsError = true; throw;
            }
        }

        /// <summary>
        /// Rebuild History Tracking.
        /// </summary>
        internal void RebuildHistoryTracking()
        {
            Publisher objPublisher;
            Subscriber objSubscriber;
            List<Table> lstTableList;

            objPublisher = new Publisher(this.global);
            objSubscriber = new Subscriber(this.global);

            objSubscriber.GetCDCFlagStatus(ref m_bHistTrackEnable, ref m_bHistTrackStatus);

            if (m_bHistTrackEnable)
            {
                //Tables which are already selected for cdc.
                lstTableList = objSubscriber.GetListofTables(false);
                global.Log("Claims.Scheduler.HistoryTracking.CDCRebuildHistoryTrackingStartMsg", Mode.Status);
                //Setting initial status
                objSubscriber.SetCDCFlagStatus("HIST_TRACK_ENABLE", true);
                objSubscriber.SetCDCFlagStatus("HIST_TRACK_STATUS", false);
                DisableCDCDbLevelForRebuild(objPublisher, objSubscriber, lstTableList);
                ProcessCDCSetup();
                global.Log("Claims.Scheduler.HistoryTracking.CDCRebuildHistoryTrackingEndMsg", Mode.Status);
            }
            else
            {
                global.Log("Claims.Scheduler.HistoryTracking.CDCNotEnabledRebuildHistoryTrackingAborted", Mode.Status);
            }
        }
        #endregion

        #region Private Method

        /// <summary>
        /// Poulate Data from change table to 
        /// Audit table for Sql database
        /// </summary>
        /// <param name="sSourceSql">sql statemant to retrieve data</param>
        /// <param name="objTable">table Object</param>
        /// <param name="iMaxNumRecordToWrite">Maximun number of record in one batch of bulkcopy</param>
        private void PopulateSqlData(string sSourceSql, Table objTable, int iMaxNumRecordToWrite, bool bCommandColumnExists)
        {
            DataTable sourceDataTable;
            DataColumn dcol;
            string strDestTableName;
            int iRecordCount;

            Database adminDB = ADODbFactory.CreateDatabase(this.global.ClaimsAdminConnstring);
            Database historyDB = ADODbFactory.CreateDatabase(this.global.ConnectionStrings.HistoryDataSource);
            //Permanent Audit table name
            strDestTableName = string.Format("{0}_HIST_{1}", objTable.TableName, this.global.RMDatabaseId.ToString());
            // start loop
            do
            {
                //Inialize DataTable and add one auto incremented DataColumn named 'RECORD_ID'
                // Auto increment value would be start from Max Record_Id +1 of the permanent
                //audit table
                sourceDataTable = new DataTable();
                dcol = new DataColumn("RECORD_ID", typeof(System.Int32))
                {
                    AutoIncrement = true,
                    AutoIncrementSeed = GetMaxRecordId(strDestTableName) + 1
                };
                sourceDataTable.Columns.Add(dcol);

                //Fetch Data from CDC change tables
                System.Data.Common.DbDataAdapter objSourceAd = adminDB.GetDataAdapter();

                //Initialize auto command builder. This command builder will be used to
                //create delete commands to delete data form change table
                System.Data.Common.DbCommandBuilder SqlSourceCmdBdr = adminDB.DbProviderFactory.CreateCommandBuilder();
                SqlSourceCmdBdr.DataAdapter = objSourceAd;

                //create source dbcommand 
                System.Data.Common.DbCommand objSourceCommand = adminDB.GetSqlStringCommand(sSourceSql);
                objSourceCommand.Connection = adminDB.CreateConnection();
                objSourceAd.SelectCommand = objSourceCommand;

                //Fill data into DataTable
                objSourceAd.Fill(sourceDataTable);
                iRecordCount = sourceDataTable.Rows.Count;

                //Start : Populate Data into Audit Tables
                //Begin Transaction for BulkCopy
                using SqlConnection objHistSqlConn = historyDB.CreateConnection() as SqlConnection;
                if (objHistSqlConn.State != ConnectionState.Open)
                    objHistSqlConn.Open();
                using SqlTransaction objHistTran = objHistSqlConn.BeginTransaction("HistTransaction");
                SqlBulkCopy objSqlBulkCopy = null;

                try
                {
                    objSqlBulkCopy = new SqlBulkCopy(objHistSqlConn, SqlBulkCopyOptions.KeepIdentity, objHistTran);
                    MapColumnsAuditSql(bCommandColumnExists, sourceDataTable, objSqlBulkCopy);
                    objSqlBulkCopy.DestinationTableName = String.Format("{0}_HIST_{1}", objTable.TableName.ToUpper(), this.global.RMDatabaseId);
                    objSqlBulkCopy.BatchSize = iMaxNumRecordToWrite;
                    objSqlBulkCopy.WriteToServer(sourceDataTable);
                    //End : Populate Data into Audit Tables
                    //// Start :Delete data from CDC Change tables.
                    //// First remove "OPERATION" column from DataTable because
                    //there is no such physical column in change table
                    sourceDataTable.Columns.Remove("OPERATION");
                    GenerateDeleteSql(sourceDataTable);

                    using (System.Data.Common.DbConnection sqlAdminConn = objSourceCommand.Connection)
                    {
                        if (sqlAdminConn.State != ConnectionState.Open)
                        {
                            sqlAdminConn.Open();
                        }
                        System.Data.Common.DbTransaction objAdminTrans = sqlAdminConn.BeginTransaction();
                        objSourceCommand.Transaction = objAdminTrans;
                        try
                        {
                            objSourceCommand.CommandText = "DELETE " + sSourceSql[sSourceSql.IndexOf(" FROM ")..];
                            objSourceCommand.ExecuteNonQuery();
                            //// Commit Admin Transaction
                            objAdminTrans.Commit();
                        }
                        catch (Exception objEx)
                        {
                            objAdminTrans.Rollback();
                            throw new RMAppException(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper()), objEx);
                        }
                    }
                    //// End :Delete data from CDC Change tables.
                    objHistTran.Commit();
                }
                catch (Exception objEx)
                {
                    objHistTran.Rollback();
                    this.global.Log(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper(), objTable.TableName.ToUpper()), Mode.Error);
                    throw new RMAppException(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper()), objEx);
                }
                finally
                {
                    dcol.Dispose();
                    sourceDataTable.Dispose();
                    objSqlBulkCopy.Close();
                }
            }
            while (iRecordCount > 0);//// Exit loop if number of fetched record from change table is zero
        }

        private static void GenerateDeleteSql(DataTable sourceDataTable)
        {
            //// generating delete command automatically
            foreach (DataRow dr in sourceDataTable.Rows)
            {
                dr.Delete();
            }
        }

        private static void MapColumnsAuditSql(bool bCommandColumnExists, DataTable sourceDataTable, SqlBulkCopy objSqlBulkCopy)
        {
            //Mapping columns of Datatable to permanent audit table columns.
            //Skip mapping of Column __$start_lsn , __$seqval and __$operation because there is no such columns in Audit table
            //These three columns make primary key for DataTable
            foreach (DataColumn Dcol in sourceDataTable.Columns)
            {
                if (Dcol.ColumnName.ToLower() != "__$start_lsn" && Dcol.ColumnName.ToLower() != "__$seqval" && Dcol.ColumnName.ToLower() != "__$operation" && bCommandColumnExists && Dcol.ColumnName.ToLower() != "__$command_id")
                {
                    SqlBulkCopyColumnMapping objSqlmapping = new SqlBulkCopyColumnMapping(Dcol.ColumnName.ToUpper(), Dcol.ColumnName.ToUpper());
                    objSqlBulkCopy.ColumnMappings.Add(objSqlmapping);
                }
            }
        }

        /// <summary>
        /// Poulate Data from change table to 
        /// Audit table for Oracle database
        /// </summary>
        /// <param name="sSourceSql">sql statemant to retrieve data</param>
        /// <param name="sRMADMinConn">ChangeTable database connection string</param>
        /// <param name="sHistoryTrackConn">Audit database connection string</param>
        /// <param name="objTable">table Object</param>
        private void PopulateOraData(string sSourceSql, Table objTable)
        {
            string strDestTableName;
            int iRecordCount;

            Database adminDB = ADODbFactory.CreateDatabase(this.global.ClaimsAdminConnstring);
            Database historyDB = ADODbFactory.CreateDatabase(this.global.ConnectionStrings.HistoryDataSource);//Add clientId by kuladeep for Cloud Jira-1124

            //Permanent Audit table name
            strDestTableName = string.Format("{0}_HIST_{1}", objTable.TableName, this.global.RMDatabaseId.ToString());

            do
            {
                //Inialize DataTable and add one auto incremented DataColumn named 'RECORD_ID'
                // Auto increment value would be start from Max Record_Id +1 of the permanent
                //audit table
                DataTable sourceDataTable = new DataTable();
                DataColumn dcol = new DataColumn("RECORD_ID", typeof(Int32)) { AutoIncrement = true, AutoIncrementSeed = GetMaxRecordId(strDestTableName) + 1 };
                sourceDataTable.Columns.Add(dcol);

                //create DbDataAdapter 
                System.Data.Common.DbDataAdapter objSourceAd = adminDB.GetDataAdapter();

                //Create source dbcommand builder. This command builder will be used to
                //create delete commands to delete data form change table
                System.Data.Common.DbCommandBuilder objSourceCmdBdr = adminDB.DbProviderFactory.CreateCommandBuilder();
                objSourceCmdBdr.DataAdapter = objSourceAd;

                //create source dbcommand 
                System.Data.Common.DbCommand objSourceCommand = adminDB.GetSqlStringCommand(sSourceSql);
                objSourceCommand.Connection = adminDB.CreateConnection();
                objSourceAd.SelectCommand = objSourceCommand;

                //Fill data into DataTable
                objSourceAd.Fill(sourceDataTable);
                iRecordCount = sourceDataTable.Rows.Count;

                //Start : Populate Data into Audit Tables

                StringBuilder sbColumnsList = MapColumnsForAuditOra(sourceDataTable);
                // select query to get schema of audit table in histDataTable DataTable
                string sSql = string.Format("SELECT {0} FROM {1} WHERE 0=1", sbColumnsList.ToString().TrimEnd(','), strDestTableName);
                DataTable histDataTable = new DataTable();

                //create DbDataAdapter for historytracking db
                System.Data.Common.DbDataAdapter objHistAd = historyDB.GetDataAdapter();

                //Create history tracking dbcommand builder. This command builder will be used to
                //create insert commands to insert new records in permanent history tracking table form change table
                System.Data.Common.DbCommandBuilder objHistCmdBdr = historyDB.DbProviderFactory.CreateCommandBuilder();
                objHistCmdBdr.DataAdapter = objHistAd;

                //create history tracking dbcommand
                System.Data.Common.DbCommand objHistCommand = historyDB.GetSqlStringCommand(sSql);
                objHistCommand.Connection = historyDB.CreateConnection();
                objHistAd.SelectCommand = objHistCommand;

                objHistAd.Fill(histDataTable);

                //Transfer all the data from Source DataTable(sourceDataTable) to Audit DataTable(histDataTable)
                histDataTable.Merge(sourceDataTable, true, MissingSchemaAction.Ignore);

                //Change the RowState of each row to Added so that on update of adaptor
                UpdateTableStatus(histDataTable);

                //Begin Audit transaction

                using System.Data.Common.DbConnection oraHistoryConn = objHistCommand.Connection;
                if (oraHistoryConn.State != ConnectionState.Open)
                {
                    oraHistoryConn.Open();
                }//if

                System.Data.Common.DbTransaction objHistTran = oraHistoryConn.BeginTransaction();

                try
                {
                    objHistAd.Update(histDataTable);

                    //End : Populate Data into Audit Tables
                    //Start :Delete data from CDC Change tables.

                    //First remove "OPERATION" column from DataTable because
                    //there is no such physical column in change table
                    sourceDataTable.Columns.Remove("OPERATION");
                    GenerateDeleteOra(sourceDataTable);

                    using (System.Data.Common.DbConnection oraAdminConn = objSourceCommand.Connection)
                    {
                        if (oraAdminConn.State != ConnectionState.Open)
                        {
                            oraAdminConn.Open();
                        }//if
                        System.Data.Common.DbTransaction objAdminTrans = oraAdminConn.BeginTransaction();

                        try
                        {
                            objSourceAd.Update(sourceDataTable);

                            //Commit Admin Transaction
                            objAdminTrans.Commit();
                        }
                        catch (Exception objEx)
                        {
                            objAdminTrans.Rollback();
                            throw new RMAppException(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper()), objEx);
                        }
                    }//using

                    //Commit Audit transaction
                    objHistTran.Commit();
                }
                catch (Exception objEx)
                {
                    objHistTran.Rollback();
                    this.global.Log(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper()), Mode.Error);
                    throw new RMAppException(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.CDCManagerPopulateDataErr"), objTable.TableName.ToUpper()), objEx);
                }//catch
                finally
                {
                    //Clean up the DataTable objects before the next iteration of the loop
                    sourceDataTable.Dispose();
                    histDataTable.Dispose();
                    dcol.Dispose();
                }//finally
                 //using

            }//do
            while (iRecordCount > 0);//Exit loop if number of fetched record from change table is zero
        }

        private static void GenerateDeleteOra(DataTable sourceDataTable)
        {
            //generating delete command automatically
            foreach (DataRow dr in sourceDataTable.Rows)
            {
                dr.Delete();
            }
        }

        private static void UpdateTableStatus(DataTable histDataTable)
        {
            //all the rows get inserted into Audit table.
            foreach (DataRow drHist in histDataTable.Rows)
            {
                drHist.SetAdded();
            }//foreach
        }

        private static StringBuilder MapColumnsForAuditOra(DataTable sourceDataTable)
        {
            //generating list of columns for which we are poulating data in Audit tables.

            StringBuilder sbColumnsList = new StringBuilder();
            foreach (DataColumn Dcol in sourceDataTable.Columns)
            {
                if (Dcol.ColumnName.ToUpper() != "RSID$" && Dcol.ColumnName.ToUpper() != "OPERATION$")
                {

                    sbColumnsList.AppendFormat("{0},", Dcol.ColumnName.ToUpper());
                }
            }

            return sbColumnsList;
        }


        /// <summary>
        /// Get Max RECORD_ID of Audit table
        /// </summary>
        /// <param name="p_sTableName">Table Name</param>
        /// <returns>MAX(RECORD_ID)</returns>
        private int GetMaxRecordId(string p_sTableName)
        {
            int iMaxRecord;
            StringBuilder sbSql;
            try
            {
                sbSql = new StringBuilder();
                sbSql.AppendFormat("SELECT MAX(RECORD_ID) FROM {0}", p_sTableName);
                using DbReader objDbReader = DbFactory.ExecuteReader(this.global.ConnectionStrings.HistoryDataSource, sbSql.ToString());

                if (objDbReader.Read())
                {
                    iMaxRecord = objDbReader.GetInt32(0);
                }
                else
                {
                    iMaxRecord = 1;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(string.Format(this.global.GlobalString("Claims.Scheduler.HistoryTracking.AuditGetMaxRecordIdErr"), p_sTableName.ToUpper()), objEx);
            }

            return iMaxRecord;
        }

        private void DisableCDCDbLevelForRebuild(Publisher objPublisher, Subscriber objSubscriber, List<Table> lstTableList)
        {
            if (global.IsError)
            {
                global.Log("Claims.Scheduler.HistoryTracking.CDCRebuildProcessAborted", Mode.Error);
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CDCRebuildProcessAborted"));
            }

            //First disabling CDC on each table,then on database level
            foreach (Table objTable in lstTableList)
            {
                global.LogMessage(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.CDCDisableProcessTablemsg"), objTable.TableName.ToUpper()), Mode.Status);
                objPublisher.DropChangeTable(objTable.TableName);
                objSubscriber.SetTableFlagStatus("UPDATED_FLAG", objTable.TableId, true);
            }

            global.Log("Claims.Scheduler.HistoryTracking.CDCManagerDisableCDCMsg", Mode.Status);
            objPublisher.DisableCDC();
        }
        #endregion

    }
}
