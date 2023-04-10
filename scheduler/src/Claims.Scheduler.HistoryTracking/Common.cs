namespace Claims.Scheduler.HistoryTrackingScheduler
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Scheduler.HistoryTrackingScheduler.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;

    public static class Common
    {
        public static DateTime DbServerTime { get; set; }
        #region Internal Method

        /// <summary>
        /// Get User Id and Password from Connection
        /// string.
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        /// <param name="p_sUId">User Id</param>
        /// <param name="p_sPwd">Password</param>
        internal static void GetUIdPwdFromConString(string p_sConnString, ref string p_sUId, ref string p_sPwd, AppGlobal global)
        {
            int iPos1;
            int iPos2;

            try
            {
                if (string.IsNullOrEmpty(p_sConnString))
                {
                    p_sUId = String.Empty;
                    p_sPwd = String.Empty;
                }
                else
                {
                    string sConnect = p_sConnString;
                    iPos1 = sConnect.IndexOf("UID=");
                    iPos2 = sConnect.IndexOf(";", iPos1);
                    p_sUId = sConnect.Substring(iPos1 + 4, iPos2 - iPos1 - 4);
                    iPos1 = sConnect.IndexOf("PWD=");
                    iPos2 = sConnect.IndexOf(";", iPos1);
                    if (iPos2 == -1)
                        iPos2 = sConnect.Length + 1;
                    p_sPwd = sConnect.Substring(iPos1 + 4, iPos2 - iPos1 - 4);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetUIdPwdFromConStringErr"), objEx);
            }
        }

        /// <summary>
        /// Determines whether the user is a member of a specified SQL
        /// Server role
        /// </summary>
        /// <param name="strConnString">string containing the database connection string</param>
        /// <param name="strRoleName">string containing the name of the role to verify membership</param>
        /// <returns>boolean indicating whether or not the specified user is a role member</returns>
        internal static bool IsSQLRoleMember(string strConnString, string strRoleName, AppGlobal global)
        {
            string SQL_ROLE_NAME = "sp_helprolemember '" + strRoleName + "'";
            const string MEMBER_NAME_COLUMN = "MemberName";
            bool blnIsDBO = false;
            string strUserName = string.Empty;
            string strPassword = string.Empty;

            try
            {
                //Parses out the User ID and Pwd from the database connection string
                GetUIdPwdFromConString(strConnString, ref strUserName, ref strPassword, global);

                //Get a DataReader object
                using DbReader rdr = DbFactory.GetDbReader(strConnString, SQL_ROLE_NAME);

                //Loop through all of the records
                while (rdr.Read())
                {
                    string strMemberName = rdr[MEMBER_NAME_COLUMN].ToString();

                    //in case of sa user , member name will be dbo
                    if (strUserName.ToLower() == "sa" && strMemberName.ToLower() == "dbo")
                    {
                        blnIsDBO = true;
                        break;
                    }
                    else
                    {
                        //Check if the member name matches
                        if (strUserName.ToLower().Equals(strMemberName.ToLower()))
                        {
                            blnIsDBO = true;
                            break;
                        }//if
                    }//if
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonIsSQLRoleMemberErr"), objEx);
            }
            return blnIsDBO;
        }

        /// <summary>
        /// Determines whether the user is a member of a specified SQL
        /// Server server-level role
        /// </summary>
        /// <param name="strConnString">string containing the database connection string</param>
        /// <param name="strRoleName">string containing the name of the role to verify membership</param>
        /// <returns>boolean indicating whether or not the specified user is a role member</returns>
        internal static bool IsSQLServerRoleMember(string strConnString, string strRoleName, AppGlobal global)
        {
            string SQL_ROLE_NAME = "sp_helpsrvrolemember '" + strRoleName + "'";
            const string MEMBER_NAME_COLUMN = "MemberName";
            bool blnIsSysAdmin = false;
            string strUserName = string.Empty;
            string strPassword = string.Empty;
            try
            {
                //Parses out the User ID and Pwd from the database connection string
                GetUIdPwdFromConString(strConnString, ref strUserName, ref strPassword, global);

                //Get a DataReader object
                using DbReader rdr = DbFactory.GetDbReader(strConnString, SQL_ROLE_NAME);
                //Loop through all of the records
                while (rdr.Read())
                {
                    string strMemberName = rdr[MEMBER_NAME_COLUMN].ToString();

                    //Check if the member name matches
                    //Nadim removing Case sensitivity-start
                    if (strUserName.ToLower().Equals(strMemberName.ToLower()))
                    {
                        blnIsSysAdmin = true;
                        break;
                    }
                    //// Removing Case sensitivity-end
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonIsSQLServerRoleMemberErr"), objEx);
            }
            return blnIsSysAdmin;
        }

        /// <summary>
        /// Get Base connection string by removing UID and PWD
        /// </summary>
        /// <param name="strConnectionString">Connection String</param>
        /// <returns>Connection String without UID and PWD </returns>
        internal static string GetBaseConnectionString(AppGlobal global)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";

            string strMatchValue;
            try
            {
                //Get the Match for the string
                Match regExMatch = Regex.Match(global.ClaimsDBConnstring, strRegExpr, RegexOptions.IgnoreCase);

                //Get the matching value for the specified group name
                strMatchValue = regExMatch.Groups[GROUP_NAME].Value;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetBaseConnectionStringErr"), objEx);
            }

            return strMatchValue;
        }

        /// <summary>
        /// Create Admin connection string.
        /// </summary>
        /// <param name="p_sAdminUserName">Admin DbUser Name</param>
        /// <param name="p_sAdminPassword">Admin DbUser Password</param>
        internal static void CreateAdminConnStr(AppGlobal global)
        {
            try
            {
                if (!string.IsNullOrEmpty(global.CDCAdminUID) && !string.IsNullOrEmpty(global.CDCAdminPwd))
                {
                    string sDbConnstring = GetBaseConnectionString(global);
                    global.ClaimsAdminConnstring = $"{sDbConnstring}UID={global.CDCAdminUID};PWD={global.CDCAdminPwd};";
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {

                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonCreateAdminConnStrErr"), objEx);
            }

        }

        //internal static string GetValueFromConfigFile(string p_sTagName, AppGlobal global)
        //{
        //    return RMConfigurationManager.GetAppSetting(global.ConfigJson, p_sTagName, global.ClientId, global.UserLogin.AuthToken);
        //}

        /// <summary>
        /// Get list of Columns with datatype
        /// </summary>
        /// <param name="p_objTable">Table Object</param>
        /// <returns></returns>

        internal static string GetColumnTypeList(Table p_objTable, AppGlobal global)
        {
            StringBuilder sbClmnTypeLst;
            try
            {
                sbClmnTypeLst = new StringBuilder();

                foreach (ColoumnDetails Column in p_objTable.ColoumnList)
                {
                    string sColumnName = Column.sName;
                    //in case of oracle database we need Column name with datatype
                    if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        GetColumnTypeOracle(sbClmnTypeLst, Column, sColumnName);

                    }
                    //in case of sql database we don't need datatype
                    else
                    {

                        sbClmnTypeLst.AppendFormat("{0},", sColumnName);
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetColumnTypeListErr"), p_objTable.TableName.ToUpper()), objEx);
            }

            return sbClmnTypeLst.ToString().TrimEnd(',');
        }

        private static void GetColumnTypeOracle(StringBuilder sbClmnTypeLst, ColoumnDetails Column, string sColumnName)
        {
            sbClmnTypeLst.AppendFormat("{0}", sColumnName);
            string sDataType = Column.sType;
            sbClmnTypeLst.Append(" ");
            sbClmnTypeLst.Append(sDataType);
            //if datatype is varchar or varchar2 add just length of the varchar 
            if (sDataType.ToLower() == "varchar2" || sDataType.ToLower() == "varchar")
            {
                sbClmnTypeLst.AppendFormat("({0}),", Column.iSize.ToString());
            }
            //in case of NUMBER there may be scale and precision
            else
            {
                if (Column.iNumPrecision != 0)
                {
                    sbClmnTypeLst.AppendFormat("({0},{1}),", Column.iNumPrecision.ToString(), Column.iNumScale.ToString());
                }
                else
                {
                    sbClmnTypeLst.Append(",");
                }
            }
        }

        /// <summary>
        /// Convert connection string(from config files)  to native form
        /// </summary>
        /// <param name="sConnectionString"></param>
        /// <returns>native connection string</returns>
        internal static string TranslateConnectionStringToNative(string sConnectionString, AppGlobal global)
        {
            string strParsedConnectionString = RemoveNameValuePair(sConnectionString, "driver");
            string ORCL_REGEX = "(Server=(?<TNS_NAME>[^;]+);Dbq=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)|(DBQ=(?<TNS_NAME>[^;]+);UID=(?<UID>[^;]+);PWD=(?<PWD>[^;]+);)";
            string ORCL_REPLACE_REGEX = "Data Source=${TNS_NAME};User Id=${UID};Password=${PWD};";
            string strProviderConnectionString = global.DatabaseType switch
            {
                eDatabaseType.DBMS_IS_SQLSRVR => ReplaceItemName(strParsedConnectionString, "UID", "User ID"),
                eDatabaseType.DBMS_IS_ORACLE => Regex.Replace(strParsedConnectionString, ORCL_REGEX, ORCL_REPLACE_REGEX, RegexOptions.IgnoreCase),
                _ => sConnectionString,
            };

            return strProviderConnectionString;

        }

        /// <summary>
        /// Get list of Columns and their detail for 
        /// given table.
        /// </summary>
        /// <param name="iTableId">Table id</param>
        /// <returns></returns>
        internal static List<ColoumnDetails> GetColoumnList(int iTableId, AppGlobal global)
        {
            List<ColoumnDetails> lstColmnList = null;
            StringBuilder strSQL = new StringBuilder();
            ColoumnDetails objColumn = new ColoumnDetails();
            try
            {
                strSQL.Append("SELECT HD.COLUMN_ID,HD.COLUMN_NAME,HD.DATATYPE,HD.COLUMN_SIZE,HD.NUMERIC_PRECISION,HD.NUMERIC_SCALE ");
                strSQL.Append("FROM HIST_TRACK_DICTIONARY HD INNER JOIN HIST_TRACK_COLUMNS HC ON HD.COLUMN_ID = HC.COLUMN_ID ");
                strSQL.Append(string.Format(" WHERE HD.TABLE_ID= {0} ", iTableId));

                using DbReader objDbReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, strSQL.ToString());
                if (objDbReader != null)
                {
                    lstColmnList = new List<ColoumnDetails>();

                    while (objDbReader.Read())
                    {
                        objColumn.sName = objDbReader.GetString("COLUMN_NAME");
                        objColumn.sType = objDbReader.GetString("DATATYPE");
                        objColumn.iClmnID = objDbReader.GetInt32("COLUMN_ID");
                        objColumn.iSize = objDbReader.GetInt32("COLUMN_SIZE");
                        objColumn.iNumPrecision = objDbReader.GetInt32("NUMERIC_PRECISION");
                        objColumn.iNumScale = objDbReader.GetInt32("NUMERIC_SCALE");
                        lstColmnList.Add(objColumn);
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {

                throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetColoumnListErr"), iTableId), objEx);
            }

            return lstColmnList;
        }

        /// <summary>
        /// soft delete a record of HIST_TRACK_PURGE
        /// </summary>
        /// <param name="p_iRecordId">record id</param>

        internal static void DeleteRecordofPurgeHistory(int p_iRecordId, AppGlobal global)
        {
            string sSql;

            try
            {
                using DbConnection objDbconnection = DbFactory.GetDbConnection(global.ClaimsDBConnstring);
                objDbconnection.Open();
                sSql = "UPDATE HIST_TRACK_PURGE SET DELETED_FLAG = -1 WHERE RECORD_ID =" + p_iRecordId;
                objDbconnection.ExecuteNonQuery(sSql);
                objDbconnection.Close();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonDeleteRecordofPurgeHistoryErr"), objEx);
            }
        }

        /// <summary>
        /// Get Database ID
        /// </summary>
        /// <returns>DatabaseId</returns>
        internal static void GetDatabaseNameAndID(AppGlobal global)
        {
            string sDbName;
            int iDbId;
            int iPos1;
            int iPos2;
            try
            {
                using DbConnection objDbConn = DbFactory.GetDbConnection(global.ClaimsDBConnstring);
                objDbConn.Open();
                string sSql;
                if ((global.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                {
                    global.RMDatabaseName = objDbConn.Database;
                    sSql = "SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='" + global.RMDatabaseName + "'";
                    iDbId = objDbConn.ExecuteInt(sSql);
                    global.RMDatabaseId = iDbId;
                }
                else
                {
                    iPos1 = global.ClaimsDBConnstring.IndexOf("UID=");
                    iPos2 = global.ClaimsDBConnstring.IndexOf("PWD=");
                    sDbName = global.ClaimsDBConnstring.Substring(iPos1 + 4, iPos2 - iPos1 - 5);
                    sSql = "SELECT USER_ID FROM USER_USERS WHERE USERNAME='" + sDbName.Trim().ToUpper() + "'";
                    iDbId = objDbConn.ExecuteInt(sSql);
                    global.RMDatabaseId = iDbId;
                }

                objDbConn.Close();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetDatabaseIDErr"), objEx);
            }
        }

        /// <summary>
        /// List of Columns
        /// </summary>
        /// <param name="p_objTable">Table Object</param>
        /// <returns></returns>
        internal static string ConcatenateSourceColumns(Table p_objTable, AppGlobal global)
        {
            StringBuilder sbSql = new StringBuilder();
            StringBuilder str = new StringBuilder();
            char seperator = ',';
            if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                sbSql.Append("SELECT COLUMN_NAME FROM DBA_PUBLISHED_COLUMNS ");
                sbSql.AppendFormat(" WHERE SOURCE_TABLE_NAME ='{0}' AND CHANGE_TABLE_NAME = 'HIST_{0}_CT' ", p_objTable.TableName.ToUpper());
                sbSql.AppendFormat(" AND SOURCE_SCHEMA_NAME ='{0}'", global.DBOUserId.ToUpper());
            }
            else
            {
                sbSql.Append("SELECT CC.COLUMN_NAME FROM CDC.CAPTURED_COLUMNS CC INNER JOIN CDC.CHANGE_TABLES CT ");
                sbSql.AppendFormat(" ON CC.OBJECT_ID = CT.OBJECT_ID AND CT.CAPTURE_INSTANCE ='HIST_{0}'", p_objTable.TableName.ToUpper());
            }

            using (DbReader objReader = DbFactory.GetDbReader(global.ClaimsAdminConnstring, sbSql.ToString()))
            {
                while (objReader.Read())
                {
                    str.Append($"{objReader.GetString(0).ToUpper()}{seperator}");
                }
            }

            return str.ToString().TrimEnd(seperator);
        }

        /// <summary>
        /// List of Column Id
        /// </summary>
        /// <param name="p_objTable">Table Object</param>
        /// <returns></returns>
        internal static string ConcatenateColumnsId(Table p_objTable)
        {
            StringBuilder str = new StringBuilder();
            char seperator = ',';

            foreach (ColoumnDetails objClmDetail in p_objTable.ColoumnList)
            {
                str.Append($"{objClmDetail.iClmnID}{seperator}");
            }

            return str.ToString().TrimEnd(seperator);
        }

        /// <summary>
        /// Get sql statement to fetch record from change table.
        /// </summary>
        /// <param name="p_objtable">Table Object</param>
        /// <param name="p_iMaxNumRecordToRead">maximum number of record to be fetched</param>
        /// <returns></returns>
        internal static string GetSourceDataSql(Table p_objtable, int p_iMaxNumRecordToRead, bool bCommandColumnExists, AppGlobal global)
        {
            StringBuilder sbSql = new StringBuilder();
            try
            {
                string sSourceColumns = ConcatenateSourceColumns(p_objtable, global);
                if (!string.IsNullOrEmpty(sSourceColumns))
                {
                    if (global.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        sbSql.Append("SELECT  OPERATION$ OPERATION, ");
                        sbSql.Append(" TO_CHAR(COMMIT_TIMESTAMP$,'yyyymmddHHMISS') DATE_TIMESTAMP, ");
                        sbSql.AppendFormat(" {0},RSID$ ,OPERATION$ ", sSourceColumns);
                        DbServerTime = (DateTime)(DbFactory.ExecuteScalar(global.ClaimsDBConnstring, "SELECT SYSDATE FROM DUAL"));
                        sbSql.AppendFormat(" FROM HIST_{0}_CT WHERE TO_CHAR(COMMIT_TIMESTAMP$,'yyyymmddHHMISS') <= {1} AND ROWNUM < {2}", p_objtable.TableName, Conversion.ToDbDateTime(DbServerTime), p_iMaxNumRecordToRead);
                    }
                    else
                    {
                        sbSql.AppendFormat("SELECT TOP {0} CASE __$OPERATION WHEN  1 THEN 'D' ", p_iMaxNumRecordToRead);
                        sbSql.Append("WHEN  2 THEN 'I' ");
                        sbSql.Append("WHEN  3 THEN 'UO' ");
                        sbSql.Append("ELSE  'UN' END OPERATION , REPLACE(CONVERT(VARCHAR(14),SYS.FN_CDC_MAP_LSN_TO_TIME(__$START_LSN),112) ");
                        sbSql.Append("+ CONVERT(VARCHAR(14),SYS.FN_CDC_MAP_LSN_TO_TIME(__$START_LSN),108),':','')DATE_TIMESTAMP, ");

                        if (bCommandColumnExists)
                        {
                            sbSql.AppendFormat(" {0},__$START_LSN,__$SEQVAL,__$OPERATION, __$command_id ", sSourceColumns);
                        }
                        else
                        {
                            sbSql.AppendFormat(" {0},__$START_LSN,__$SEQVAL,__$OPERATION ", sSourceColumns);
                        }

                        sbSql.AppendFormat(" FROM CDC.HIST_{0}_CT ", p_objtable.TableName.ToUpper());
                        sbSql.Append("WHERE REPLACE(CONVERT(VARCHAR(14),SYS.FN_CDC_MAP_LSN_TO_TIME(__$START_LSN),112) ");
                        DbServerTime = (DateTime)DbFactory.ExecuteScalar(global.ClaimsDBConnstring, "SELECT GETDATE()");
                        sbSql.AppendFormat(" + CONVERT(VARCHAR(14),SYS.FN_CDC_MAP_LSN_TO_TIME(__$START_LSN),108),':','') <= {0}", Conversion.ToDbDateTime(DbServerTime));
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(string.Format(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonGetSourceDataSqlErr"), p_objtable.TableName.ToUpper()), objEx);
            }

            return sbSql.ToString();
        }

        internal static List<string> GetlistOfTableName(int iTableId, AppGlobal global)
        {
            string sTableName = string.Empty;
            List<string> lstTableName = new List<string>();
            int iRMDatabaseId = global.RMDatabaseId;
            string sSql;
            if (iTableId != -1)
            {
                sSql = "SELECT TABLE_NAME FROM HIST_TRACK_TABLES WHERE TABLE_ID =" + iTableId;
                using DbReader objReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, sSql);

                if (objReader.Read())
                {
                    sTableName = $"{objReader.GetString("TABLE_NAME").ToUpper()}_HIST_{iRMDatabaseId}";
                }

                lstTableName.Add(sTableName);
            }
            else
            {
                sSql = "SELECT TABLE_NAME FROM HIST_TRACK_TABLES WHERE CREATED_TABLE_FLAG = -1";
                using DbReader objReader = DbFactory.GetDbReader(global.ClaimsDBConnstring, sSql);

                while (objReader.Read())
                {
                    lstTableName.Add($"{objReader.GetString("TABLE_NAME").ToUpper()}_HIST_{iRMDatabaseId}");
                }
            }

            return lstTableName;
        }

        /// <summary>
        /// Set owner of tables to AppGlobal.DBOUserId
        /// </summary>
        internal static void SetRMDBO(AppGlobal global)
        {
            try
            {
                string sSql = "SELECT SCHEMA_NAME( SCHEMA_ID) FROM SYS.TABLES WHERE NAME ='CLAIM' AND TYPE = 'U'";
                global.DBOUserId = DbFactory.ExecuteScalar(global.ClaimsAdminConnstring, sSql).ToString();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objEx)
            {
                throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.CommonSetRMDBOErr"), objEx);
            }
        }

        internal static void FinishCDCProcess(AppGlobal global)
        {
            global.Log("Claims.Scheduler.HistoryTracking.CommonFinishMsg", Mode.Status);
        }

        internal static void GetConnStrElements(out string sUserId, out string sPassword, out string sServer, string sConnString)
        {
            Regex regex = new Regex(@"^(?<CONN_STR_VALUE>[^;].+)SERVER=(?<SERVER>[^;]+);[^;].+UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$", RegexOptions.IgnoreCase);
            Match match = regex.Match(sConnString);
            sUserId = sPassword = sServer = String.Empty;

            if (match.Success)
            {
                sServer = match.Groups["SERVER"].Value.Trim();
                sUserId = match.Groups["UID_VALUE"].Value.Trim();
                sPassword = match.Groups["PWD_VALUE"].Value.Trim();
            }
        }
        #endregion

        #region Private Method
        private static string ReplaceItemName(string sSource, string sOldItemName, string sNewItemName)
        {
            string[] sPairs = sSource.Split(';');
            for (int i = 0; i < sPairs.Length; i++)
            {
                string[] sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().Equals(sOldItemName, StringComparison.OrdinalIgnoreCase))
                    sPairs[i] = String.Format("{0}={1}", sNewItemName, sPair[1]);
            }

            return String.Join(";", sPairs);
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
        #endregion
    }
}