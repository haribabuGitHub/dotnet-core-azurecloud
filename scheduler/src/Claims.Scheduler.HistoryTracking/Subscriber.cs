namespace Claims.Scheduler.HistoryTrackingScheduler
{
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Settings;
    using Claims.Scheduler.HistoryTrackingScheduler.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    class Subscriber
    {
        private readonly AppGlobal global;
        public Subscriber(AppGlobal global) => this.global = global;

        /// <summary>
        /// This function enable supplemental logging of Table
        /// </summary>
        /// <param name="sTableName"></param>
        internal void EnableSuppLogging(string sTableName)
        {
            StringBuilder sbSql;
            using DbConnection objDbConnection = DbFactory.GetDbConnection(global.ClaimsDBConnstring);
            objDbConnection.Open();
            using DbCommand objCmd = objDbConnection.CreateCommand();
            sbSql = new StringBuilder();
            sbSql.Append("ALTER TABLE ");
            sbSql.Append(sTableName);
            sbSql.Append(" ADD SUPPLEMENTAL LOG DATA (ALL) COLUMNS");
            objCmd.CommandText = sbSql.ToString();
            objCmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Get list of tables which would be processed.
        /// </summary>
        /// <param name="bCDCProcess">true : CDC process 
        ///                           false : Populat Audit Table</param>
        /// <returns></returns>
        internal List<Table> GetListofTables(bool bCDCProcess)
        {
            string sSQL;
            string sTableName;
            int iTableId;
            bool bCDCEnabled;
            bool bCreatedTable;
            Table objTable;
            List<Table> lstTableList;

            try
            {
                lstTableList = new List<Table>();
                if (bCDCProcess)
                {   //fetch tables which needs to be orcessed
                    sSQL = "SELECT TABLE_NAME,TABLE_ID,ENABLED_FLAG,CREATED_TABLE_FLAG FROM HIST_TRACK_TABLES WHERE UPDATED_FLAG = -1 ";
                }
                else
                {   //fetch tables for which data would be populated in Audit tables
                    sSQL = "SELECT TABLE_NAME,TABLE_ID,ENABLED_FLAG,CREATED_TABLE_FLAG FROM HIST_TRACK_TABLES WHERE CREATED_TABLE_FLAG = -1 AND (ENABLED_FLAG=-1 OR (ENABLED_FLAG =0 AND UPDATED_FLAG = -1)) ";
                }

                using DbReader objDbReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, sSQL);
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {

                        sTableName = objDbReader.GetString("TABLE_NAME");
                        iTableId = objDbReader.GetInt32("TABLE_ID");
                        bCDCEnabled = objDbReader.GetBoolean("ENABLED_FLAG");
                        bCreatedTable = objDbReader.GetBoolean("CREATED_TABLE_FLAG");
                        objTable = new Table(sTableName, iTableId, bCDCEnabled, bCreatedTable, this.global);
                        lstTableList.Add(objTable);
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {

                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetListofTablesErr"), objEx);
            }

            return lstTableList;
        }

        /// <summary>
        /// Get CDC flag status
        /// </summary>
        /// <param name="p_bHistTrackEnable">Enable Falg </param>
        /// <param name="p_bHistTrackStatus">Status Flag</param>
        internal void GetCDCFlagStatus(ref bool p_bHistTrackEnable, ref bool p_bHistTrackStatus)
        {
            try
            {
                using DbReader objReader = DbFactory.ExecuteReader(global.ClaimsDBConnstring, $"SELECT PARM_NAME, STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME IN ('HIST_TRACK_ENABLE', 'HIST_TRACK_STATUS')");
                while (objReader.Read())
                {
                    if (objReader.GetString("PARM_NAME") == "HIST_TRACK_ENABLE")
                    {
                        p_bHistTrackEnable = objReader.GetBoolean("STR_PARM_VALUE");
                    }
                    else
                    {
                        p_bHistTrackStatus = objReader.GetBoolean("STR_PARM_VALUE");
                    }
                }
            }
            catch (Exception objExc)
            {

                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.SubscriberGetCDCFlagStatusError"), objExc);
            }
        }


        /// <summary>
        /// set CDC flag status
        /// </summary>
        /// <param name="p_sFlagName">Flag Name</param>
        /// <param name="p_bValue">True/False</param>
        internal void SetCDCFlagStatus(string p_sFlagName, bool p_bValue)
        {
            SysSettings objSys;

            try
            {
                objSys = new SysSettings(global.ClaimsDBConnstring, global.ClientId, global.ConfigJson, global.ConnectionStrings);

                switch (p_sFlagName)
                {
                    case "HIST_TRACK_ENABLE":
                        objSys.HistTrackEnable = p_bValue;
                        break;
                    case "HIST_TRACK_STATUS":
                        objSys.HistTrackStatus = p_bValue;
                        break;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {

                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.SubscriberSetCDCFlagStatusErr"), objEx);
            }

        }


        /// <summary>
        /// Set Table flags
        /// </summary>
        /// <param name="p_sFlagName">flag name</param>
        /// <param name="p_iTableID">Table id</param>
        /// <param name="p_bValue">true/false</param>
        internal void SetTableFlagStatus(string p_sFlagName, int p_iTableID, bool p_bValue)
        {

            StringBuilder sbSql;
            DbConnection objDbConn = null;

            try
            {
                objDbConn = DbFactory.GetDbConnection(global.ClaimsDBConnstring);
                objDbConn.Open();
                sbSql = new StringBuilder();
                if (p_bValue)
                {
                    sbSql.AppendFormat("UPDATE HIST_TRACK_TABLES SET {0} = -1 ", p_sFlagName);

                }
                else
                {
                    sbSql.AppendFormat("UPDATE HIST_TRACK_TABLES SET {0} = 0 ", p_sFlagName);
                }

                //where condition on table id
                if (p_iTableID != 0)
                {
                    sbSql.AppendFormat(" WHERE  TABLE_ID = {0}", p_iTableID);
                }
                objDbConn.ExecuteNonQuery(sbSql.ToString());
                objDbConn.Close();

            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {

                throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.SubscriberSetTableFlagStatusErr"), p_sFlagName, p_iTableID), objEx);
            }

            finally
            {
                if (objDbConn != null)
                    objDbConn.Close();
            }
        }


        /// <summary>
        /// Delete record from HIST_TRACK_COLUMNS
        /// for column id of specific table.
        /// </summary>
        /// <param name="p_objTable">table object</param>

        internal void PurgeHistTrackClmns(Table p_objTable)
        {
            string columns = Common.ConcatenateColumnsId(p_objTable);

            if (!string.IsNullOrEmpty(columns))
            {
                DbFactory.ExecuteNonQuery(global.ClaimsDBConnstring, $"DELETE FROM HIST_TRACK_COLUMNS WHERE COLUMN_ID IN ({columns})");
            }
        }
    }
}
