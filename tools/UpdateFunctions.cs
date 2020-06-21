namespace RMXdBUpgradeWizard
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using System.Configuration;
    using System.Data;
    using System.Diagnostics;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    using DevComponents.DotNetBar;
    using Riskmaster.Application.RMUtilities;
    using Riskmaster.Common;
    using Riskmaster.DataModel;
    using Riskmaster.Db;

    class UpdateFunctions
    {
        private static string sConnDb = string.Empty;
        private static XslCompiledTransform uxXsltTransform = default(XslCompiledTransform);
        public static DataTable commandstable = new DataTable("DBUpgradeCommands");
        public static StringBuilder commandCollection = new StringBuilder();
        public static int result = 1;
        private bool m_IsCmdLine = false;
        private const string R4_RELEASE = "R4";
        private const string R5PS2_RELEASE = "R5PS2";
        private const string RMXR5_PV_UPGRADE_CAPTION = "RMX R5/R6 PowerView Conversion";
        public static int iDBMake; //dB Type
        public static string sODBCError = string.Empty;
        public static string sNativeError = string.Empty;
        public static bool _bDebugModeLogging = false;
        public static bool _bCopyCustomViews = false;
        public static bool _bCaseManagementSupplementalUpgrade = false;
        public static string[] arrExcludeException = new[] { String.Empty };
        public static char[] strDelimiters = new[] { ',' };
        public static string strRMBaseScripts = ConfigurationManager.AppSettings["ExcludeExceptions"];
        public static int errorLineNumber = 0;
        public static string errorFileName = string.Empty;
        public static string errorMessage = string.Empty;
        public static string errorSQL = string.Empty;

        #region "PROPERTIES"
        public static string ConnectedDB
        {
            get
            {
                return sConnDb;
            }
            set
            {
                sConnDb = value;
            }
        }

        private static XslCompiledTransform UXXsltTransform
        {
            get
            {
                if (object.ReferenceEquals(uxXsltTransform, null))
                {
                    uxXsltTransform = new XslCompiledTransform();
                    uxXsltTransform.Load(typeof(xmlTransform));
                }

                return uxXsltTransform;
            }
        }
        #endregion

        public static void SetCommandsTable(string value, string desc)
        {
            if (commandstable.Columns.Count == 0)
            {
                DataColumn commandcolumn = new DataColumn("CommandDesc", typeof(string));
                commandstable.Columns.Add(commandcolumn);
                commandcolumn = new DataColumn("CommandText", typeof(string));
                commandstable.Columns.Add(commandcolumn);

            }

            DataRow row = commandstable.NewRow();
            row["CommandDesc"] = desc;
            row["CommandText"] = value;
            commandstable.Rows.Add(row);
        }

        /// <summary>
        /// processes and executes the specified SQL contained in the SQL Script files
        /// </summary>
        /// <param name="strDBConnString"></param>
        /// <param name="sScriptFilename"></param>
        /// <param name="sParms"></param>
        /// <returns></returns>
        public static void ExecuteSQLScriptExtended(string strDBConnString, string sScriptFilename, string sParms, bool bIsSilent, DbUpgradeType type, string oDBCName)
        {
            #region local variables
            bool bProceed = false;
            bool bGoMode = false;
            bool bHasParms = false;
            int iCount = 0;
            int iDebugCount = -1;
            int iProgressCount = 0;
            string sSQL = String.Empty;
            string sLine = String.Empty;
            string sScriptPath = String.Empty;
            bool bIsIfCondition = false;
            string[] sParmArray = new string[10];
            Boolean bForgive = false;
            #endregion

            int iLineCount = 0;

            if (string.Equals(sScriptFilename, "RM_X_PolicyCurrency_Migration.sql"))
            {
                int iSettingValue = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(strDBConnString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME ='MC_DATA_MIGRATED'"), 0);

                if (iSettingValue != 0)
                {
                    return;
                }
            }
            int g_Ifnest = 0;

            for (iCount = 1; iCount < 9; iCount++)
            {
                sParmArray[iCount] = String.Empty; //blank out all parms first
            } // for

            iCount = 1;
            char c = Convert.ToChar(9);

            if (String.IsNullOrEmpty(sParms.Trim()))
            {
                bHasParms = false;
            }//if
            else
            {
                bHasParms = true;

                if (sParms.IndexOf(c) > 0)
                {
                    string[] sTmp = sParms.Split(c);

                    foreach (string strParm in sTmp)
                    {
                        if (String.IsNullOrEmpty(strParm))
                        {
                            continue;
                        }//if

                        sParmArray[iCount] = strParm;
                        iCount++;
                    }//foreach
                }//if
                else
                {
                    sParmArray[iCount] = String.Empty;
                }//else
            }//else

            bHasParms = (String.IsNullOrEmpty(sParms.Trim())) ? false : true;

            //get the path for the scripts to be executed
            sScriptPath = GetScriptPath(GetSystemPath(), sScriptFilename);

            if (!CheckIfScriptExists(sScriptFilename, bIsSilent, ref sScriptPath, type, oDBCName))
            {
                return;
            }

            StreamReader sr = File.OpenText(sScriptPath);

            do
            {
                iDebugCount++;
            }
            while ((sr.ReadLine()) != null);

            sr.Close();

            if (!bIsSilent)
            {
                //set status bar maximum on process form
                frmWizard.SetCurrentProgressBarProperties(iDebugCount, type);
            }

            sr = new StreamReader(sScriptPath, UTF8Encoding.Default);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n", oDBCName);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sScriptFilename + " Started - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");

            do
            {
                DateTime strScriptStartTime = DateTime.Now; //JIRA RMA-39180 ajohari2 

                try
                {
                    sLine = sr.ReadLine();
                    iProgressCount++;
                    iLineCount++;
                    if (bIsIfCondition)
                    {
                        if (sLine.ToUpper().Contains("[ENDIF]"))
                            bIsIfCondition = false;
                        continue;
                    }
                    if ((sLine.Contains("\r") | sLine.Contains("\n")))
                    {
                        StringBuilder strErrorMsg = new StringBuilder();
                        strErrorMsg.AppendLine("--- ErrorMsg: Database upgrade script may be damaged");
                        strErrorMsg.AppendLine(" file-" + sScriptFilename + " line-" + iLineCount + ") " + sLine);
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMsg.ToString(), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMsg.ToString(), sSQL, oDBCName), type);
                        frmWizard.UpdateCurrentProgressBar(iDebugCount, type);
                        return;
                    }//if

                    if (sLine.IndexOf(";") != 0 &&
                        sLine.IndexOf("'") != 0 &&
                        sLine.IndexOf("REM") != 0 &&
                        sLine.IndexOf("rem") != 0 &&
                        !String.IsNullOrEmpty(sLine.Trim())
                       )
                    {
                        if ((sLine.Trim() == "[GO_DELIMITER]") || (sLine.Trim() == "[GO_DELIMETER]"))
                        {
                            bGoMode = true;
                            sSQL = String.Empty;
                        }//if
                        else if (IsPseudoStatement(sLine))
                        {
                            if (!ProcessPseudoStatement(sLine, strDBConnString, iLineCount, iDebugCount, sScriptFilename, bIsSilent, ref bIsIfCondition, type, oDBCName, g_Ifnest, ref sParmArray))
                            {
                                frmWizard.UpdateCurrentProgressBar(iDebugCount, type);
                            }

                            frmWizard.UpdateExecutingText(sLine, type);
                            sSQL = String.Empty;
                            bProceed = false;
                        }//else if
                        else
                        {
                            bProceed = true;
                            if (bGoMode)
                            {
                                if (sLine.ToUpper().Trim() != "GO")
                                {
                                    bProceed = false;

                                    if (DisplayDBUpgrade.g_dbMake == 4)
                                    {
                                        sSQL = sSQL + String.Format(" {0} ", sLine);
                                    }
                                    else
                                    {
                                        sSQL += sLine + Environment.NewLine;
                                    }
                                }
                                else
                                {
                                    sLine = sSQL;
                                    bGoMode = false;
                                }
                            }//if
                            else
                            {
                                sSQL = sLine; //single line per statement mode
                            }

                            if (bProceed && !String.IsNullOrEmpty(sLine.Trim()))
                            {
                                if (!bGoMode)
                                {
                                    sSQL = sFormatMsgString(sLine, ref sParmArray);
                                }

                                sSQL = sCheckDBSpecific(sSQL);

                                if (iDBMake == -1 || iDBMake == DisplayDBUpgrade.g_dbMake)
                                {
                                    if (!bIsSilent)
                                    {
                                        frmWizard.UpdateExecutingText(sLine, type);
                                    }

                                    if (!CreateDuplicateTable(sSQL, strDBConnString))
                                    {
                                        sSQL = CheckForgive(sSQL, ref bForgive);
                                        sSQL = sCheckDBSpecific(sSQL);

                                        if (!bIsSilent)
                                        {
                                            frmWizard.UpdateExecutingText(sLine, type);
                                        }

                                        if (g_Ifnest == 0) //only execute if not in an IF statement
                                        {
                                            if (!bForgive)
                                            {
                                                if (sSQL.Contains("rmx-r3-original"))
                                                {
                                                    sSQL = String.Format("UPDATE SYS_PARMS SET PRODUCT_BUILD = '{0}'", DisplayDBUpgrade.DBTARGETVER);
                                                }
                                                ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL);
                                            }
                                            else
                                            {
                                                try
                                                {
                                                    int iCountCheck = CheckForAssign(ref sLine);
                                                    if (iCountCheck > 0)
                                                    {
                                                        NameValueCollection nvColl = new NameValueCollection();
                                                        for (int i = 1; i <= iCountCheck; i++)
                                                        {
                                                            nvColl.Add(i.ToString().Trim(), sParmArray[i].ToString());
                                                        }
                                                        ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL, nvColl);
                                                    }
                                                    else
                                                    {
                                                        ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL);
                                                    }
                                                    if (ConnectedDB == "RMX Base DB")
                                                    {
                                                        UpdateHistTrackDictionary(sSQL, type, oDBCName, iLineCount);
                                                    }
                                                }//try
                                                catch (Exception ex)
                                                {
                                                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                                                }//catch
                                            }//else
                                        }//if
                                    }//if
                                }//if

                                sSQL = String.Empty;
                            }//if
                        }//else
                    }//if
                }//try
                catch (System.Data.Odbc.OdbcException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (Exception ex)
                {
                    string strErrorMessage = ex.Message;
                    strErrorMessage = "--- Error Msg: [UpdateFunctions.ExecuteSQLScriptExtended] " + strErrorMessage +
                                      " - file: " + sScriptFilename + ", line: " + iLineCount;
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage, oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("---            [SQL Query]: {0}", sSQL), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);

                    continue;
                }
                finally
                {
                    bool bEnablePerformanceMode = (DisplayDBUpgrade.EnablePerformanceMode.ToUpper() == bool.TrueString.ToUpper()) ? true : false;
                    if (bEnablePerformanceMode)
                    {
                        try
                        {
                            sSQL = string.Empty;
                            sSQL = String.Format("INSERT INTO DBUPGRADE_PERFORMANCE_LOG   (SQL_QUERY ,  SCRIPT_FILENAME ,  EXECUTION_STARTTIME ,  EXECUTION_ENDTIME ,  EXECUTION_TIME )  VALUES ('{0}','{1}','{2}','{3}',{4})", sLine.Replace("'", "''"), sScriptFilename, strScriptStartTime.ToLongTimeString(), DateTime.Now.ToLongTimeString(), (DateTime.Now - strScriptStartTime).TotalMinutes);
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch
                        {

                        }
                        sSQL = string.Empty;
                    }
                }

                if (!bIsSilent)
                {
                    frmWizard.UpdateCurrentProgressBar(iProgressCount, type);
                }
            } while (!sr.EndOfStream);

            sr.Close();
            sr.Dispose();
            if (UpdateFunctions.commandstable.Rows.Count > 0)
            {
                StringBuilder maindbcommands = new StringBuilder();
                StringBuilder viewdbcommands = new StringBuilder();

                DbConnection dbConnMainDb = DbFactory.GetDbConnection(DisplayDBUpgrade.g_sConnectString);
                DisplayDBUpgrade.g_ViewConnectString = DisplayDBUpgrade.GetDbUpgradeConnectionStrings(DbUpgradeConnectionStrings.RMViews);
                DbConnection dbConnViewDb = DbFactory.GetDbConnection(DisplayDBUpgrade.g_ViewConnectString);

                dbConnMainDb.Open();
                dbConnViewDb.Open();
                DbCommand cmdMaindbProc = dbConnMainDb.CreateCommand();
                DbCommand cmdViewdbProc = dbConnViewDb.CreateCommand();

                for (int i = 0; i < UpdateFunctions.commandstable.Rows.Count; i++)
                {
                    try
                    {
                        if (Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandDesc"]) == "addcode" || Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandDesc"]) == "addglossary")
                        {
                            if (maindbcommands.Length >= 3800 || (maindbcommands.Length > 0 && i == UpdateFunctions.commandstable.Rows.Count - 1))
                            {
                                using (DbCommand cmdProc = dbConnMainDb.CreateCommand())
                                {
                                    DbParameter col = cmdProc.CreateParameter();
                                    col.DbType = DbType.String;
                                    col.Direction = ParameterDirection.Input;
                                    col.ParameterName = "commands";
                                    col.Value = maindbcommands.ToString();
                                    cmdProc.Parameters.Add(col);
                                    cmdProc.CommandText = "USP_BULKEXECUTION_DBUPGRADE";
                                    cmdProc.CommandType = CommandType.StoredProcedure;
                                    cmdProc.ExecuteNonQuery();
                                    maindbcommands.Clear();
                                }
                            }

                            if (i < UpdateFunctions.commandstable.Rows.Count)
                            {
                                maindbcommands.AppendLine(Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandText"]));
                            }
                        }
                        else if (Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandDesc"]) == "localresource" || Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandDesc"]) == "globalresource" || Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandDesc"]) == "pageinfo")
                        {
                            if (viewdbcommands.Length >= 3800 || (viewdbcommands.Length > 0 && i == UpdateFunctions.commandstable.Rows.Count - 1))
                            {
                                using (DbCommand cmdProc = dbConnViewDb.CreateCommand())
                                {
                                    DbParameter col = cmdProc.CreateParameter();
                                    col.DbType = DbType.String;
                                    col.Direction = ParameterDirection.Input;
                                    col.ParameterName = "commands";
                                    col.Value = viewdbcommands.ToString();
                                    cmdProc.Parameters.Add(col);
                                    cmdProc.CommandText = "USP_BULKEXECUTION_DBUPGRADE";
                                    cmdProc.CommandType = CommandType.StoredProcedure;
                                    cmdProc.ExecuteNonQuery();
                                    viewdbcommands.Clear();
                                }
                            }

                            if (i < UpdateFunctions.commandstable.Rows.Count)
                            {
                                viewdbcommands.AppendLine(Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandText"]));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ProcessException(Conversion.ConvertObjToStr(UpdateFunctions.commandstable.Rows[i]["CommandText"]), 0, sScriptFilename, ex.Message, type, oDBCName);
                    }
                }

                commandstable.Rows.Clear();
                dbConnMainDb.Close();
                dbConnViewDb.Close();
                viewdbcommands.Clear();
                maindbcommands.Clear();
            }
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("{0} Finished - {1}\r\n", sScriptFilename, DateTime.Now));
        }

        public static void ExecuteSQLScriptExtendedForPackageImport(string strDBConnString, string sFileName, DbUpgradeType type, string oDBCName)
        {
            bool bProceed = false;
            bool bGoMode = false;
            int iCount = 0;
            int iDebugCount = -1;
            int iProgressCount = 0;
            string sSQL = String.Empty;
            string sLine = String.Empty;
            bool bIsIfCondition = false;
            string sScriptFilename = string.Empty;
            int iLineCount = 0;
            string[] sParmArray = new string[10];
            bool bForgive = false;
            int g_Ifnest = 0;

            for (iCount = 1; iCount < 9; iCount++)
            {
                sParmArray[iCount] = String.Empty; //blank out all parms first
            } // for

            iCount = 1;
            char c = Convert.ToChar(9);
            if (!File.Exists(sFileName))
            {
                return;
            }
            FileInfo fileInfo = new FileInfo(sFileName);
            sScriptFilename = fileInfo.Name;
            StreamReader sr = File.OpenText(sFileName);

            do
            {
                iDebugCount++;
            } while ((sr.ReadLine()) != null);

            sr.Close();
            sr = new StreamReader(sFileName, UTF8Encoding.Default);

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sScriptFilename + " Started - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");

            do
            {
                DateTime strScriptStartTime = DateTime.Now; //JIRA RMA-39180 ajohari2 

                try
                {
                    sLine = sr.ReadLine();
                    iProgressCount++;
                    iLineCount++;
                    if (bIsIfCondition)
                    {
                        if (sLine.ToUpper().Contains("[ENDIF]"))
                            bIsIfCondition = false;
                        continue;
                    }
                    if ((sLine.Contains("\r") | sLine.Contains("\n")))
                    {
                        StringBuilder strErrorMsg = new StringBuilder();
                        strErrorMsg.AppendLine("--- ErrorMsg: Database upgrade script may be damaged");
                        strErrorMsg.AppendLine(" file-" + sScriptFilename + " line-" + iLineCount + ") " + sLine);
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMsg.ToString(), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMsg.ToString(), sSQL, oDBCName), type);
                        return;
                    }//if

                    if (sLine.IndexOf(";") != 0 &&
                        sLine.IndexOf("'") != 0 &&
                        sLine.IndexOf("REM") != 0 &&
                        sLine.IndexOf("rem") != 0 &&
                        !String.IsNullOrEmpty(sLine.Trim())
                       )
                    {
                        if ((sLine.Trim() == "[GO_DELIMITER]") || (sLine.Trim() == "[GO_DELIMETER]"))
                        {
                            bGoMode = true;
                            sSQL = String.Empty;
                        }//if
                        else if (IsPseudoStatement(sLine))
                        {
                            //SPECIFIC FUNCTION PROCESSING or error
                            if (!ProcessPseudoStatement(sLine, strDBConnString, iLineCount, iDebugCount, sScriptFilename, true, ref bIsIfCondition, type, oDBCName, g_Ifnest, ref sParmArray))
                            {
                                return;
                            }

                            sSQL = String.Empty;
                            bProceed = false;
                        }//else if
                        else
                        {
                            bProceed = true;

                            //collect line per statement mode
                            if (bGoMode)
                            {
                                if (sLine.ToUpper().Trim() != "GO")
                                {
                                    bProceed = false;

                                    if (DisplayDBUpgrade.g_dbMake == 4)
                                    {
                                        sSQL = sSQL + String.Format(" {0} ", sLine);
                                    }
                                    else
                                    {
                                        sSQL += sLine + Environment.NewLine;
                                    }
                                }
                                else
                                {
                                    sLine = sSQL;
                                    bGoMode = false;
                                }
                            }//if
                            else
                            {
                                sSQL = sLine; //single line per statement mode
                            }

                            if (bProceed && !String.IsNullOrEmpty(sLine.Trim()))
                            {
                                if (!bGoMode)
                                {
                                    //subst parms if available and subst in any carriage returns
                                    sSQL = sFormatMsgString(sLine, ref sParmArray);
                                }

                                //check and see if line is dB specific
                                sSQL = sCheckDBSpecific(sSQL);

                                if (iDBMake == -1 || iDBMake == DisplayDBUpgrade.g_dbMake)
                                {
                                    if (!CreateDuplicateTable(sSQL, strDBConnString))
                                    {
                                        //check for upgrade SQL extensions
                                        sSQL = CheckForgive(sSQL, ref bForgive);

                                        //check to see if we need to directly execute statement
                                        sSQL = sCheckDBSpecific(sSQL);


                                        if (g_Ifnest == 0) //only execute if not in an IF statement
                                        {
                                            if (!bForgive)
                                            {
                                                if (sSQL.Contains("rmx-r3-original"))
                                                {
                                                    sSQL = String.Format("UPDATE SYS_PARMS SET PRODUCT_BUILD = '{0}'", DisplayDBUpgrade.DBTARGETVER);
                                                }
                                                ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL);
                                            }
                                            else
                                            {
                                                try
                                                {
                                                    //Deb Changes 
                                                    int iCountCheck = CheckForAssign(ref sLine);
                                                    if (iCountCheck > 0)
                                                    {
                                                        NameValueCollection nvColl = new NameValueCollection();
                                                        for (int i = 1; i <= iCountCheck; i++)
                                                        {
                                                            nvColl.Add(i.ToString().Trim(), sParmArray[i].ToString());
                                                        }
                                                        ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL, nvColl);
                                                    }
                                                    //Deb Changes 
                                                    else
                                                    {
                                                        ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL);
                                                    }
                                                    //Update Hist_Track_Dictionary table : CDC ukusvaha
                                                    if (ConnectedDB == "RMX Base DB")
                                                        UpdateHistTrackDictionary(sSQL, type, oDBCName, iLineCount);
                                                }//try
                                                catch (Exception ex)
                                                {
                                                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                                                }//catch
                                            }//else
                                        }//if
                                    }//if
                                }//if

                                sSQL = String.Empty;
                            }//if
                        }//else
                    }//if
                }//try
                catch (System.Data.Odbc.OdbcException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (Exception ex)
                {
                    string strErrorMessage = ex.Message;
                    strErrorMessage = "--- Error Msg: [UpdateFunctions.ExecuteSQLScriptExtended] " + strErrorMessage +
                                      " - file: " + sScriptFilename + ", line: " + iLineCount;

                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage, oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("---            [SQL Query]: {0}", sSQL), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);

                    continue;
                }
                //JIRA RMA-39180 ajohari2
                finally
                {
                    bool bEnablePerformanceMode = (DisplayDBUpgrade.EnablePerformanceMode.ToUpper() == bool.TrueString.ToUpper()) ? true : false;
                    if (bEnablePerformanceMode)
                    {
                        try
                        {
                            sSQL = string.Empty;
                            sSQL = String.Format("INSERT INTO DBUPGRADE_PERFORMANCE_LOG   (SQL_QUERY ,  SCRIPT_FILENAME ,  EXECUTION_STARTTIME ,  EXECUTION_ENDTIME ,  EXECUTION_TIME )  VALUES ('{0}','{1}','{2}','{3}',{4})", sLine.Replace("'", "''"), sScriptFilename, strScriptStartTime.ToLongTimeString(), DateTime.Now.ToLongTimeString(), (DateTime.Now - strScriptStartTime).TotalMinutes);

                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch
                        {

                        }
                        sSQL = string.Empty;
                    }
                }
            } while (!sr.EndOfStream);

            sr.Close();
            sr.Dispose();

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("{0} Finished - {1}\r\n", sScriptFilename, DateTime.Now));
        }
        private static int CheckForAssign(ref string sLine)
        {
            int iCount = 0;
            int nPos = 0;
            sLine = sLine.Replace("\n", Environment.NewLine);
            for (int i = 1; i < 10; i++)
            {
                nPos = sLine.IndexOf("~" + i.ToString().Trim() + "~");
                if (nPos != -1)
                {
                    iCount = iCount + 1;
                }
            }
            return iCount;
        }

        /// <summary>
        /// CheckIfScriptExists
        /// </summary>
        /// <param name="sScriptFilename"></param>
        /// <param name="bIsSilent"></param>
        /// <param name="sScriptPath"></param>
        /// <returns></returns>
        public static bool CheckIfScriptExists(string sScriptFilename, bool bIsSilent, ref string sScriptPath, DbUpgradeType type, string oDBCName)
        {
            bool bScriptExists = true;

            if (!FileExists(sScriptPath)) //not found
            {
                sScriptPath = GetDevPath(GetSystemPath(), sScriptFilename);

                if (!FileExists(sScriptPath)) //not found
                {
                    StringBuilder strErrorMessage = new StringBuilder();

                    strErrorMessage.AppendLine("--- Error Msg: Could not find database upgrade script ");
                    strErrorMessage.AppendLine("file-" + sScriptFilename);

                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());

                    if (!bIsSilent)
                    {
                        //send error back to wizard and abort process
                        frmWizard.ErrorDisplay("Could not find database upgrade script: <b><font color='#000000'>" + sScriptFilename + "</font></b><br/><br/>Please contact CSC RISKMASTER Technical Support.", "error", eWizardButtonState.False, String.Empty);
                    }
                    else
                    {
                        Console.WriteLine("Could not find database upgrade script: " + sScriptFilename + "\n\nPlease contact CSC RISKMASTER Technical Support.");
                    }

                    DisplayDBUpgrade.bStop = true;

                    bScriptExists = false;
                }//if
            }//if

            return bScriptExists;
        }

        /// <summary>
        /// InsertStoredProcedure
        /// </summary>
        /// <param name="strDBConnString"></param>
        /// <param name="sScriptFilename"></param>
        /// <param name="bIsSilent"></param>
        public static bool InsertStoredProcedure(string strDBConnString, string sScriptFilename, int iDBMake, bool bIsSilent, DbUpgradeType type, string oDBCName)
        {
            bool bExecuteSP = false;
            bool bProceed = false;
            int iDebugCount = -1;
            int iProgressCount = 0;
            string sSQL = String.Empty;
            string sLine = String.Empty;
            string sScriptPath = String.Empty;
            int iLineCount = 0;
            sScriptPath = GetScriptPath(GetSystemPath(), sScriptFilename);

            if (!CheckIfScriptExists(sScriptFilename, bIsSilent, ref sScriptPath, type, oDBCName))
            {
                return bExecuteSP;
            }

            StreamReader sr = File.OpenText(sScriptPath);

            do
            {
                iDebugCount++;
            } while ((sr.ReadLine()) != null);

            sr.Close();

            if (!bIsSilent)
            {
                //set status bar maximum on process form
                frmWizard.SetCurrentProgressBarProperties(iDebugCount, type);
            }

            sr = File.OpenText(sScriptPath);

            //log the name of the file
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sScriptFilename + " Started - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");

            do
            {
                try
                {
                    //read the line from the file
                    sLine = sr.ReadLine();

                    //increment the counter after reading the line
                    iProgressCount++;
                    iLineCount++;

                    if ((sLine.Contains("\r") | sLine.Contains("\n")))
                    {
                        StringBuilder strErrorMsg = new StringBuilder();

                        strErrorMsg.AppendLine("--- ErrorMsg: Database upgrade script may be damaged");
                        strErrorMsg.AppendLine(" file-" + sScriptFilename + " line-" + iLineCount + ") " + sLine);

                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMsg.ToString(), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMsg.ToString(), sSQL, oDBCName), type);

                        return bExecuteSP;
                    }//if

                    if ((sLine.Trim() == "[GO_DELIMITER]") || (sLine.Trim() == "[GO_DELIMETER]"))
                    {
                        sSQL = String.Empty;
                    }
                    else if (sLine.Trim() == "[EXECUTE_SP]")
                    {
                        bExecuteSP = true;
                    }
                    else
                    {
                        //collect line per statement mode
                        if (sLine.ToUpper().Trim() != "GO")
                        {
                            bProceed = false;

                            if (iDBMake == 4)
                            {
                                sSQL = sSQL + String.Format(" {0} ", sLine) + " \n";
                            }
                            else
                            {
                                sSQL += sLine + Environment.NewLine;
                            }
                        }
                        else
                        {
                            bProceed = true;
                            sLine = sSQL;
                        }

                        if (bProceed && !String.IsNullOrEmpty(sLine.Trim()))
                        {
                            if (!bIsSilent)
                            {
                                frmWizard.UpdateExecutingText(sLine, type);
                            }

                            try
                            {
                                ADONetDbAccess.ExecuteNonQuery(strDBConnString, sLine);
                            }//try
                            catch (Exception ex)
                            {
                                string sTemp = ex.Message;

                                sTemp = String.Format("- Error Msg: {0} - {1}", iLineCount, sTemp);

                                //vgupta79 changes done for RMA-40726
                                bool bShowHighPriorityErrors = true;

                                if (sTemp.ToUpper().IndexOf("ALREADY") >= 0)
                                {
                                    bShowHighPriorityErrors = false;
                                    sTemp = String.Format("- Error Msg: {0} - {1}", iLineCount, sTemp);
                                }

                                if (bShowHighPriorityErrors)
                                {
                                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sTemp, oDBCName, GetErrorDic(sScriptFilename, iLineCount, sTemp, sSQL, oDBCName), type);
                                }
                            }//catch

                            sSQL = String.Empty;
                        }//if
                    }//else
                }//try
                catch (System.Data.Odbc.OdbcException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    ProcessException(sSQL, iLineCount, sScriptFilename, ex.Message, type, oDBCName);
                    continue;
                }
                catch (Exception ex)
                {
                    string strErrorMessage = ex.Message;
                    strErrorMessage = "--- Error Msg: [UpdateFunctions.ExecuteSQLScriptExtended] " + strErrorMessage +
                                      " - file: " + sScriptFilename + ", line: " + iLineCount;
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage, oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("---            [SQL Query]: {0}", sSQL), oDBCName, GetErrorDic(sScriptFilename, iLineCount, strErrorMessage, sSQL, oDBCName), type);

                    continue;
                }

                if (!bIsSilent)
                {
                    frmWizard.UpdateCurrentProgressBar(iProgressCount, type);
                }
            } while (!sr.EndOfStream);

            sr.Close();
            sr.Dispose();

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), String.Format("{0} Finished - {1}\r\n", sScriptFilename, DateTime.Now));

            return bExecuteSP;
        }

        /// <summary>
        /// replace single quote with two(2) single quotes
        /// </summary>
        /// <param name="sText"></param>
        /// <returns></returns>
        public static string sSQLStringLiteral(string sText)
        {
            return sText.Replace("'", "''");
        }

        /// <summary>
        /// obtains the current executables directory path
        /// </summary>
        /// <returns></returns>
        public static string GetSystemPath()
        {
            string strDirectoryPath = String.Empty;

            if (Application.StartupPath.EndsWith("\\"))
            {
                strDirectoryPath = Application.StartupPath;
            }
            else
            {
                strDirectoryPath = Application.StartupPath + "\\";
            }

            return strDirectoryPath;
        }

        /// <summary>
        /// Obtains the scripts directory from the specified path
        /// </summary>
        /// <param name="strRootPath"></param>
        /// <param name="strFileName"></param>
        /// <returns></returns>
        public static string GetScriptPath(string strRootPath, string strFileName)
        {
            return strRootPath + "scripts\\" + strFileName;
        }

        /// <summary>
        /// Obtains the scripts directory from 2 directories below if in development environment
        /// </summary>
        /// <param name="sPath"></param>
        /// <param name="sFileName"></param>
        /// <returns></returns>
        public static string GetDevPath(string sPath, string sFileName)
        {
            return String.Format(@"{0}..\..\scripts\{1}", sPath, sFileName);
        }

        /// <summary>
        /// test for existance of specified file
        /// </summary>
        /// <param name="FileName"></param>
        /// <returns>true or false</returns>
        public static bool FileExists(string FileName)
        {
            return File.Exists(FileName);
        }

        /// <summary>
        /// process exception from try....catch blocks
        /// </summary>
        /// <param name="sSQL"></param>
        /// <param name="iLine"></param>
        /// <param name="sScriptFilename"></param>
        /// <param name="sError"></param>
        public static void ProcessException(string sSQL, int iLine, string sScriptFilename, string sError, DbUpgradeType type, string oDBCName)
        {
            bool bShowHighPriorityErrors = true;
            //vgupta79 changes done for RMA-40726

            Dictionary<string, Dictionary<string, string>> errorDescDic = new Dictionary<string, Dictionary<string, string>>();
            Dictionary<string, string> TempDesc = new Dictionary<string, string>()
            {
                {"errorFileName", sScriptFilename},
                {"errorLineNumber", iLine.ToString()},
                {"errorMessage", sError},
                {"errorSQL", sSQL}
            };
            errorDescDic.Add(oDBCName, TempDesc);


            arrExcludeException = strRMBaseScripts.Split(strDelimiters, StringSplitOptions.RemoveEmptyEntries);

            foreach (string strExceptionName in arrExcludeException)
            {
                if (sError.ToUpper().IndexOf(strExceptionName) > 0)
                {
                    sError = "- Error Msg: " + sError;
                    bShowHighPriorityErrors = false;
                    result = 0;
                    break;
                }
            }

            if (sError.ToUpper().IndexOf("SYNTAX") > 0)
            {
                sError = "--- Error Msg: " + sError;
            }
            else
            {
                sError = "-- Error Msg: " + sError;
            }

            if (sError.Substring(2) != "\n")
            {
                sError += Environment.NewLine;
            }

            sError += "file: " + sScriptFilename + ", line: " + iLine.ToString().Trim();

            if (_bDebugModeLogging)//rslanki2: logging updates 
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sError + "(DebugLog):" + sSQL + Environment.NewLine, oDBCName, errorDescDic, type);
                MessageBox.Show("DebugLog: error processing sql > " + sSQL);

            }
            else if (bShowHighPriorityErrors)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), sError + ":" + sSQL + Environment.NewLine, oDBCName, errorDescDic, type);
            }
        }

        /// <summary>
        /// check if SQL Statement is dB Specific
        /// </summary>
        /// <param name="sSQL"></param>
        /// <returns></returns>
        public static string sCheckDBSpecific(string sSQL)
        {
            iDBMake = -1;
            string sTemp = sSQL.Trim();
            int iSqlLen = sTemp.Length;

            if (iSqlLen >= 12)
            {
                if (sTemp.ToUpper().Substring(0, 12) == "[SQL SERVER]")
                {
                    sTemp = sTemp.Substring(12);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_SQLSRVR;
                }
            }

            if (iSqlLen >= 10)
            {
                if (sTemp.ToUpper().Substring(0, 10) == "[INFORMIX]")
                {
                    sTemp = sTemp.Substring(10);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_INFORMIX;
                }
            }

            if (iSqlLen >= 9)
            {
                if (sTemp.ToUpper().Substring(0, 9) == "[SQLSRVR]")
                {
                    sTemp = sTemp.Substring(9);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_SQLSRVR;
                }
            }

            if (iSqlLen >= 8)
            {
                if (sTemp.ToUpper().Substring(0, 8) == "[SYBASE]")
                {
                    sTemp = sTemp.Substring(8);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_SYBASE;
                }

                if (sTemp.ToUpper().Substring(0, 8) == "[ACCESS]")
                {
                    sTemp = sTemp.Substring(8);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_ACCESS;
                }

                if (sTemp.ToUpper().Substring(0, 8) == "[ORACLE]")
                {
                    sTemp = sTemp.Substring(8);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_ORACLE;
                }
            }

            if (iSqlLen >= 5)
            {
                if (sTemp.ToUpper().Substring(0, 5) == "[DB2]")
                {
                    sTemp = sTemp.Substring(5);
                    iDBMake = RiskmasterDBTypes.DBMS_IS_DB2;
                }
            }

            return sTemp;
        }

        /// <summary>
        /// check if it's a create table statement and if the table already exists
        /// </summary>
        /// <param name="sCommand"></param>
        /// <param name="strDBConnString"></param>
        /// <returns></returns>
        public static bool CreateDuplicateTable(string sCommand, string strDBConnString)
        {
            bool bReturn = false;
            int intRecords = 0;

            string sTableName = GetNewTableName(sCommand);

            if (!String.IsNullOrEmpty(sTableName))
            {
                try
                {
                    string strSQL = "SELECT COUNT(*) FROM " + sTableName + " WHERE 0=1";
                    intRecords = ADONetDbAccess.ExecuteScalar(strDBConnString, strSQL);
                }
                catch (Exception)
                {
                    intRecords = 0;
                }
            }

            if (intRecords > 0)
            {
                bReturn = true;
            }

            return bReturn;
        }

        /// <summary>
        /// get the table name which is to be created
        /// </summary>
        /// <param name="sCommand"></param>
        /// <returns></returns>
        public static string GetNewTableName(string sCommand)
        {
            Regex TABLE_EXP_PATTERN = new Regex(@"[\w\W]*CREATE\s+TABLE\s+", RegexOptions.IgnoreCase);
            MatchCollection myMatches = TABLE_EXP_PATTERN.Matches(sCommand);
            string sTableName = String.Empty;

            foreach (var myMatch in myMatches)
            {
                string sMatch = myMatch.ToString();
                string sPartCommand = sCommand.Substring(sMatch.Length);
                int i = sPartCommand.IndexOf("(");
                if (i > 0)
                {
                    sTableName = sPartCommand.Substring(0, i - 1);
                }
            }

            return sTableName.Trim();
        }

        /// <summary>
        /// get max ID for specified table
        /// </summary>
        /// <param name="sTableName"></param>
        /// <returns></returns>
        public static int GetMaxFieldID(string sTableName)
        {
            int intMaxFieldID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetMaxID(sTableName));
            return intMaxFieldID;
        }

        public static int GetMaxRowID(string sTableName)
        {
            int intMaxFieldID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetMaxrowID(sTableName));
            return intMaxFieldID;
        }

        public static int GetMaxRecordID(string sTableName, string sFieldName)
        {
            int intMaxFieldID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetMaxRecordID(sTableName, sFieldName));
            return intMaxFieldID;
        }

        public static int GetMaxRecordID(string sTableName, string sFieldName, string sConnectionString)
        {
            int intMaxFieldID = ADONetDbAccess.ExecuteScalar(sConnectionString, RISKMASTERScripts.GetMaxRecordID(sTableName, sFieldName));
            return intMaxFieldID;
        }

        /// <summary>
        /// format message string
        /// </summary>
        /// <param name="sText"></param>
        /// <returns></returns>
        public static string sFormatMsgString(string sText, ref string[] sParmArray)
        {
            int nPos = 0;
            StringBuilder sbWork = new StringBuilder();
            string sFirstPart = String.Empty;
            string sSecondPart = String.Empty;

            //plug in carriage returns
            sText = sText.Replace("\n", Environment.NewLine);

            //plug in parameters
            for (int i = 1; i < 10; i++)
            {
                nPos = sText.IndexOf("%%" + i.ToString().Trim());
                if (nPos != -1)
                {
                    sText = sText.Replace("%%" + i.ToString(), sParmArray[i]);
                }
            }

            return sText;
        }

        /// <summary>
        /// get and return state_row_id
        /// </summary>
        /// <param name="sState"></param>
        /// <returns></returns>
        public static int GetStateID(string sState)
        {
            string sSQL = "SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID ='" + sState.Trim() + "'";
            return ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
        }

        /// <summary>
        /// return the current date and time in string format
        /// </summary>
        /// <returns></returns>
        public static string GetDateTimeFormat()
        {
            return DateTime.Now.ToString("yyyyMMddHHmm00");
        }

        /// <summary>
        /// update glossary time stamp for specified table
        /// </summary>
        /// <param name="sTableName"></param>
        public static void UpdateGlossaryTimeStamp(string sTableName)
        {
            string sTmp = GetDateTimeFormat();
            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = '" + sTmp + "'  WHERE SYSTEM_TABLE_NAME = '" + sTableName + "'");
        }

        /// <summary>
        /// check if SQL statement is a pseudo/false statement
        /// </summary>
        /// <param name="sSQL"></param>
        /// <returns></returns>
        public static bool IsPseudoStatement(string sSQL)
        {
            bool bIsPseudo = false;
            int iSqlLen = sSQL.Length;

            if (iSqlLen >= 4)
            {
                if (sSQL.ToUpper().Substring(0, 4) == "[IF ")
                {
                    bIsPseudo = true;
                }
            }

            if (iSqlLen >= 6)
            {
                if (sSQL.ToUpper().Substring(0, 6) == "[ENDIF")
                {
                    bIsPseudo = true;
                }
            }

            if (iSqlLen >= 7)
            {
                if (sSQL.ToUpper().Substring(0, 7) == "[ASSIGN")
                {
                    bIsPseudo = true;
                }
            }

            if (iSqlLen >= 15)
            {
                if (sSQL.ToUpper().Substring(0, 15) == "[UPDT_TBL_STAMP")
                {
                    bIsPseudo = true;
                }
            }

            return bIsPseudo;
        }

        /// <summary>
        /// process line with specific function ASSIGN, IF, etc.
        /// </summary>
        /// <param name="sSQL"></param>
        /// <param name="strDBConnString"></param>
        /// <param name="iLine"></param>
        /// <param name="iDCount"></param>
        /// <param name="sScriptFileName"></param>
        /// <param name="bIsSilent"></param>
        /// <param name="IsIfCondition"></param>
        /// <returns></returns>
        public static bool ProcessPseudoStatement(string sSQL, string strDBConnString, int iLine, int iDCount, string sScriptFileName, bool bIsSilent, ref bool IsIfCondition, DbUpgradeType type, string oDBCName, int g_Ifnest, ref string[] sParmArray)
        {
            bool bContinue = true;
            var nPos = 0;
            var nNumParms = 0;
            var nRegister = 0;
            string sWork = String.Empty;
            string sParm = String.Empty;
            string sTemp2 = String.Empty;
            string sFunction = String.Empty;
            List<string> sTmpArray = new List<string>();
            StringBuilder strErrorMessage = new StringBuilder();
            strErrorMessage.Length = 0;
            strErrorMessage.Capacity = 0;
            sWork = sSQL.Trim();
            try
            {
                if (sWork.Substring(0, 1) != "[" | sWork.Substring(sWork.Length - 1) != "]")
                {
                    strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Parse Error");
                    strErrorMessage.AppendLine("Incorrect Bracketing of Pseudo Statement at line no.:" + iLine);
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLine, strErrorMessage.ToString(), sSQL, oDBCName), type);
                    return false;
                }

                sWork = sWork.Substring(1, sWork.Length - 2);

                //clean up log file
                if (sWork == "ENDIF")
                {
                    return true;
                }

                //determine which pseudo statement this line is
                if (sWork.Substring(0, 6).ToUpper() == "ASSIGN")
                {
                    if (g_Ifnest > 0)
                    {
                        return true; //leave if we are in an IF block we shouldn't be executing
                    }

                    //rkulavil: RMA-42369 starts 
                    int dbMake = 0;
                    string databaseMake = sWork.Substring(0, sWork.Split(' ')[0].Length).Trim();
                    if (!string.IsNullOrEmpty(databaseMake) && databaseMake.Trim().ToUpper() == "ASSIGNSQL")
                    {
                        dbMake = 1;
                    }
                    else if (!string.IsNullOrEmpty(databaseMake) && databaseMake.Trim().ToUpper() == "ASSIGNORACLE")
                    {
                        dbMake = 4;
                    }
                    if (dbMake == 0 || dbMake != 0 && DisplayDBUpgrade.g_dbMake.Equals(dbMake))
                    {
                        sWork = (dbMake != 0 && DisplayDBUpgrade.g_dbMake.Equals(dbMake)) ? sWork.Substring(sWork.Split(' ')[0].Length).Trim() : sWork.Substring(7).Trim();
                        sTemp2 = sWork.Substring(0, 4);

                        if (sTemp2.IndexOf("%%") < 0 | Convert.ToInt32(sTemp2.Substring(2, 1)) > 9 | Convert.ToInt32(sTemp2.Substring(2, 1)) < 0 | sTemp2.IndexOf("=") != 3)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Parse Error");
                            strErrorMessage.AppendLine("Incorrect Register Assignment Syntax.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLine, strErrorMessage.ToString(), sSQL, oDBCName), type);
                            return false;
                        }

                        nRegister = Convert.ToInt32(sTemp2.Substring(2, 1));
                        sWork = sWork.Substring(4).Trim();
                        int iPos = sWork.IndexOf("(");
                        string sMethodName = sWork.Substring(0, iPos).Trim().ToUpper();
                        if (sMethodName == "ADD_GLOBAL_RESOURCE" || sMethodName == "ADD_LOCAL_RESOURCE" || sMethodName == "ADD_USER_GRID_STATE") {; }
                        else
                        {
                            sWork = sFormatMsgString(sWork, ref sParmArray);
                        }

                        if (sWork.Substring(0, 6).ToUpper() != "QUERY(" & sWork.IndexOf("(") == -1)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Parse Error");
                            strErrorMessage.AppendLine("Pseudo Function Is Missing Open Parenthesis.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLine, strErrorMessage.ToString(), sSQL, oDBCName), type);
                            return false;
                        }

                        if (sWork.Substring(0, 9).ToUpper() == "QUERYSEC(")
                        {
                            sFunction = "QUERYSEC";
                            sWork = sWork.Substring(9).Trim();
                        }
                        else if (sWork.Substring(0, 6).ToUpper() == "QUERY(") //special processing for query directive
                        {
                            sFunction = "QUERY";
                            sWork = sWork.Substring(6).Trim();
                        }
                        //Deb : Changes
                        else if (sWork.Substring(0, 6).ToUpper() == "VALUE(")
                        {
                            sWork = sWork.Substring(6).Trim();
                            sWork = sWork.Substring(0, sWork.Length - 1).Trim();
                            sParmArray[nRegister] = sWork.ToString().Trim();
                            return true;
                        }
                        //Deb : Changes
                        else
                        {
                            nPos = sWork.IndexOf("(");
                            sFunction = sWork.Substring(0, nPos).Trim().ToUpper();
                            sWork = sWork.Substring(nPos + 1);
                        }

                        if (sWork.Substring(sWork.Length - 1) != ")")
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Parse Error");
                            strErrorMessage.AppendLine("Pseudo Function Is Missing Closing Parenthesis.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLine, strErrorMessage.ToString(), sSQL, oDBCName), type);
                            return false;
                        }
                        //strip off closing parenthesis
                        sWork = sWork.Substring(0, sWork.Length - 1).Trim();

                        if (sFunction == "QUERY" | sFunction == "QUERYSEC")
                        {
                            nNumParms = 1;
                            sTmpArray.Clear();
                            sTmpArray.Add(sWork);
                        }
                        else
                        {
                            //tear out parameters to function
                            nNumParms = 0;
                            sTmpArray.Clear();

                            do
                            {
                                nNumParms++;

                                if (sWork.IndexOf(",") != -1)
                                {
                                    sTmpArray.Add(sWork.Substring(0, sWork.IndexOf(",")));
                                    sWork = sWork.Substring(sWork.IndexOf(",") + 1).Trim();
                                }
                                else
                                {
                                    sTmpArray.Add(sWork);
                                    sWork = string.Empty;
                                    bContinue = false;
                                }

                            } while (bContinue);
                        }

                        if (!bIsSilent)
                        {
                            frmWizard.UpdateExecutingText(sSQL.Trim(), type);
                        }

                        return ProcessFunctionStatements(sFunction, strDBConnString, nRegister, nNumParms, sTmpArray, type, oDBCName, iLine, ref sParmArray, sScriptFileName);
                    }
                }
                if (sWork.Substring(0, 2).ToUpper() == "IF")
                {
                    sWork = sWork.Substring(3).Trim();
                    sTemp2 = sWork.Substring(0, 4);

                    if (sTemp2.IndexOf("%%") < 0 | Convert.ToInt32(sTemp2.Substring(2, 1)) > 9 | Convert.ToInt32(sTemp2.Substring(2, 1)) < 0)
                    {
                        //SYNTAX ERROR - unexpected format
                        strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Parse Error");
                        strErrorMessage.AppendLine("Incorrect Register Assignment Syntax.");
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLine, strErrorMessage.ToString(), sSQL, oDBCName), type);
                        return false;
                    }

                    if (sWork.Length == 5)
                    {
                        nRegister = Convert.ToInt32(sTemp2.Substring(2, 1));

                        //strip off register assignment portion
                        sWork = sWork.Substring(3).Trim();
                        string sOperator = sWork.Substring(0, 1);
                        string sTemp = sWork.Substring(1, 1);
                        int sVar1 = !string.IsNullOrEmpty(sParmArray[nRegister]) ? Convert.ToInt32(sParmArray[nRegister]) : 0;
                        int sVar2 = !string.IsNullOrEmpty(sTemp) ? Convert.ToInt32(sTemp) : 0;
                        switch (sOperator)
                        {
                            case "=":
                                if (!(sVar1 == sVar2))
                                    IsIfCondition = true;
                                break;
                            case "<":
                                if (!(sVar1 < sVar2))
                                    IsIfCondition = true;
                                break;
                            case ">":
                                if (!(sVar1 > sVar2))
                                    IsIfCondition = true;
                                break;
                        }
                    }
                    if (sWork.Length == 6)
                    {
                        nRegister = Convert.ToInt32(sTemp2.Substring(2, 1));

                        sWork = sWork.Substring(3).Trim();
                        string sOperator = sWork.Substring(0, 2);
                        string sTemp = sWork.Substring(2, 1);
                        int sVar1 = !string.IsNullOrEmpty(sParmArray[nRegister]) ? Convert.ToInt32(sParmArray[nRegister]) : 0;
                        int sVar2 = !string.IsNullOrEmpty(sTemp) ? Convert.ToInt32(sTemp) : 0;
                        switch (sOperator)
                        {
                            case "==":
                                if (!(sVar1 == sVar2))
                                    IsIfCondition = true;
                                break;
                            case "<=":
                                if (!(sVar1 <= sVar2))
                                    IsIfCondition = true;
                                break;
                            case ">=":
                                if (!(sVar1 >= sVar2))
                                    IsIfCondition = true;
                                break;
                            case "<>":
                            case "!=":
                                if (!(sVar1 != sVar2))
                                    IsIfCondition = true;
                                break;
                        }
                    }
                }
                return true;
            }
            catch (System.Data.Odbc.OdbcException ex)
            {
                ProcessException(sSQL, iLine, sScriptFileName, ex.Message, type, oDBCName);
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                ProcessException(sSQL, iLine, sScriptFileName, ex.Message, type, oDBCName);
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLine + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message, oDBCName, GetErrorDic(sScriptFileName, iLine, ex.Message, sSQL, oDBCName), type);
            }

            return true;
        }

        /// <summary>
        /// process fucntion statements embedded as part of the SQL Scripts file
        /// </summary>
        /// <param name="sFunctionName"></param>
        /// <param name="strDBConnString"></param>
        /// <param name="nRegister"></param>
        /// <param name="nNumParms"></param>
        /// <param name="sTmpArray"></param>
        /// <returns></returns>
        public static bool ProcessFunctionStatements(string sFunctionName, string strDBConnString, int nRegister, int nNumParms, List<String> sTmpArray, DbUpgradeType type, string oDBCName, int iLineCount, ref string[] sParmArray, string sScriptFileName)
        {
            bool bLookup = true;
            bool bDeleted = true;
            bool bRequired = true;
            bool bIsPatterned = true;
            var db = 0;
            var iCatID = 0;
            var iNLSCode = 0;
            var iUSLLimit = 0;
            var iActiveFLag = 0;
            var iDeletedFlag = 0;
            var iFormCategory = 0;
            var iLineOfBusCode = 0;
            var iPrimaryFormFlag = 0;
            var iWeightingStepVal = 0;
            var iRatingMethodCOde = 0;
            var lLOB = 0;
            var lTemp = 0;
            var lRelCodeID = 0;
            var lFieldType = 0;
            var lFieldSize = 0;
            var iStateRowID = 0;
            var iSectionID = 0;
            var dMaxClaimAmount = 0.00;
            var dEmployerLiability = 0.00;
            string sSC = String.Empty;
            string sParm = String.Empty;
            string sPattern = String.Empty;
            string sStateID = String.Empty;
            string sHashCRC = String.Empty;
            string sOptMask = String.Empty;
            string sFormName = String.Empty;
            string sFileName = String.Empty;
            string sFormTitle = String.Empty;
            string sCodeTable = String.Empty;
            string sFieldName = String.Empty;
            string sFieldDesc = String.Empty;
            string sStateName = String.Empty;
            string sFieldType = String.Empty;
            string sStateTable = String.Empty;
            string sUserPrompt = String.Empty;
            string sFieldTable = String.Empty;
            string sDisplayCat = String.Empty;
            string sDescription = String.Empty;
            string sSysCodeTable = String.Empty;
            string sSysFieldName = String.Empty;
            string sName = String.Empty;
            string sValue = String.Empty;
            string sDataType = String.Empty;
            StringBuilder strErrorMessage = new StringBuilder();
            strErrorMessage.Length = 0;
            strErrorMessage.Capacity = 0;
            string sParmName = string.Empty;
            string sParmValue = string.Empty;
            string sParmDesc = string.Empty;
            string sParmDataType = string.Empty;
            string sTaskConfig = string.Empty;
            string sTaskName = string.Empty;
            string sTaskDesc = string.Empty;
            int iStatus = 0;
            string sSysModuleName = string.Empty;
            string sCountryShortCode = string.Empty;
            switch (sFunctionName)
            {
                case "GET_TABLE":
                    {
                        if (nNumParms != 1)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Give to GET_TABLEID Function (1 is required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParm = sTmpArray[0].Trim();
                        lTemp = GetTableID(sParm);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("System Table Name Specified in GET_TABLEID call is Invalid.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case "ATTACH_TABLE":
                    {
                        //ERROR - not supported
                        strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                        strErrorMessage.AppendLine("Function- " + sFunctionName + " macro is no longer supported.");
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                        return false;
                    }
                case "REATTACH_TABLE":
                    {
                        strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                        strErrorMessage.AppendLine("Function- " + sFunctionName + " macro is no longer supported.");
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                        return false;
                    }
                case "NEXT_UID":
                    {
                        if (nNumParms != 1)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to NEXT_UID Function (1 is required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParm = sTmpArray[0].Trim();

                        lTemp = DisplayDBUpgrade.GetNextUID(sParm);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("System Table Name Specified in NEXT_UID call is Invalid OR Unable to Obtain Glossary Unique ID.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case "QUERY":
                case "QUERYSEC":
                    {
                        if (nNumParms != 1)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to Query Function (1 is required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParm = sTmpArray[0].Trim();
                        db = (sFunctionName == "QUERY") ? DisplayDBUpgrade.dbLookup : ADONetDbAccess.DbType(strDBConnString);
                        DbReader drQuery = null;
                        using (drQuery = ADONetDbAccess.ExecuteReader(strDBConnString, sParm))
                        {
                            sParmArray[nRegister] = (!drQuery.Read()) ? String.Empty : drQuery[0].ToString();
                        }

                        return true;
                    }
                case "ADD_CODE":
                    {
                        if (nNumParms != 5 & nNumParms != 6)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_CODE Function (5 or 6 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return true;
                        }

                        sSC = sTmpArray[0].Trim();
                        iNLSCode = Convert.ToInt32(sTmpArray[1]);
                        sDescription = sTmpArray[2].Trim();
                        sSysCodeTable = sTmpArray[3].Trim();
                        lRelCodeID = Convert.ToInt32(sTmpArray[4]);

                        lLOB = (sTmpArray.Count == 6) ? Convert.ToInt32(sTmpArray[5]) : 0;

                        lTemp = AddCode(sSC, iNLSCode, sDescription, sSysCodeTable, lRelCodeID, lLOB, "", type, oDBCName);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_CODE call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case "ADD_PI_MAPPING":
                    {
                        if (nNumParms != 5 & nNumParms != 6)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_CODE Function (5 or 6 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return true;
                        }

                        sSC = sTmpArray[0].Trim();
                        iNLSCode = Convert.ToInt32(sTmpArray[1]);
                        sDescription = sTmpArray[2].Trim();
                        sSysCodeTable = sTmpArray[3].Trim();
                        lRelCodeID = Convert.ToInt32(sTmpArray[4]);

                        lLOB = (sTmpArray.Count == 6) ? Convert.ToInt32(sTmpArray[5]) : 0;

                        if (!CheckIFPINewMappingAdded(sSC))
                        {
                            lTemp = AddCode(sSC, iNLSCode, sDescription, sSysCodeTable, lRelCodeID, lLOB, "", type, oDBCName);
                            if (lTemp > 0)
                                PIAddNewMappings(lTemp);

                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }

                case "ADD_STATE":
                    {
                        if (nNumParms != 5)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_STATE Function (6 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return true;
                        }
                        sSC = sTmpArray[0].Trim();
                        iNLSCode = Convert.ToInt32(sTmpArray[1]);
                        sDescription = sTmpArray[2].Trim();
                        sSysCodeTable = sTmpArray[3].Trim();
                        sCountryShortCode = sTmpArray[4];

                        lTemp = AddCode(sSC, iNLSCode, sDescription, sSysCodeTable, 0, lLOB, sCountryShortCode, type, oDBCName);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_CODE call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case "ADD_BR_FUNCTIONALITY":
                    {
                        if (nNumParms != 5)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_BR_FUNCTIONALITY Function (5 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return true;
                        }

                        string sFunctionalityName = sTmpArray[0].Trim();
                        string methodidentifier = sTmpArray[1].Trim();
                        string classname = sTmpArray[2].Trim();
                        string methodname = sTmpArray[3].Trim();
                        string modelname = sTmpArray[4].Trim();

                        lTemp = AddBRFunctionality(sFunctionalityName, methodidentifier, classname, methodname, modelname, type, oDBCName);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_BR_FUNCTIONALITY call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case "ADD_JURISDICTION":
                    {
                        if (nNumParms != 8)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_JURISDICTION Function (8 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sStateID = sTmpArray[0].Trim();
                        sStateName = sTmpArray[1].Trim();
                        dEmployerLiability = Convert.ToDouble(sTmpArray[2]);
                        dMaxClaimAmount = Convert.ToDouble(sTmpArray[3]);
                        iRatingMethodCOde = Convert.ToInt32(sTmpArray[4]);
                        iUSLLimit = Convert.ToInt32(sTmpArray[5]);
                        iWeightingStepVal = Convert.ToInt32(sTmpArray[6]);
                        iDeletedFlag = Convert.ToInt32(sTmpArray[7]);

                        lTemp = AddJurisdiction(sStateID, sStateName, dEmployerLiability, dMaxClaimAmount, iRatingMethodCOde, iUSLLimit, iWeightingStepVal, iDeletedFlag, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_STATE_FIELD call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case "ADD_JURISDICTIONAL_FROI":
                    {
                        if (nNumParms != 7)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_JURISDICTIONAL_FROI Function (7 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sStateID = sTmpArray[0].Trim();
                        sFormName = sSQLStringLiteral(sTmpArray[1].Trim()); //prevent SQL errors if single quote appears in form name
                        sFileName = sTmpArray[2].Trim();
                        iActiveFLag = Convert.ToInt32(sTmpArray[3]);

                        if (String.IsNullOrEmpty(sTmpArray[4]))
                        {
                            sTmpArray[4] = "no value";
                        }

                        sHashCRC = sTmpArray[4].Trim();
                        iPrimaryFormFlag = Convert.ToInt32(sTmpArray[5]);
                        iLineOfBusCode = Convert.ToInt32(sTmpArray[6]);

                        lTemp = AddJurisdictionalFROI(Convert.ToInt32(sStateID), sFormName, sFileName, iActiveFLag, sHashCRC, iPrimaryFormFlag, iLineOfBusCode, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_STATE_FIELD call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case "ADD_STATE_FIELD":
                    {
                        if ((nNumParms != 11) && (nNumParms != 12))
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to ADD_STATE_FIELD Function (11 or 12 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sStateTable = sTmpArray[0].Trim();
                        sUserPrompt = sTmpArray[1].Trim();
                        sSysFieldName = sTmpArray[2].Trim();
                        lFieldType = Convert.ToInt32(sTmpArray[3]);
                        lFieldSize = Convert.ToInt32(sTmpArray[4]);
                        bRequired = Convert.ToInt32(sTmpArray[5]) != 0;
                        bDeleted = Convert.ToInt32(sTmpArray[6]) != 0;
                        bLookup = Convert.ToInt32(sTmpArray[7]) != 0;
                        bIsPatterned = Convert.ToInt32(sTmpArray[8]) != 0;
                        sPattern = sTmpArray[9].Trim();
                        sCodeTable = sTmpArray[10].Trim();
                        string sCurrencyType = string.Empty;
                        if (sTmpArray.Count > 11)
                        {
                            sCurrencyType = sTmpArray[11].Trim();
                        }
                        lTemp = AddStateField(sStateTable, sUserPrompt, sSysFieldName, lFieldType, lFieldSize, bRequired, bDeleted, bLookup, bIsPatterned, sPattern, sCodeTable, sCurrencyType, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_STATE_FIELD call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return true;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case "ADD_STATE_FIELD_2":
                    {
                        strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                        strErrorMessage.AppendLine("Function- " + sFunctionName + " macro is no longer supported.");
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                        return false;
                    }
                case ("ADD_MERGE_DICTIONARY"):
                    {
                        if (nNumParms != 8)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_MERGE_DICTIONARY Function (8 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        iCatID = Convert.ToInt32(sTmpArray[0]);
                        sFieldName = sTmpArray[1].Trim();
                        sFieldDesc = sTmpArray[2].Trim();
                        sFieldTable = sTmpArray[3].Trim();
                        sFieldType = sTmpArray[4].Trim();
                        sOptMask = sTmpArray[5].Trim();
                        sDisplayCat = sTmpArray[6].Trim();
                        sCodeTable = sTmpArray[7].Trim();

                        lTemp = AddMergeDictionaryLine(iCatID, sFieldName, sFieldDesc, sFieldTable, sFieldType, sOptMask, sDisplayCat, sCodeTable, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_MERGE_DICTIONARY call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case ("ADD_CONFIG_KEYS"):
                    {
                        if (nNumParms != 4)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_CONFIG_KEYS Function (4 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return false;
                        }

                        iSectionID = Convert.ToInt32(sTmpArray[0]);
                        sName = sTmpArray[1].Trim();
                        sValue = sTmpArray[2].Trim();
                        sDataType = sTmpArray[3].Trim();

                        AddConfigKey(iSectionID, sName, sValue, sDataType, type, oDBCName, iLineCount);
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case ("ADD_CONFIG_SECTIONS"):
                    {
                        if (nNumParms != 1)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_CONFIG_SECTIONS Function (1 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return false;
                        }


                        sName = sTmpArray[0].Trim();
                        lTemp = AddConfigSection(sName, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {

                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_CONFIG_SECTIONS call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());

                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case ("ADD_CONFIGURATION"):
                    {
                        if (nNumParms != 2)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_CONFIGURATION Function (2 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return false;
                        }
                        string configName = sTmpArray[0].Trim();
                        string configType = sTmpArray[1].Trim();
                        lTemp = AddConfiguration(configName, configType, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_CONFIGURATION call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return false;
                        }
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case ("ADD_SEARCH_DICTIONARY"):
                    {
                        if (nNumParms != 8)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_SEARCH_DICTIONARY Function (8 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        iCatID = Convert.ToInt32(sTmpArray[0]);
                        sFieldName = sTmpArray[1].Trim();
                        sFieldDesc = sTmpArray[2].Trim();
                        sFieldTable = sTmpArray[3].Trim();
                        sFieldType = sTmpArray[4].Trim();
                        sOptMask = sTmpArray[5].Trim();
                        sDisplayCat = sTmpArray[6].Trim();
                        sCodeTable = sTmpArray[7].Trim();

                        lTemp = AddSearchDictionaryLine(iCatID, sFieldName, sFieldDesc, sFieldTable, sFieldType, sOptMask, sDisplayCat, sCodeTable, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_SEARCH_DICTIONARY call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                case ("ADD_PARMS_NAME_VALUE"):
                    {
                        if (nNumParms != 4)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_PARMS_NAME_VALUE Function (4 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmName = sTmpArray[0];
                        sParmValue = sTmpArray[1].Trim();
                        sParmDesc = sTmpArray[2].Trim();
                        sParmDataType = sTmpArray[3].Trim();

                        lTemp = AddParmsNameValueLine(sParmName, sParmValue, sParmDesc, sParmDataType, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_PARMS_NAME_VALUE call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                case ("ADD_WCP_FORM"):
                    #region ADD_WCP_FORM
                    {
                        if (nNumParms != 9)
                        {
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_WCP_FORM Function (9 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        iStateRowID = Convert.ToInt32(sTmpArray[0]);
                        iFormCategory = Convert.ToInt32(sTmpArray[1]);
                        sFormTitle = sTmpArray[2].Trim();
                        sFormName = sTmpArray[3].Trim();
                        sFileName = sTmpArray[4].Trim();
                        iActiveFLag = Convert.ToInt32(sTmpArray[5]);

                        if (String.IsNullOrEmpty(sTmpArray[6]))
                        {
                            sTmpArray[6] = "no value";
                        }

                        sHashCRC = sTmpArray[6].Trim();
                        iPrimaryFormFlag = Convert.ToInt32(sTmpArray[7]);
                        iLineOfBusCode = Convert.ToInt32(sTmpArray[8]);

                        #region debug
                        //STATE_ROW_ID:  	 52
                        //FORM_CATEGORY: 	 -1
                        //FORM_ID: 	         1820
                        //FORM_TITLE: 	     CARRIER'S REQUEST FOR REDUCTION OF INCOME BENEFITS DUE TO CONTRIBUTION
                        //FORM_NAME: 	     DWC 33
                        //FILE_NAME: 	     tx_dwc-33_20051001.pdf
                        //ACTIVE_FLAG: 	     0
                        //HASH_CRC: 	     no value
                        //PRIMARY_FORM_FLAG: -1
                        //LINE_OF_BUS_CODE:  243

                        //[ASSIGN %%2=ADD_WCP_FORM(%%1,
                        //                         -1,
                        //                         CARRIER'S REQUEST FOR REDUCTION OF INCOME BENEFITS DUE TO CONTRIBUTION,
                        //                         TWCC DWC 33,
                        //                         TX_TWCC-DWC33_20051001.pdf,
                        //                         0,
                        //                         ,
                        //                         -1,
                        //                         243)]
                        #endregion
                        lTemp = AddWCPForm(iStateRowID, iFormCategory, sFormTitle, sFormName, sFileName, iActiveFLag, sHashCRC, iPrimaryFormFlag, iLineOfBusCode, type, oDBCName, iLineCount);
                        #region debug
                        //COLUMN_NAME       C_DATATYPE C_LENGTH
                        //----------------- ---------- --------
                        //STATE_ROW_ID      NUMBER     22
                        //FORM_CATEGORY     NUMBER     22
                        //FORM_TITLE        VARCHAR2   128
                        //FORM_NAME         VARCHAR2   64
                        //FILE_NAME         VARCHAR2   64
                        //ACTIVE_FLAG       NUMBER     22
                        //HASH_CRC          VARCHAR2   128
                        //PRIMARY_FORM_FLAG NUMBER     22
                        //LINE_OF_BUS_CODE  NUMBER     22
                        //FORM_ID           NUMBER     22
                        #endregion

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_WCP_FORM call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_WCP_FORM call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_CL_FORM"):
                    #region ADD_CL_FORM
                    {
                        if (nNumParms != 9)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_CL_FORM Function (9 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_CL_FORM Function (9 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        iStateRowID = Convert.ToInt32(sTmpArray[0]);
                        iFormCategory = Convert.ToInt32(sTmpArray[1]);
                        sFormTitle = sTmpArray[2].Trim();
                        sFormName = sTmpArray[3].Trim();
                        sFileName = sTmpArray[4].Trim();
                        iActiveFLag = Convert.ToInt32(sTmpArray[5]);

                        if (String.IsNullOrEmpty(sTmpArray[6].Trim()))
                        {
                            sTmpArray[6] = "no value";
                        }

                        sHashCRC = sTmpArray[6].Trim();
                        iPrimaryFormFlag = Convert.ToInt32(sTmpArray[7]);
                        iLineOfBusCode = Convert.ToInt32(sTmpArray[8]);

                        lTemp = AddClaimForm(iStateRowID, iFormCategory, sFormTitle, sFormName, sFileName, iActiveFLag, sHashCRC, iPrimaryFormFlag, iLineOfBusCode, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_CL_FORM call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_CL_FORM call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_EV_FORM"):
                    #region ADD_EV_FORM
                    {
                        if (nNumParms != 9)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_EV_FORM Function (9 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_EV_FORM Function (9 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        iStateRowID = Convert.ToInt32(sTmpArray[0]);
                        iFormCategory = Convert.ToInt32(sTmpArray[1]);
                        sFormTitle = sTmpArray[2].Trim();
                        sFormName = sTmpArray[3].Trim();
                        sFileName = sTmpArray[4].Trim();
                        iActiveFLag = Convert.ToInt32(sTmpArray[5]);

                        if (String.IsNullOrEmpty(sTmpArray[6].Trim()))
                        {
                            sTmpArray[6] = "no value";
                        }

                        sHashCRC = sTmpArray[6].Trim();
                        iPrimaryFormFlag = Convert.ToInt32(sTmpArray[7]);
                        iLineOfBusCode = Convert.ToInt32(sTmpArray[8]);

                        lTemp = AddEventForm(iStateRowID, iFormCategory, sFormTitle, sFormName, sFileName, iActiveFLag, sHashCRC, iPrimaryFormFlag, iLineOfBusCode, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_EV_FORM call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_EV_FORM call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_GLOSSARY"):
                    #region ADD_GLOSSARY
                    {
                        if (!Enumerable.Range(4, 5).Contains(nNumParms))
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_GLOSSARY Function (4 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_GLOSSARY Function (4 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        lTemp = UpdateGlossary(sTmpArray[0].Trim(), sTmpArray[1].Trim(), Convert.ToInt32(sTmpArray[2]), Convert.ToInt32(sTmpArray[3]), 0, sTmpArray.ElementAtOrDefault(4) ?? "");

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_GLOSSARY call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_GLOSSARY call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_GLOSSARY_EX"):
                    #region ADD_GLOSSARY_EX
                    {
                        if (!Enumerable.Range(5, 6).Contains(nNumParms))
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_GLOSSARY_EX Function (5 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_GLOSSARY_EX Function (5 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        lTemp = UpdateGlossary(sTmpArray[0].Trim(), sTmpArray[1].Trim(), Convert.ToInt32(sTmpArray[2]), Convert.ToInt32(sTmpArray[3]), Convert.ToInt32(sTmpArray[4]), sTmpArray.ElementAtOrDefault(5) ?? "");

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_GLOSSARY_EX call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_GLOSSARY_EX call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("WCPFORMS_DUALCASEOFF"):
                    #region WCPFORMS_DUALCASEOFF
                    {
                        if (nNumParms != 1)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the WCPFORMS_DUALCASEOFF Function (1 is required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the WCPFORMS_DUALCASEOFF Function (1 is required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        lTemp = WCPFormsDualCaseOff(sTmpArray[0].Trim());

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("- Error Msg: Form " + sTmpArray[0].Trim() + " could not be found to validate case, please run complete form installer.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            //DisplayDBUpgrade.bStop = true;
                            //return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_PERMISSION_ENABLED"):
                    #region ADD_PERMISSION_ENABLED
                    {
                        if (nNumParms != 4)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_PERMISSION_ENABLED Function (4 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_PERMISSION_ENABLED Function (4 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        lTemp = AddPermissions(Convert.ToInt32(sTmpArray[0]), sTmpArray[1].Trim(), Convert.ToInt32(sTmpArray[2]), Convert.ToInt32(sTmpArray[3]), DisplayDBUpgrade.g_dbMake, true);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_PERMISSION_ENABLED call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_PERMISSION_ENABLED call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                case ("ADD_PERMISSION_DISABLED"):
                    #region ADD_PERMISSION_DISABLED
                    {
                        if (nNumParms != 4)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_PERMISSION_DISABLED Function (4 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_PERMISSION_ENABLED Function (4 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        lTemp = AddPermissions(Convert.ToInt32(sTmpArray[0]), sTmpArray[1].Trim(), Convert.ToInt32(sTmpArray[2]), Convert.ToInt32(sTmpArray[3]), DisplayDBUpgrade.g_dbMake, false);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_PERMISSION_DISABLED call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_PERMISSION_ENABLED call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion

                //rkulavil:RMA-27359 starts
                case ("ADD_PERMISSION_BASED_ON_OTHER_FUNCTIONID"):
                    #region ADD_PERMISSION_BASED_ON_OTHER_FUNCTIONID
                    {
                        if (nNumParms != 5)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_PERMISSION_BASED_ON_OTHER_FUNCTION Function (5 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            return false;
                        }

                        lTemp = AddPermissionsBasedOnOtherFunction(Convert.ToInt32(sTmpArray[0]), sTmpArray[1].Trim(), Convert.ToInt32(sTmpArray[2]), Convert.ToInt32(sTmpArray[3]), Convert.ToInt32(sTmpArray[4]));

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_PERMISSION_BASED_ON_OTHER_FUNCTION call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                //rkulavil:RMA-27359 ends
                case ("DATABASE_UPGRADE_A"):
                    #region DATABASE_UPGRADE_A
                    //TODO:
                    //;jtodd22 01/27/2008 failure to create a key does not stop the upgrade dead.
                    //;jtodd22 01/27/2008 the create statement is put into the Forms DB Upgrade Exe to kill 
                    //;jtodd22 01/27/2008 the upgrade before more damage is done.
                    //[ASSIGN %%2=DATABASE_UPGRADE_A()]
                    {
                        if (nNumParms != 1)
                        {
                            //ERROR - incorrect number of parameters to DATABASE_UPGRADE_A function
                            strErrorMessage.AppendLine("--- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to DATABASE_UPGRADE_A Function (1 is required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br />Incorrect Number of Parameters Given to DATABASE_UPGRADE_A Function (1 is required).", "error", eWizardButtonState.False, String.Empty);
                            DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        sParm = sTmpArray[0].Trim();

                        lTemp = DataBaseUpgradeA(DisplayDBUpgrade.g_dbMake, type, oDBCName);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - System Table Name Not Found
                            strErrorMessage.AppendLine("--- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the DATABASE_UPGRADE_A call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br />One or more parameters to the DATABASE_UPGRADE_A call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                case ("ADD_TASK_MANAGER_JOB"):
                    #region ADD_TASK_MANAGER
                    {
                        if (nNumParms != 5)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_TASK_MANAGER Function (8 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> Incorrect Number of Parameters Given to the ADD_SEARCH_DICTIONARY Function (8 are required).", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }


                        sTaskName = sTmpArray[0].Trim();
                        sTaskDesc = sTmpArray[1].Trim();
                        sTaskConfig = sTmpArray[2].Trim();
                        iStatus = Convert.ToInt32(sTmpArray[3]);
                        sSysModuleName = sTmpArray[4].Trim();

                        //lTemp = AddSearchDictionaryLine(iCatID, sFieldName, sFieldDesc, sFieldTable, sFieldType, sOptMask, sDisplayCat, sCodeTable);
                        lTemp = AddTaskManagerLine(sTaskName, sTaskDesc, sTaskConfig, iStatus, sSysModuleName, type, oDBCName, iLineCount);

                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_TASK_MANAGER call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);

                            //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> One or more parameters to the ADD_TASK_MANAGER call failed OR the call itself failed.", "error", eWizardButtonState.False, String.Empty);
                            //DisplayDBUpgrade.bStop = true;

                            return false;
                        }

                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();

                        return true;
                    }
                #endregion
                //Deb ML changes
                case ("ADD_PAGE_INFO"):
                    #region ADD_PAGE_INFO
                    {
                        if (nNumParms != 3)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_PAGE_INFO Function (3 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        lTemp = AddPageInfo(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), sTmpArray[2].Trim());
                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_PAGE_INFO call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                case ("ADD_LOCAL_RESOURCE"):
                    #region ADD_LOCAL_RESOURCE
                    {
                        if (nNumParms == 9)
                        {
                            sTmpArray.Add(string.Empty);
                            sTmpArray.Add(string.Empty);
                            lTemp = AddLocalResource(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), Convert.ToInt32(sTmpArray[2]), sTmpArray[3].Trim(), Convert.ToInt32(sTmpArray[4]), sTmpArray[5].Trim(), sTmpArray[6].Trim(), sTmpArray[7].Trim(), sTmpArray[8].Trim(), DisplayDBUpgrade.g_dbMake);
                        }
                        else if (nNumParms == 11)
                        {
                            lTemp = AddLocalResource(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), Convert.ToInt32(sTmpArray[2]), sTmpArray[3].Trim(), Convert.ToInt32(sTmpArray[4]), sTmpArray[5].Trim(), sTmpArray[6].Trim(), sTmpArray[7].Trim(), sTmpArray[8].Trim(), DisplayDBUpgrade.g_dbMake, sTmpArray[9].Trim(), sTmpArray[10].Trim());
                        }

                        else
                        {
                          //ERROR incorrect number of parameters for function
                           strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                           strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_LOCAL_RESOURCE Function (9 are required). and Page id is " + sTmpArray[0]);
                           DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                           return false;
                        }

                        
                        if (lTemp == 0)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_LOCAL_RESOURCE call failed OR the call itself failed.  and Page id is " + sTmpArray[0]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                case ("ADD_GLOBAL_RESOURCE"):
                    #region ADD_GLOBAL_RESOURCE
                    {
                        if (nNumParms != 8)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_GLOBAL_RESOURCE Function (8 are required). and Key Name is " + sTmpArray[2]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        lTemp = AddGlobalResource(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), sTmpArray[2].Trim(), Convert.ToInt32(sTmpArray[3]), sTmpArray[4].Trim(), sTmpArray[5].Trim(), sTmpArray[6].Trim(), sTmpArray[7].Trim(), DisplayDBUpgrade.g_dbMake);
                        if (lTemp < 1)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_GLOBAL_RESOURCE call failed OR the call itself failed.  and Key Name is " + sTmpArray[2]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                case ("ADD_MDI_MENU"):
                    #region ADD_MDI_MENU
                    {
                        if (nNumParms != 4)
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_MDI_MENU Function (3 are required).");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        string sMDIMenuPath = GetScriptPath(GetSystemPath(), sTmpArray[1]);
                        string sChilScreenPath = GetScriptPath(GetSystemPath(), sTmpArray[2]);
                        string sChildScreenUxPath = GetScriptPath(GetSystemPath(), sTmpArray[3]);
                        //string sUXMDIMenuPath = GetScriptPath(GetSystemPath(), sTmpArray[4]);
                        int iCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, "SELECT COUNT(*) FROM MDI_MENU WHERE LANGUAGE_CODE=" + sTmpArray[0].Trim());
                        if (iCount > 0)
                        {
                            XmlDocument domMDIMenu = new XmlDocument();
                            XmlDocument domChildScreen = new XmlDocument();
                            XmlDocument domUxChildScreen = new XmlDocument();
                            domMDIMenu.Load(sMDIMenuPath);
                            domChildScreen.Load(sChilScreenPath);
                            domUxChildScreen.Load(sChildScreenUxPath);
                            //string sUXMdiMenu = File.ReadAllText(sUXMDIMenuPath);
                            //string sSQL = "UPDATE MDI_MENU SET MDIMENU_XML=~MDIMENUXML~,UX_MDIMENU=~UXMDIMENUXML~, CHILDSCREEN_XML=~CHILDSCREENXML~,UX_CHILDSCREEN_XML = ~UXCHILDSCREENXML~,DTTM_RCD_LAST_UPD=~DBDATETIME~ WHERE LANGUAGE_CODE=" + sTmpArray[0].Trim();
                            string sSQL = "UPDATE MDI_MENU SET MDIMENU_XML=~MDIMENUXML~, CHILDSCREEN_XML=~CHILDSCREENXML~,UX_CHILDSCREEN_XML = ~UXCHILDSCREENXML~,DTTM_RCD_LAST_UPD=~DBDATETIME~ WHERE LANGUAGE_CODE=" + sTmpArray[0].Trim();
                            NameValueCollection nvColl = new NameValueCollection();
                            nvColl.Add("~MDIMENUXML~", domMDIMenu.OuterXml);
                            //nvColl.Add("~UXMDIMENUXML~", sUXMdiMenu);
                            nvColl.Add("~CHILDSCREENXML~", domChildScreen.OuterXml);
                            nvColl.Add("~UXCHILDSCREENXML~", domUxChildScreen.OuterXml);
                            nvColl.Add("~DBDATETIME~", ToDbDateTime(DateTime.Now));
                            lTemp = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sSQL, nvColl);
                        }
                        else
                        {
                            XmlDocument domMDIMenu = new XmlDocument();
                            XmlDocument domChildScreen = new XmlDocument();
                            XmlDocument domUxChildScreen = new XmlDocument();
                            domMDIMenu.Load(sMDIMenuPath);
                            domChildScreen.Load(sChilScreenPath);
                            domUxChildScreen.Load(sChildScreenUxPath);
                            //string sUXMdiMenu = File.ReadAllText(sUXMDIMenuPath);
                            //string sSQL = string.Format("INSERT INTO MDI_MENU(LANGUAGE_CODE,MDIMENU_XML,UX_MDIMENU,CHILDSCREEN_XML,UX_CHILDSCREEN_XML,DTTM_RCD_LAST_UPD) VALUES({0},~MDIMENUXML~,~UXMDIMENUXML~,~CHILDSCREENXML~,~UXCHILDSCREENXML~,~DBDATETIME~)", sTmpArray[0].Trim());
                            string sSQL = string.Format("INSERT INTO MDI_MENU(LANGUAGE_CODE,MDIMENU_XML,CHILDSCREEN_XML,UX_CHILDSCREEN_XML,DTTM_RCD_LAST_UPD) VALUES({0},~MDIMENUXML~,~CHILDSCREENXML~,~UXCHILDSCREENXML~,~DBDATETIME~)", sTmpArray[0].Trim());
                            NameValueCollection nvColl = new NameValueCollection();
                            nvColl.Add("~MDIMENUXML~", domMDIMenu.OuterXml);
                            //nvColl.Add("~UXMDIMENUXML~", sUXMdiMenu);
                            nvColl.Add("~CHILDSCREENXML~", domChildScreen.OuterXml);
                            nvColl.Add("~UXCHILDSCREENXML~", domUxChildScreen.OuterXml);
                            nvColl.Add("~DBDATETIME~", ToDbDateTime(DateTime.Now));
                            lTemp = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sSQL, nvColl);
                        }
                        if (lTemp < 1)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_MDI_MENU call failed OR the call itself failed.");
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                //Deb ML changes
                case ("ADD_USER_GRID_STATE"):
                    #region ADD_USER_GRID_STATE
                    {
                        if (nNumParms == 5)
                        {

                            lTemp = AddUserGridState(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), sTmpArray[2].Trim(), sTmpArray[3].Trim(), DisplayDBUpgrade.g_dbMake, sTmpArray[4].Trim());
                        }
                        else if (nNumParms == 4)
                        {

                            lTemp = AddUserGridState(Convert.ToInt32(sTmpArray[0]), Convert.ToInt32(sTmpArray[1]), sTmpArray[2].Trim(), sTmpArray[3].Trim(), DisplayDBUpgrade.g_dbMake);
                        }
                        else
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_USER_GRID_STATE Function (4 or 5 are required). and Key Name is " + sTmpArray[2]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }

                        if (lTemp < 1)
                        {
                            //ERROR - Error in script - parameters missing or call failed
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("One or more parameters to the ADD_USER_GRID_STATE call failed OR the call itself failed.  and Key Name is " + sTmpArray[2]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString(), oDBCName, GetErrorDic(sScriptFileName, iLineCount, strErrorMessage.ToString(), "", oDBCName), type);
                            return false;
                        }
                        //if successful, place value in designated register
                        sParmArray[nRegister] = lTemp.ToString().Trim();
                        return true;
                    }
                #endregion
                //rgulati9 - RMA-60332 begins
                case "ADD_CODE_RELATIONSHIP":
                    #region ADD_CODE_RELATIONSHIP 
                    {
                        if (nNumParms == 5)
                        {
                            string sRelTypeShortCode = sTmpArray[0];
                            string sCode1ShortCode = sTmpArray[1];
                            string sCode1TableName = sTmpArray[2];
                            string sCode2ShortCode = sTmpArray[3];
                            string sCode2TableName = sTmpArray[4];
                            int sMapping = 0;
                            bool bResult;

                            bResult = AddCodeRelationship(sRelTypeShortCode, sCode1ShortCode, sCode1TableName, sCode2ShortCode, sCode2TableName, sMapping, strDBConnString);
                            if (!bResult)
                            {
                                //ERROR: code1 or code2 returned is 0
                                strErrorMessage.AppendLine("ADD_CODE_RELATIONSHIP ERROR: Incorrect parameters entered (Note: Parameters are case-sensitive).");
                                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            }
                            return bResult;
                        }
                        else
                        {
                            //ERROR incorrect number of parameters for function
                            strErrorMessage.AppendLine("-- Error Msg: Pseudo Statement Syntax Error");
                            strErrorMessage.AppendLine("Incorrect Number of Parameters Given to the ADD_CODE_RELATIONSHIP Function (5 are required). and RelTypeShortCode Name is " + sTmpArray[0]);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());
                            return false;
                        }
                    }
                #endregion
                //rgulati9 - RMA-60332 ends
                default:
                    #region unsupported functions
                    {
                        //ERROR - UNSUPPORTED FUNCTION
                        strErrorMessage.AppendLine("--- Error Msg: Pseudo Statement Syntax Error");
                        strErrorMessage.AppendLine("This ASSIGN subfunction is unsupported (" + sFunctionName + ").");
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strErrorMessage.ToString());

                        //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br /><br /> This ASSIGN subfunction is unsupported (" + sFunctionName + ").", "error", eWizardButtonState.False, String.Empty);
                        //DisplayDBUpgrade.bStop = true;

                        return false;
                    }
                    #endregion
            }
        }
        #region FUNCTION STATEMENT FUNCTIONS
        //Deb ML changes
        /// <summary>
        /// Add Page Info
        /// </summary>
        /// <param name="iPageID"></param>
        /// <param name="iDSNId"></param>
        /// <param name="sPageName"></param>
        /// <returns></returns>
        private static int AddPageInfo(int iPageID, int iDSNId, string sPageName)
        {
            string sSQL = "SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_ID =" + iPageID + " AND DATA_SOURCE_ID=" + iDSNId;
            int PageID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL);
            if (PageID != 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                dbWriter.Tables.Add("PAGE_INFO");
                dbWriter.Where.Add((String.Format("PAGE_ID={0}", iPageID)));
                dbWriter.Fields.Add("PAGE_ID", iPageID);
                dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                dbWriter.Fields.Add("PAGE_NAME", sPageName);
                dbWriter.Execute();
                return PageID;
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                dbWriter.Tables.Add("PAGE_INFO");
                dbWriter.Fields.Add("PAGE_ID", iPageID);
                dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                dbWriter.Fields.Add("PAGE_NAME", sPageName);
                dbWriter.Execute();
            }
            return iPageID;
        }

        /// <summary>
        /// Add Local resource
        /// </summary>
        /// <param name="iPageID"></param>
        /// <param name="iDSNId"></param>
        /// <param name="iLangId"></param>
        /// <param name="sKeyName"></param>
        /// <param name="iType"></param>
        /// <param name="sResValue"></param>
        /// <param name="sAddDate"></param>
        /// <param name="sUpdateDate"></param>
        /// <param name="sUser"></param>
        /// <param name="db"></param>
        /// <param name="sSectionname"></param>
        /// <param name="sKeywords"></param>
        /// <returns></returns>
        private static int AddLocalResource(int iPageID, int iDSNId, int iLangId, string sKeyName, int iType, string sResValue, string sAddDate, string sUpdateDate, string sUser, int db, string sSectionname = "", string sKeywords = "")
        {
            sResValue = sResValue.Replace("<replacecomma>", ",");// for replacing ; with ,
            if (string.IsNullOrEmpty(sAddDate))
                sAddDate = ToDbDateTime(DateTime.Now);
            if (string.IsNullOrEmpty(sUpdateDate))
                sUpdateDate = ToDbDateTime(DateTime.Now);
            string sSQL = "SELECT LOCAL_RESOURCE_ID FROM LOCAL_RESOURCE WHERE PAGE_ID =" + iPageID + " AND DATA_SOURCE_ID=" + iDSNId + " AND LANGUAGE_ID=" + iLangId + " AND RESOURCE_KEY='" + sKeyName + "'";
            int iResId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL);
            if (iResId != 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                dbWriter.Tables.Add("LOCAL_RESOURCE");
                dbWriter.Where.Add((String.Format("LOCAL_RESOURCE_ID={0}", iResId)));
                dbWriter.Fields.Add("PAGE_ID", iPageID);
                dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                dbWriter.Fields.Add("SECTION_NAME",sSectionname);
                dbWriter.Fields.Add("KEYWORDS",sKeywords);
                iResId = dbWriter.Execute();
                return iResId;
            }
            else
            {
                if (db == RiskmasterDBTypes.DBMS_IS_SQLSRVR)
                {
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("LOCAL_RESOURCE");
                    dbWriter.Fields.Add("PAGE_ID", iPageID);
                    dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                    dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                    dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                    dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                    dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                    dbWriter.Fields.Add("DTTM_RCD_ADDED", sAddDate);
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                    dbWriter.Fields.Add("ADDED_BY_USER", sUser);
                    dbWriter.Fields.Add("SECTION_NAME", sSectionname);
                    dbWriter.Fields.Add("KEYWORDS", sKeywords);
                    iResId = dbWriter.Execute();
                }
                else if (db == RiskmasterDBTypes.DBMS_IS_ORACLE)
                {
                    int iNextId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, "SELECT SEQ_LOCAL_RESOURCE_ID.NEXTVAL FROM DUAL");
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("LOCAL_RESOURCE");
                    dbWriter.Fields.Add("LOCAL_RESOURCE_ID", iNextId);
                    dbWriter.Fields.Add("PAGE_ID", iPageID);
                    dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                    dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                    dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                    dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                    dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                    dbWriter.Fields.Add("DTTM_RCD_ADDED", sAddDate);
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                    dbWriter.Fields.Add("ADDED_BY_USER", sUser);
                    dbWriter.Fields.Add("SECTION_NAME", sSectionname);
                    dbWriter.Fields.Add("KEYWORDS", sKeywords);
                    iResId = dbWriter.Execute();
                }
            }
            return iResId;
        }

        /// <summary>
        /// Add Global Resource
        /// </summary>
        /// <param name="iDSNId"></param>
        /// <param name="iLangId"></param>
        /// <param name="sKeyName"></param>
        /// <param name="iType"></param>
        /// <param name="sResValue"></param>
        /// <param name="sAddDate"></param>
        /// <param name="sUpdateDate"></param>
        /// <param name="sUser"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        private static int AddGlobalResource(int iDSNId, int iLangId, string sKeyName, int iType, string sResValue, string sAddDate, string sUpdateDate, string sUser, int db)
        {
            sResValue = sResValue.Replace("<replacecomma>", ",");// for replacing ; with ,
            if (string.IsNullOrEmpty(sAddDate))
                sAddDate = ToDbDateTime(DateTime.Now);
            if (string.IsNullOrEmpty(sUpdateDate))
                sUpdateDate = ToDbDateTime(DateTime.Now);
            string sSQL = "SELECT GLOBAL_RESOURCE_ID FROM GLOBAL_RESOURCE WHERE DATA_SOURCE_ID=" + iDSNId + " AND LANGUAGE_ID=" + iLangId + " AND RESOURCE_KEY='" + sKeyName + "'";
            int iResId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL);
            if (iResId != 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                dbWriter.Tables.Add("GLOBAL_RESOURCE");
                dbWriter.Where.Add((String.Format("GLOBAL_RESOURCE_ID={0}", iResId)));
                dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                dbWriter.Fields.Add("ADDED_BY_USER", sUser);
                iResId = dbWriter.Execute();
                return iResId;
            }
            else
            {
                if (db == RiskmasterDBTypes.DBMS_IS_SQLSRVR)
                {
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("GLOBAL_RESOURCE");
                    dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                    dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                    dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                    dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                    dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                    dbWriter.Fields.Add("DTTM_RCD_ADDED", sAddDate);
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                    dbWriter.Fields.Add("ADDED_BY_USER", sUser);
                    iResId = dbWriter.Execute();
                }
                else if (db == RiskmasterDBTypes.DBMS_IS_ORACLE)
                {
                    int iNextId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, "SELECT SEQ_GLOBAL_RESOURCE_ID.NEXTVAL FROM DUAL");
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("GLOBAL_RESOURCE");
                    dbWriter.Fields.Add("GLOBAL_RESOURCE_ID", iNextId);
                    dbWriter.Fields.Add("DATA_SOURCE_ID", iDSNId);
                    dbWriter.Fields.Add("LANGUAGE_ID", iLangId);
                    dbWriter.Fields.Add("RESOURCE_KEY", sKeyName);
                    dbWriter.Fields.Add("RESOURCE_TYPE", iType);
                    dbWriter.Fields.Add("RESOURCE_VALUE", sResValue);
                    dbWriter.Fields.Add("DTTM_RCD_ADDED", sAddDate);
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", sUpdateDate);
                    dbWriter.Fields.Add("ADDED_BY_USER", sUser);
                    iResId = dbWriter.Execute();
                }
            }
            return iResId;
        }
        /// <summary>Gets a common date and time format using the 24-hour clock for RISKMASTER</summary>
        /// <param name="date">DateTime to be converted into Riskmaster Database date format "YYYYMMDDHHMMSS."</param>
        /// <returns>String value for DateTime date in "YYYYMMDDHHMMSS" format.</returns>
        /// <remarks>Returns "00000000000000" if DateTime is equal to DateTime.MinValue.
        /// Note: Modified 08.04.2005 to return 14 characters rather than 12.  This means
        /// seconds are included properly now.</remarks>
        public static string ToDbDateTime(DateTime date)
        {
            if (date == DateTime.MinValue)
                return "00000000000000";
            return date.ToString("yyyyMMddHHmmss");
        }
        //Deb ML changes

        /// <summary>
        /// add code to specified code table
        /// </summary>
        /// <param name="sShortCode"></param>
        /// <param name="iNLSCode"></param>
        /// <param name="sDescription"></param>
        /// <param name="sSysCodeTable"></param>
        /// <param name="lRelatedCodeID"></param>
        /// <param name="lLOB"></param>
        /// <returns></returns>
        public static int AddCode(string sShortCode, int iNLSCode, string sDescription, string sSysCodeTable, int lRelatedCodeID, int lLOB, string sCountryShortCode, DbUpgradeType type, string oDBCName)
        {
            if (!string.IsNullOrEmpty(sDescription))
            {
                sDescription = sDescription.Replace("<replacecomma>", ",");
            }

            bool bJustAddDesc = false;
            int lCodeID = 0;
            int lTableID = 0;
            int lAddCode = 0;
            string sSQL = String.Empty;
            string sqlInfo = String.Empty;
            int columnCount = 0;
            lTableID = GetTableID(sSysCodeTable);

            if (lTableID <= 0)
            {
                string strMessage = "-Error: " + sSysCodeTable + " is not a Valid Code Table Name";
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                return 0;
            }

            if (sSysCodeTable.ToUpper() == "STATES")
            {
                int CountryID = GetCodeIDWithShort(sCountryShortCode, GetTableID("COUNTRY"));
                //check for valid country                
                if (CountryID <= 0)
                {
                    string strMessage = "-Error: InValid Country Short Code for the state.";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                    return 0;
                }
                //see if this code already exists
                sSQL = "SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID = '" + sSQLStringLiteral(sShortCode.Trim()) + "' AND COUNTRY_ID = '" + sCountryShortCode + "'";
                lCodeID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

                if (lCodeID > 0)
                {
                    return lCodeID;
                }
                sSQL = "SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID = '" + sSQLStringLiteral(sShortCode.Trim()) + "' AND (COUNTRY_ID IS NULL OR COUNTRY_ID = '')";
                lCodeID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

                if (lCodeID > 0)
                {
                    sSQL = "UPDATE STATES SET COUNTRY_ID= '" + sCountryShortCode + "' WHERE STATE_ROW_ID= " + lCodeID;
                    ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
                    return lCodeID;
                }
                lCodeID = DisplayDBUpgrade.GetNextUID("STATES");

                if (lCodeID <= 0)
                {
                    string strMessage = "-Error: Unable to assign next ID for STATES table";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                    return 0;
                }

                sSQL = "INSERT INTO STATES (STATE_ROW_ID, STATE_ID, STATE_NAME, DELETED_FLAG, COUNTRY_ID)";
                sSQL += " VALUES (" + lCodeID + "," + "'" + sSQLStringLiteral(sShortCode.Trim()) + "','";
                sSQL += sSQLStringLiteral(sDescription.Trim()) + "', 0,'" + sCountryShortCode + "')";
                lCodeID = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                UpdateGlossaryTimeStamp("STATES");
                return lCodeID;
            }

            if (sSysCodeTable.ToUpper() == "COVERAGE_GROUP")
            {
                sSQL = "SELECT COVERAGE_GROUP_ID FROM COVERAGE_GROUP WHERE COV_GROUP = '" + sSQLStringLiteral(sShortCode.Trim()) + "'";
                lCodeID = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                string sTmpDate = string.Empty;
                sTmpDate = GetDateTimeFormat();
                string sUser = "SYSTEM";
                if (lCodeID > 0)
                {
                    InsertAggregateLimitforGroup(lCodeID, sTmpDate, sUser, type, oDBCName);
                    InsertCodeDescription(lCodeID, iNLSCode, sSQLStringLiteral(sShortCode.Trim()), sSQLStringLiteral(sDescription.Trim()));
                    return lCodeID;
                }

                lCodeID = DisplayDBUpgrade.GetNextUID("COVERAGE_GROUP");
                if (lCodeID <= 0)
                {
                    string strMessage = "-Error: Unable to assign next ID for COVERAGE_GROUP table";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                    return 0;
                }

                sSQL = string.Format("INSERT INTO COVERAGE_GROUP (COVERAGE_GROUP_ID, COV_GROUP, DELETED_FLAG,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,ADDED_BY_USER,UPDATED_BY_USER) VALUES ({0},'{1}',0,'{2}','{2}','{3}','{3}')", lCodeID, sSQLStringLiteral(sShortCode.Trim()), sTmpDate, sUser);
                ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
                UpdateGlossaryTimeStamp("COVERAGE_GROUP");
                InsertAggregateLimitforGroup(lCodeID, sTmpDate, sUser, type, oDBCName);
                InsertCodeDescription(lCodeID, iNLSCode, sSQLStringLiteral(sShortCode.Trim()), sSQLStringLiteral(sDescription.Trim()));
                return lCodeID;
            }

            sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + lTableID + " AND SHORT_CODE = '" +
                   sSQLStringLiteral(sShortCode.Trim()) + "'";
            lCodeID = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL));

            if (lCodeID > 0)
            {
                sSQL = "SELECT CODE_ID FROM CODES_TEXT WHERE CODE_ID = " + lCodeID;
                lAddCode = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL));

                if (lAddCode == lCodeID)
                {
                    return lCodeID;
                }
                if (lAddCode == 0)
                {
                    bJustAddDesc = true;
                }
            }
            else if (lCodeID < 0)
            {
                string strMessage = "-Error: Invalid Code ID for CODES table: " + sShortCode + " " + lTableID;
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);

                return 0;
            }

            if (!bJustAddDesc)
            {
                //get a unique id for the code
                lCodeID = DisplayDBUpgrade.GetNextUID("CODES");

                if (lCodeID <= 0)
                {
                    string strMessage = "-Error: Unable to assign next ID for CODES table";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);

                    return 0;
                }

                //insert the values into the codes table
                sSQL = "INSERT INTO CODES (CODE_ID,TABLE_ID,SHORT_CODE,RELATED_CODE_ID,DELETED_FLAG,LINE_OF_BUS_CODE)";
                sSQL += " VALUES (" + lCodeID + "," + lTableID + ",'" + sSQLStringLiteral(sShortCode.Trim());
                sSQL += "'," + lRelatedCodeID + ",0," + lLOB + ")";

                ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
            }

            //insert the values into the codes_text table
            //ajain279: RMA-52849 starts
            DisplayDBUpgrade.g_dbMake = DisplayDBUpgrade.GetDatabaseMake(DisplayDBUpgrade.g_sConnectString);
            if (DisplayDBUpgrade.g_dbMake == 4)
            {
                sqlInfo = "SELECT COUNT(*) FROM USER_TAB_COLS WHERE TABLE_NAME = 'CODES_TEXT' AND COLUMN_NAME IN ('DTTM_RCD_ADDED', 'DTTM_RCD_LAST_UPD', 'ADDED_BY_USER', 'UPDATED_BY_USER')";
                columnCount = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sqlInfo));
            }
            else
            {
                sqlInfo = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CODES_TEXT' AND COLUMN_NAME IN ('DTTM_RCD_ADDED', 'DTTM_RCD_LAST_UPD', 'ADDED_BY_USER', 'UPDATED_BY_USER')";
                columnCount = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sqlInfo));
            }
            if (columnCount > 0)
            {
                sSQL = "INSERT INTO CODES_TEXT (CODE_ID,LANGUAGE_CODE,SHORT_CODE,CODE_DESC,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER)";
                sSQL += " VALUES (" + lCodeID + "," + iNLSCode + ",'" + sSQLStringLiteral(sShortCode.Trim());
                sSQL += "','" + sSQLStringLiteral(sDescription.Trim()) + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','SYSTEM','SYSTEM')";
            }
            else
            {
                sSQL = "INSERT INTO CODES_TEXT (CODE_ID,LANGUAGE_CODE,SHORT_CODE,CODE_DESC)";
                sSQL += " VALUES (" + lCodeID + "," + iNLSCode + ",'" + sSQLStringLiteral(sShortCode.Trim());
                sSQL += "','" + sSQLStringLiteral(sDescription.Trim()) + "')";
            }
            //ajain279: RMA-52849 ends

            ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

            UpdateGlossaryTimeStamp("CODES");

            //return code id
            return lCodeID;
        }

        public static int AddBRFunctionality(string methodidentifier, string sFunctionalityName, string classname, string methodname, string modelname, DbUpgradeType type, string oDBCName)
        {

            //int ifuncid = 0;
            int iRowId = 0;

            string sSQL = String.Empty;

            sSQL = "SELECT FUNCTIONALITY_ID FROM BR_METHOD_MODEL_MAPPING WHERE FUNCTIONALITY_ID= " + GetCodeIDWithShort(sFunctionalityName, GetTableID("BUSSINESS_FUNCTIONS")) + " AND METHOD_IDENTIFIER =  '" +
                   sSQLStringLiteral(methodidentifier.Trim()) + "' AND METHOD_CLASS_NAME='" + sSQLStringLiteral(classname.Trim()) +
                   "' AND METHOD_NAME ='" + sSQLStringLiteral(methodname.Trim()) + "' AND MODEL_CLASS_NAME='" + sSQLStringLiteral(modelname.Trim()) + "' ";

            iRowId = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL));

            if (iRowId > 0)
            {
                return iRowId;
            }

            sSQL = "INSERT INTO BR_METHOD_MODEL_MAPPING (METHOD_IDENTIFIER,FUNCTIONALITY_ID,METHOD_CLASS_NAME,METHOD_NAME,MODEL_CLASS_NAME)";
            sSQL += " VALUES ('" + sSQLStringLiteral(methodidentifier.Trim()) + "'," + GetCodeIDWithShort(sFunctionalityName, GetTableID("BUSSINESS_FUNCTIONS"))
                + ",'" + sSQLStringLiteral(classname.Trim()) + "','" + sSQLStringLiteral(methodname.Trim()) + "','" + sSQLStringLiteral(modelname.Trim()) + "')";

            return ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
        }

        /// <summary>
        /// retrieve table ID for given table name
        /// </summary>
        /// <param name="sSysTableName"></param>
        /// <returns></returns>
        public static int GetTableID(string sSysTableName)
        {
            return ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetTableID(sSysTableName));
        }

        /// <summary>
        /// add jurisdiction to states table
        /// </summary>
        /// <param name="sStateID"></param>
        /// <param name="sStateName"></param>
        /// <param name="dEmployerLiability"></param>
        /// <param name="dMaxClaimAmount"></param>
        /// <param name="iRatingMethodCode"></param>
        /// <param name="iUSLLimit"></param>
        /// <param name="iWeightingStepVal"></param>
        /// <param name="iDeletedFlag"></param>
        /// <returns></returns>
        public static int AddJurisdiction(string sStateID, string sStateName, double dEmployerLiability, double dMaxClaimAmount, int iRatingMethodCode, int iUSLLimit, int iWeightingStepVal, int iDeletedFlag, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;

            try
            {
                var dictFields = new Dictionary<string, object>();

                sStateID = sStateID.ToUpper();

                //determine if a row already exists if so, send back the state_id and exit 
                var sSQL = "SELECT COUNT(*) FROM STATES WHERE STATE_ID = '" + sSQLStringLiteral(sStateID.Trim()) + "'";
                var iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));

                if (iRowCnt == 1)
                {
                    sSQL = "SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID = '" + sSQLStringLiteral(sStateID.Trim()) + "'";

                    return Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }

                if (iRowCnt == 0) //no row exists create a new one
                {
                    var lID = DisplayDBUpgrade.GetNextUID("STATES");

                    //fill dictionary with values for eventual insert into STATES table
                    dictFields.Add("STATE_ROW_ID", lID);
                    dictFields.Add("STATE_ID", sStateID);
                    dictFields.Add("STATE_NAME", sStateName);
                    dictFields.Add("EMPLOYER_LIABILITY", dEmployerLiability);
                    dictFields.Add("MAX_CLAIM_AMOUNT", dMaxClaimAmount);
                    dictFields.Add("RATING_METHOD_CODE", iRatingMethodCode);
                    dictFields.Add("USL_LIMIT", iUSLLimit);
                    dictFields.Add("WEIGHTING_STEP_VAL", iWeightingStepVal);
                    dictFields.Add("DELETED_FLAG", iDeletedFlag);

                    strSQLquery = RISKMASTERScripts.InsertNewRow("STATES", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                    if (String.IsNullOrEmpty(strSQLquery))
                    {
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddJurisdiction] " + strErrDesc + " The statement has been terminated.");
                    }
                    else
                    {
                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                    }

                    return lID;
                }
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);
                return 0;
            }

            return 0;
        }

        /// <summary>
        /// add form to JURIS_FORMS table
        /// </summary>
        /// <param name="iStateRowID"></param>
        /// <param name="sFormName"></param>
        /// <param name="sFileName"></param>
        /// <param name="iActiveFlag"></param>
        /// <param name="sHashCRC"></param>
        /// <param name="iPrimaryFormFlag"></param>
        /// <param name="iLineOfBusCode"></param>
        /// <returns></returns>
        public static int AddJurisdictionalFROI(int iStateRowID, string sFormName, string sFileName, int iActiveFlag, string sHashCRC, int iPrimaryFormFlag, int iLineOfBusCode, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;

            try
            {
                var dictFields = new Dictionary<string, object>();

                //make sure case is not an issue with preserved filename extensions, we want lowercase
                if (sFileName.IndexOf("PDF") > 0)
                {
                    sFileName = sFileName.Replace("PDF", "pdf");
                }

                //determine if a row already exists if so, send back the form_id and exit 
                var sSQL = "SELECT COUNT(*) FROM JURIS_FORMS WHERE STATE_ROW_ID = " + iStateRowID;
                var iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));

                if (iRowCnt == 1)
                {
                    sSQL = "SELECT FORM_ID FROM JURIS_FORMS WHERE STATE_ROW_ID = " + iStateRowID;

                    return Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }

                if (iRowCnt == 0) //no row exists create a new one
                {
                    var lID = DisplayDBUpgrade.GetNextUID("JURIS_FORMS");

                    //fill dictionary with values for eventual insert into JURIS_FORMS table
                    dictFields.Add("STATE_ROW_ID", iStateRowID);
                    dictFields.Add("FORM_ID", lID);
                    dictFields.Add("FORM_NAME", sFormName);
                    dictFields.Add("PDF_FILE_NAME", sFileName);
                    dictFields.Add("ACTIVE_FLAG", iActiveFlag);
                    dictFields.Add("HASH_CRC", sHashCRC);
                    dictFields.Add("PRIMARY_FORM_FLAG", iPrimaryFormFlag);
                    dictFields.Add("LINE_OF_BUS_CODE", iLineOfBusCode);

                    strSQLquery = RISKMASTERScripts.InsertNewRow("JURIS_FORMS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                    if (String.IsNullOrEmpty(strSQLquery))
                    {
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddJurisdictionalFROI] " + strErrDesc + " The statement has been terminated.");
                    }
                    else
                    {
                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                    }

                    return lID;
                }
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);
                return 0;
            }

            return 0;
        }

        /// <summary>
        /// add state field
        /// </summary>
        /// <param name="sStateTable"></param>
        /// <param name="sUserPrompt"></param>
        /// <param name="sSysFieldName"></param>
        /// <param name="lFieldType"></param>
        /// <param name="lFieldSize"></param>
        /// <param name="bRequired"></param>
        /// <param name="bDeleted"></param>
        /// <param name="bLookup"></param>
        /// <param name="bIsPatterned"></param>
        /// <param name="sPattern"></param>
        /// <param name="sCodeTable"></param>
        /// <returns></returns>
        public static int AddStateField(string sStateTable, string sUserPrompt, string sSysFieldName, int lFieldType, int lFieldSize, bool bRequired, bool bDeleted, bool bLookup, bool bIsPatterned, string sPattern, string sCodeTable, string sCurrencyType, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int lID = 0;
            int iRowCnt = 0;
            string sSQL = String.Empty;
            string strErrDesc = String.Empty;
            string strSQLquery = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();
            int iCurrencyType = 0;
            sSysFieldName = sSysFieldName.ToUpper();

            switch (lFieldType)
            {
                #region field type
                case 0: //normal string
                    {
                        if (lFieldSize == 0)
                        {
                            lFieldSize = 50;
                        }
                        break;
                    }
                case 2:
                    if (!string.IsNullOrEmpty(sCurrencyType))
                    {
                        iCurrencyType = GetCodeIDWithShort(sCurrencyType, GetTableID("CURRENCY_TYPE"));

                        if (iCurrencyType == 0)
                        {
                            sSQL = String.Format(" SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'BASE_CURRENCY_CODE'");

                            iCurrencyType = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

                        }
                    }
                    else
                    {
                        sSQL = String.Format(" SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'BASE_CURRENCY_CODE'");

                        iCurrencyType = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

                    }
                    break;
                case 3: //date string(8)
                    {
                        lFieldSize = 8;
                        break;
                    }
                case 4: //time string(6)
                    {
                        lFieldSize = 6;
                        break;

                    }
                case 10:
                case 12: //claim number lookup, event number lookup string(25)
                    {
                        lFieldSize = 25;
                        break;
                    }
                case 13: //vehicle lookup - VIN string(20)
                    {
                        lFieldSize = 20;
                        break;
                    }
                default: //number, id, etc.
                    {
                        if (lFieldSize != 0)
                        {
                            lFieldSize = 0;
                        } // if
                        break;
                    }
                    #endregion
            }

            try
            {
                //determine if a row already exists if so, send back the form_id and exit function
                sSQL = String.Format("SELECT COUNT(*) FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND SYS_FIELD_NAME = '{1}'", sStateTable, sSysFieldName);

                int.TryParse(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL), out iRowCnt);

                if (iRowCnt == 1)
                {
                    sSQL = String.Format("SELECT FIELD_ID FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND SYS_FIELD_NAME = '{1}'", sStateTable, sSysFieldName);

                    return ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
                }
                else if (iRowCnt == 0)
                {
                    lID = DisplayDBUpgrade.GetNextUID("SUPP_DICTIONARY");

                    dictFields.Add("FIELD_ID", lID);
                    dictFields.Add("SEQ_NUM", lID);
                    dictFields.Add("SUPP_TABLE_NAME", sStateTable);
                    dictFields.Add("SYS_FIELD_NAME", sSysFieldName);
                    dictFields.Add("FIELD_TYPE", lFieldType);
                    dictFields.Add("FIELD_SIZE", lFieldSize);
                    dictFields.Add("REQUIRED_FLAG", bRequired);
                    dictFields.Add("DELETE_FLAG", bDeleted);
                    dictFields.Add("LOOKUP_FLAG", bLookup);
                    dictFields.Add("IS_PATTERNED", bIsPatterned);
                    dictFields.Add("PATTERN", sPattern);
                    dictFields.Add("CODE_FILE_ID", GetTableID(sCodeTable));
                    dictFields.Add("GRP_ASSOC_FLAG", 0);
                    dictFields.Add("HELP_CONTEXT_ID", DisplayDBUpgrade.GetNextUID("HELP_DEF"));
                    dictFields.Add("USER_PROMPT", sUserPrompt);
                    dictFields.Add("CURRENCY_CODE", iCurrencyType);

                    strSQLquery = RISKMASTERScripts.InsertNewRow("SUPP_DICTIONARY", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                    if (String.IsNullOrEmpty(strSQLquery))
                    {
                        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddStateField] " + strErrDesc + " The statement has been terminated.", oDBCName);
                    }
                    else
                    {
                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }

            if (lFieldType != 14 && lFieldType != 15 && lFieldType != 16)
            {
                try
                {
                    sSQL = String.Format("SELECT {0} FROM {1} WHERE 0=1", sSysFieldName, sStateTable);
                    string rowCnt = ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL);
                }
                catch (Exception)
                {
                    sSQL = String.Format("ALTER TABLE {0} ADD {1} {2}", sStateTable, sSysFieldName, sTypeMap(lFieldType, lFieldSize));
                    ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL);
                }
            }

            return lID;
        }

        /// <summary>
        /// add merge dictionary row
        /// </summary>
        /// <param name="iCatID"></param>
        /// <param name="sFieldName"></param>
        /// <param name="sFieldDesc"></param>
        /// <param name="sFieldTable"></param>
        /// <param name="sFieldType"></param>
        /// <param name="sOptMask"></param>
        /// <param name="sDisplayCat"></param>
        /// <param name="sCodeTable"></param>
        /// <returns></returns>
        public static int AddMergeDictionaryLine(int iCatID, string sFieldName, string sFieldDesc, string sFieldTable, string sFieldType, string sOptMask, string sDisplayCat, string sCodeTable, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;

            try
            {
                var dictFields = new Dictionary<string, object>();
                var iRowCnt = 0;

                //test for whether a row already exists for specified criteria 
                var sSQL = "SELECT FIELD_ID FROM MERGE_DICTIONARY WHERE FIELD_NAME ";
                //gagnihotri 10/30/2009: Corrected the sql statement formation
                sSQL += (String.IsNullOrEmpty(sFieldName)) ? "IS NULL" : "= '" + sFieldName + "'";

                sSQL += " AND FIELD_TABLE = '" +
                        sFieldTable + "' AND CAT_ID  = " + iCatID + " AND FIELD_TYPE = " + sFieldType;

                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                var lID = GetMaxFieldID("MERGE_DICTIONARY");

                if (lID == 0)
                {
                    //ERROR - could not determine next unique id for MERGE DICTIONARY
                    //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br/><br/> Could not determine next unique id for MERGE DICTIONARY.", "error", eWizardButtonState.False);
                    return 0;
                }

                dictFields.Add("FIELD_NAME", sFieldName);   // DB_PutData rs, "FIELD_NAME", sFieldName
                dictFields.Add("CAT_ID", iCatID);           // DB_PutData rs, "CAT_ID", iCatID
                dictFields.Add("FIELD_ID", lID);            // DB_PutData rs, "FIELD_ID", lID
                dictFields.Add("FIELD_TABLE", sFieldTable); // DB_PutData rs, "FIELD_TABLE", sFieldTable
                dictFields.Add("FIELD_DESC", sFieldDesc);   // DB_PutData rs, "FIELD_DESC", sFieldDesc
                dictFields.Add("FIELD_TYPE", sFieldType);   // DB_PutData rs, "FIELD_TYPE", sFieldType
                dictFields.Add("OPT_MASK", sOptMask);       // DB_PutData rs, "OPT_MASK", sOptMask
                dictFields.Add("DISPLAY_CAT", sDisplayCat); // DB_PutData rs, "DISPLAY_CAT", sDisplayCat
                dictFields.Add("CODE_TABLE", sCodeTable);   // DB_PutData rs, "CODE_TABLE", sCodeTable

                strSQLquery = RISKMASTERScripts.InsertNewRow("MERGE_DICTIONARY", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddMergeDictionaryLine] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }
        //RMA-57212 starts
        public static void AddConfigKey(int iSectionID, string sName, string sValue, string sDataType, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;

            try
            {
                var dictFields = new Dictionary<string, object>();
                var iRowCnt = 0;
                var sSQL = "SELECT ROW_ID FROM CONFIG_KEYS WHERE NAME ";
                sSQL += (String.IsNullOrEmpty(sName)) ? "IS NULL" : "= '" + sName + "'";

                sSQL += " AND SECTION_ID  = " + iSectionID;

                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)
                {
                    return;
                }

                var lID = GetMaxRowID("CONFIG_KEYS");

                if (lID == 0)
                {
                    return;
                }

                dictFields.Add("ROW_ID", lID);
                dictFields.Add("SECTION_ID", iSectionID);
                dictFields.Add("NAME", sName);
                dictFields.Add("VALUE", sValue.Replace("replacecomma",","));
                dictFields.Add("DATATYPE", sDataType);

                strSQLquery = RISKMASTERScripts.InsertNewRow("CONFIG_KEYS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddConfigKey] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return;
            }
        }

        public static int AddConfigSection(string sName, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;

            try
            {
                var dictFields = new Dictionary<string, object>();
                var iRowCnt = 0;
                var sSQL = "SELECT ROW_ID FROM CONFIG_SECTIONS WHERE NAME ";
                sSQL += (String.IsNullOrEmpty(sName)) ? "IS NULL" : "= '" + sName + "'";
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)
                {
                    return iRowCnt;
                }

                var lID = GetMaxRowID("CONFIG_SECTIONS");

                if (lID == 0)
                {

                    return 0;
                }

                dictFields.Add("ROW_ID", lID);
                dictFields.Add("NAME", sName);
                strSQLquery = RISKMASTERScripts.InsertNewRow("CONFIG_SECTIONS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddConfigSection] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }
        //RMA-57212 Ends

        internal static int AddConfiguration(string configKey, string configType, DbUpgradeType type, string odbcName, int iLineCount)
        {
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            try
            {
                var dictFields = new Dictionary<string, object>();
                var iRowCnt = 0;
                var sSQL = string.Format("SELECT CONFIG_ID FROM CONFIGURATION WHERE CONFIG_KEY = '{0}'", configKey);
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_SecConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }
                if (iRowCnt != 0)
                {
                    return iRowCnt;
                }
                var lID = GetMaxRecordID("CONFIGURATION", "CONFIG_ID", DisplayDBUpgrade.g_SecConnectString);
                if (lID == 0)
                {
                    return 0;
                }
                dictFields.Add("CONFIG_ID", lID);
                dictFields.Add("CONFIG_KEY", configKey);
                dictFields.Add("CONFIG_DATA_TYPE", configType);
                strSQLquery = RISKMASTERScripts.InsertNewRow("CONFIGURATION", dictFields, ref strErrDesc, DisplayDBUpgrade.g_SecConnectString);
                if (string.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, odbcName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddConfiguration] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_SecConnectString, strSQLquery);
                }
                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, odbcName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }
        //added by rkaur7 - MITS 16668
        /// <summary>
        /// add search dictionary row
        /// </summary>
        /// <param name="iCatID"></param>
        /// <param name="sFieldName"></param>
        /// <param name="sFieldDesc"></param>
        /// <param name="sFieldTable"></param>
        /// <param name="sFieldType"></param>
        /// <param name="sOptMask"></param>
        /// <param name="sDisplayCat"></param>
        /// <param name="sCodeTable"></param>
        /// <returns></returns>
        public static int AddSearchDictionaryLine(int iCatID, string sFieldName, string sFieldDesc, string sFieldTable, string sFieldType, string sOptMask, string sDisplayCat, string sCodeTable, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int iRowCnt = 0;
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();

            //test for whether a row already exists for specified criteria 
            string sSQL = "SELECT FIELD_ID FROM SEARCH_DICTIONARY WHERE FIELD_NAME ";
            sSQL += (String.IsNullOrEmpty(sFieldName)) ? "IS NULL" : String.Format("= '{0}'", sFieldName);
            sSQL += String.Format(" AND FIELD_TABLE = '{0}' AND CAT_ID = {1} AND FIELD_TYPE = {2}", sFieldTable, iCatID, sFieldType);

            try
            {
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = GetMaxFieldID("SEARCH_DICTIONARY");

                if (lID == 0)
                {
                    //ERROR - could not determine next unique id for SEARCH DICTIONARY
                    //frmWizard.ErrorDisplay("<b>PSEUDO STATEMENT SYNTAX ERROR</b><br/><br/> Could not determine next unique id for SEARCH DICTIONARY.", "error", eWizardButtonState.False);
                    return 0;
                }

                dictFields.Add("FIELD_NAME", sFieldName);   // DB_PutData rs, "FIELD_NAME", sFieldName
                dictFields.Add("CAT_ID", iCatID);           // DB_PutData rs, "CAT_ID", iCatID
                dictFields.Add("FIELD_ID", lID);            // DB_PutData rs, "FIELD_ID", lID
                dictFields.Add("FIELD_DESC", sFieldDesc);   // DB_PutData rs, "FIELD_DESC", sFieldDesc
                dictFields.Add("FIELD_TABLE", sFieldTable); // DB_PutData rs, "FIELD_TABLE", sFieldTable
                dictFields.Add("FIELD_TYPE", sFieldType);   // DB_PutData rs, "FIELD_TYPE", sFieldType
                dictFields.Add("OPT_MASK", sOptMask);       // DB_PutData rs, "OPT_MASK", sOptMask
                dictFields.Add("DISPLAY_CAT", sDisplayCat); // DB_PutData rs, "DISPLAY_CAT", sDisplayCat
                dictFields.Add("CODE_TABLE", sCodeTable);   // DB_PutData rs, "CODE_TABLE", sCodeTable

                strSQLquery = RISKMASTERScripts.InsertNewRow("SEARCH_DICTIONARY", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddSearchDictionaryLine] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        //added by rsushilaggar MITS 25089
        /// <summary>
        /// add task manager row
        /// </summary>
        /// <param name="iCatID"></param>
        /// <param name="sFieldName"></param>
        /// <param name="sFieldDesc"></param>
        /// <param name="sFieldTable"></param>
        /// <param name="sFieldType"></param>
        /// <param name="sOptMask"></param>
        /// <param name="sDisplayCat"></param>
        /// <param name="sCodeTable"></param>
        /// <returns></returns>
        public static int AddTaskManagerLine(string sTaskName, string sTaskDesc, string sTaskConfig, int iStatus, string sSysModuleName, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int iRowCnt = 0;
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();
            string sSQL = "SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME ";
            sSQL += (string.IsNullOrEmpty(sTaskName)) ? "IS NULL" : String.Format("= '{0}'", sTaskName);
            try
            {
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_TaskManagerConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = GetMaxRecordID("TM_TASK_TYPE", "TASK_TYPE_ID", DisplayDBUpgrade.g_TaskManagerConnectString);

                if (lID == 0)
                {
                    return 0;
                }

                dictFields.Add("NAME", sTaskName);   // DB_PutData rs, "NAME", sTaskName
                dictFields.Add("DESCRIPTION", sTaskDesc);           // DB_PutData rs, "DESCRIPTION", sTaskDesc
                dictFields.Add("CONFIG", sTaskConfig);            // DB_PutData rs, "CONFIG", sTaskConfig
                dictFields.Add("TASK_TYPE_ID", lID);   // DB_PutData rs, "TASK_TYPE_ID", lID
                dictFields.Add("DISABLE_DETAILED_STATUS", iStatus);   // DB_PutData rs, "DISABLE_DETAILED_STATUS", iStatus
                dictFields.Add("SYSTEM_MODULE_NAME", sSysModuleName);   // DB_PutData rs, "SYSTEM_MODULE_NAME", sSysModuleName

                strSQLquery = RISKMASTERScripts.InsertNewRow("TM_TASK_TYPE", dictFields, ref strErrDesc, DisplayDBUpgrade.g_TaskManagerConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddTaskManagerLine] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_TaskManagerConnectString, strSQLquery);
                }

                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        public static int AddParmsNameValueLine(string sParmName, string sParmValue, string sParmDesc, string sParmDataType, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int iRowCnt = 0;
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();
            int iDefaultCategory = 50;
            string sSQL = String.Format("SELECT ROW_ID FROM PARMS_NAME_VALUE WHERE PARM_NAME = '{0}'", sParmName);
            try
            {
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception exc)
                {
                    iRowCnt = 0;
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + exc.Message);
                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = GetMaxRecordID("PARMS_NAME_VALUE", "ROW_ID");

                if (lID == 0)
                {
                    return 0;
                }

                dictFields.Add("PARM_NAME", sParmName);
                dictFields.Add("STR_PARM_VALUE", sParmValue);
                dictFields.Add("ROW_ID", lID);
                dictFields.Add("PARM_DESC", sParmDesc);
                dictFields.Add("PARM_DATA_TYPE", sParmDataType);
                dictFields.Add("PARM_CATEGORY", iDefaultCategory);

                strSQLquery = RISKMASTERScripts.InsertNewRow("PARMS_NAME_VALUE", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddParmsNameValueLine] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }
        //Code end - rkaur7

        /// <summary>
        /// add row to WCP_FORMS table
        /// </summary>
        /// <param name="iStateRowID"></param>
        /// <param name="iFormCategory"></param>
        /// <param name="sFormTitle"></param>
        /// <param name="sFormName"></param>
        /// <param name="sFileName"></param>
        /// <param name="iActiveFlag"></param>
        /// <param name="sHashCRC"></param>
        /// <param name="iPrimaryFormFlag"></param>
        /// <param name="iLineOfBusCode"></param>
        /// <returns></returns>
        public static int AddWCPForm(int iStateRowID, int iFormCategory, string sFormTitle, string sFormName, string sFileName, int iActiveFlag, string sHashCRC, int iPrimaryFormFlag, int iLineOfBusCode, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strErrDesc = String.Empty;
            string strSQLquery = String.Empty;

            try
            {
                int iRowCnt = 0;
                Dictionary<string, object> dictFields = new Dictionary<string, object>();

                string sSQL = "SELECT FORM_ID FROM WCP_FORMS WHERE STATE_ROW_ID = " + iStateRowID + " AND FORM_CATEGORY = " +
                              iFormCategory + " AND UPPER(FILE_NAME) ='" + sFileName.ToUpper() + "'";
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
                }
                catch (Exception)
                {
                    iRowCnt = 0;
                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = DisplayDBUpgrade.GetNextUID("WCP_FORMS");
                dictFields.Add("STATE_ROW_ID", iStateRowID);
                dictFields.Add("FORM_CATEGORY", iFormCategory);
                dictFields.Add("FORM_ID", lID);
                dictFields.Add("FORM_TITLE", sFormTitle);
                dictFields.Add("FORM_NAME", sFormName);
                dictFields.Add("FILE_NAME", sFileName);
                dictFields.Add("ACTIVE_FLAG", iActiveFlag);
                dictFields.Add("HASH_CRC", sHashCRC);
                dictFields.Add("PRIMARY_FORM_FLAG", iPrimaryFormFlag);
                dictFields.Add("LINE_OF_BUS_CODE", iLineOfBusCode);

                strSQLquery = RISKMASTERScripts.InsertNewRow("WCP_FORMS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddWCPForm] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;

            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        /// <summary>
        /// add claim form
        /// </summary>
        /// <param name="iStateRowID"></param>
        /// <param name="iFormCategory"></param>
        /// <param name="sFormTitle"></param>
        /// <param name="sFormName"></param>
        /// <param name="sFileName"></param>
        /// <param name="iActiveFlag"></param>
        /// <param name="sHashCRC"></param>
        /// <param name="iPrimaryFormFlag"></param>
        /// <param name="iLineOfBusCode"></param>
        /// <returns></returns>
        public static int AddClaimForm(int iStateRowID, int iFormCategory, string sFormTitle, string sFormName, string sFileName, int iActiveFlag, string sHashCRC, int iPrimaryFormFlag, int iLineOfBusCode, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strErrDesc = String.Empty;
            string strSQLquery = String.Empty;

            try
            {
                Dictionary<string, object> dictFields = new Dictionary<string, object>();

                string sSQL = "SELECT FORM_ID FROM CL_FORMS WHERE STATE_ROW_ID = " + iStateRowID + " AND FORM_CATEGORY = " +
                              iFormCategory + " AND UPPER(FILE_NAME) ='" + sFileName.ToUpper() + "'";
                int iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = DisplayDBUpgrade.GetNextUID("CL_FORMS");
                dictFields.Add("STATE_ROW_ID", iStateRowID);
                dictFields.Add("FORM_CATEGORY", iFormCategory);
                dictFields.Add("FORM_ID", lID);
                dictFields.Add("FORM_TITLE", sFormTitle);
                dictFields.Add("FORM_NAME", sFormName);
                dictFields.Add("FILE_NAME", sFileName);
                dictFields.Add("ACTIVE_FLAG", iActiveFlag);
                dictFields.Add("HASH_CRC", sHashCRC);
                dictFields.Add("PRIMARY_FORM_FLAG", iPrimaryFormFlag);
                dictFields.Add("LINE_OF_BUS_CODE", iLineOfBusCode);

                strSQLquery = RISKMASTERScripts.InsertNewRow("CL_FORMS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddClaimForm] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;

            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        /// <summary>
        /// add a new permission and default it to be enabled
        /// insert a record to table FUNCTION_LIST in the security database
        /// insert a record to table GROUP_PERMISSIONS in riskmaster database
        /// for each security group in table USER_GROUPS
        /// </summary>
        /// <param name="lFunctionID"></param>
        /// <param name="sFunctionName"></param>
        /// <param name="lParentID"></param>
        /// <param name="lEntryType"></param>
        /// <param name="dbsec"></param>
        /// <returns></returns>
        public static int AddPermissions(int lFunctionID, string sFunctionName, int lParentID, int lEntryType, int dbsec, bool isEnabled)
        {
            string sSQL = "SELECT FUNC_ID FROM FUNCTION_LIST WHERE FUNC_ID =" + lFunctionID;
            int iFuncID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_SecConnectString, sSQL);

            if (iFuncID != 0)
            {
                sSQL = "UPDATE FUNCTION_LIST SET FUNCTION_NAME = '" + sFunctionName + "', PARENT_ID = " + lParentID +
                       ", ENTRY_TYPE =" + lEntryType + " WHERE FUNC_ID = " + lFunctionID;
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_SecConnectString, sSQL);

                return iFuncID;
            }

            sSQL = "INSERT INTO FUNCTION_LIST (FUNC_ID,FUNCTION_NAME,PARENT_ID,ENTRY_TYPE) VALUES(" + lFunctionID + ",'" +
                   sFunctionName + "'," + lParentID + "," + lEntryType + ")";

            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_SecConnectString, sSQL);

            if (isEnabled)
            {
                //retrieve all the group id(s) from riskmaster table USER_GROUPS
                Collection<Int32> myList = new Collection<Int32>();

                sSQL = "SELECT GROUP_ID FROM USER_GROUPS";

                using (DbReader dBRdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
                {
                    if (dBRdr != null)
                    {
                        while (dBRdr.Read())
                        {
                            myList.Add(Convert.ToInt32(dBRdr["GROUP_ID"]));
                        }
                    }
                }

                //set the default permission to be enabled
                if (myList.Count > 0)
                {
                foreach (int iGroupID in myList)
                    {
                        string sSqlExistingRow = "SELECT COUNT(*) FROM GROUP_PERMISSIONS WHERE GROUP_ID = " + iGroupID +
                                                 " AND FUNC_ID = " + lFunctionID;
                        int lCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSqlExistingRow);

                        if (lCount == 0)
                        {
                            sSQL = "INSERT INTO GROUP_PERMISSIONS(GROUP_ID, FUNC_ID) VALUES(" + iGroupID + "," + lFunctionID + ")";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                    }
                }
            }
            return lFunctionID;
        }

       
        //RMA-27359 starts
        public static int AddPermissionsBasedOnOtherFunction(int functionId, string functionName, int parentId, int entryType, int compareFuncId)
        {
            string sql = default(string);
            int funcId = default(int);
            List<Int32> lstGroupIds = new List<int>();

            sql = string.Format("SELECT FUNC_ID FROM FUNCTION_LIST WHERE FUNC_ID = {0}", functionId);
            funcId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_SecConnectString, sql);
            if (funcId != 0)
            {
                sql = string.Format("UPDATE FUNCTION_LIST SET FUNCTION_NAME = '{0}', PARENT_ID = {1}, ENTRY_TYPE = {2} WHERE FUNC_ID = {3}", functionName, parentId, entryType, functionId);
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_SecConnectString, sql);
                return funcId;
            }

            sql = string.Format("INSERT INTO FUNCTION_LIST (FUNC_ID,FUNCTION_NAME,PARENT_ID,ENTRY_TYPE) VALUES({0},'{1}',{2},{3})", functionId, functionName, parentId, entryType);
            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_SecConnectString, sql);

            sql = string.Format("SELECT GP.GROUP_ID FROM GROUP_PERMISSIONS GP JOIN USER_GROUPS UP ON UP.GROUP_ID = GP.GROUP_ID WHERE GP.FUNC_ID= {0}", compareFuncId);
            using (DbReader dBRdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sql))
            {
                while (dBRdr.Read())
                {
                    lstGroupIds.Add(dBRdr.GetInt("GROUP_ID"));
                }
            }

            foreach (int groupId in lstGroupIds)
            {
                sql = string.Format("INSERT INTO GROUP_PERMISSIONS (GROUP_ID,FUNC_ID,DTTM_RCD_LAST_UPD) VALUES({0},{1},'{2}')", groupId, functionId, DateTime.Now.ToString("yyyyMMddHHmmss"));
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sql);
            }

            return functionId;
        }

        /// <summary>
        /// add event form
        /// </summary>
        /// <param name="iStateRowID"></param>
        /// <param name="iFormCategory"></param>
        /// <param name="sFormTitle"></param>
        /// <param name="sFormName"></param>
        /// <param name="sFileName"></param>
        /// <param name="iActiveFlag"></param>
        /// <param name="sHashCRC"></param>
        /// <param name="iPrimaryFormFlag"></param>
        /// <param name="iLineOfBusCode"></param>
        /// <returns></returns>
        public static int AddEventForm(int iStateRowID, int iFormCategory, string sFormTitle, string sFormName, string sFileName, int iActiveFlag, string sHashCRC, int iPrimaryFormFlag, int iLineOfBusCode, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string strErrDesc = String.Empty;
            string strSQLquery = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();

            try
            {
                string sSQL = "SELECT FORM_ID FROM EV_FORMS WHERE STATE_ROW_ID = " + iStateRowID + " AND FORM_CATEGORY = " +
                           iFormCategory + " AND UPPER(FILE_NAME) ='" + sFileName.ToUpper() + "'";

                int iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }

                int lID = DisplayDBUpgrade.GetNextUID("EV_FORMS");
                dictFields.Add("STATE_ROW_ID", iStateRowID);
                dictFields.Add("FORM_CATEGORY", iFormCategory);
                dictFields.Add("FORM_ID", lID);
                dictFields.Add("FORM_TITLE", sFormTitle);
                dictFields.Add("FORM_NAME", sFormName);
                dictFields.Add("FILE_NAME", sFileName);
                dictFields.Add("ACTIVE_FLAG", iActiveFlag);
                dictFields.Add("HASH_CRC", sHashCRC);
                dictFields.Add("PRIMARY_FORM_FLAG", iPrimaryFormFlag);
                dictFields.Add("LINE_OF_BUS_CODE", iLineOfBusCode);

                strSQLquery = RISKMASTERScripts.InsertNewRow("EV_FORMS", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddEventForm] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return lID;

            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        /// <summary>
        /// clean up possible multi case versions of the same file name
        /// </summary>
        /// <param name="sFileName"></param>
        /// <returns></returns>
        public static int WCPFormsDualCaseOff(string sFileName)
        {
            string sFileNameLCase = sFileName.ToLower();
            string sFilenameUCase = sFileName.ToUpper();

            var sSQL = "SELECT COUNT(FORM_ID) FROM WCP_FORMS WHERE PRIMARY_FORM_FLAG <> 0 AND (FILE_NAME = '" +
                       sFileNameLCase + "' OR FILE_NAME = '" + sFilenameUCase + "')";
            int lCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

            if (lCount == 2)
            {
                //turn off upper case version
                sSQL = "UPDATE WCP_FORMS SET PRIMARY_FORM_FLAG = 0 WHERE FILE_NAME = '" + sFilenameUCase + "'";
                ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
            }

            return lCount;
        }

        /// <summary>
        /// get code ID using supplied tableID and Short Code
        /// </summary>
        /// <param name="sShortCode"></param>
        /// <param name="lTableID"></param>
        /// <returns></returns>
        public static int GetCodeIDWithShort(string sShortCode, int lTableID)
        {
            int lCodeId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + lTableID + " AND SHORT_CODE = '" + sShortCode.Trim() + "'");

            return lCodeId;
        }

        /// <summary>
        /// update glossary and glossary_text tables accordingly
        /// </summary>
        /// <param name="sSysTableName"></param>
        /// <param name="sUserTableName"></param>
        /// <param name="iGlossType"></param>
        /// <param name="iNLSCode"></param>
        /// <param name="lParentTableID"></param>
        /// <returns></returns>
        public static int UpdateGlossary(string sSysTableName, string sUserTableName, int iGlossType, int iNLSCode, int lParentTableID, string primaryKeyColumn = "")
        {
            int columnCount = 0; //ajain279: RMA-52849
            string sQLInfo = String.Empty; //ajain279: RMA-52849
            int lGlossaryTypeCode = GetCodeIDWithShort(iGlossType.ToString(), GetTableID("GLOSSARY_TYPES"));

            //return 0 if no code id is returned
            if (lGlossaryTypeCode == 0)
            {
                return 0;
            }

            string sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '" + sSysTableName.Trim() + "'";
            int lTableID = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

            //existing table found return table id
            if (lTableID < 1)
            {


                //if existing table id not found proceed
                lTableID = DisplayDBUpgrade.GetNextUID("GLOSSARY");

                //next unique ID not found for table used return 0
                if (lTableID <= 0)
                {
                    return 0;
                }

                //insert the values into the GLOSSARY table
                if (lParentTableID == 0)
                {
                    sSQL = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, " +
                                   "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG, PRIMARY_KEY_COLUMN) " +
                                   "VALUES(" + lTableID + ",'" + sSysTableName.Trim() + "'," + lGlossaryTypeCode + ",1,0,0,0,0,0,'" + primaryKeyColumn + "')";
                }
                else
                {
                    sSQL = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, RELATED_TABLE_ID, " +
                                   "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG, PRIMARY_KEY_COLUMN) " +
                                   "VALUES(" + lTableID + ",'" + sSysTableName.Trim() + "'," + lGlossaryTypeCode + "," + lParentTableID + ",0,-1,0,0,0,'" + primaryKeyColumn + "')";
                }

                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                //insert the values into the GLOSSARY_TEXT table
                //ajain279: RMA-52849 starts
                DisplayDBUpgrade.g_dbMake = DisplayDBUpgrade.GetDatabaseMake(DisplayDBUpgrade.g_sConnectString);
                if (DisplayDBUpgrade.g_dbMake == 4)
                {
                    sQLInfo = "SELECT COUNT(*) FROM USER_TAB_COLS WHERE TABLE_NAME = 'GLOSSARY_TEXT' AND COLUMN_NAME IN ('DTTM_RCD_ADDED', 'DTTM_RCD_LAST_UPD', 'ADDED_BY_USER', 'UPDATED_BY_USER')";
                    columnCount = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sQLInfo));
                }
                else
                {
                    sQLInfo = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'GLOSSARY_TEXT' AND COLUMN_NAME IN ('DTTM_RCD_ADDED', 'DTTM_RCD_LAST_UPD', 'ADDED_BY_USER', 'UPDATED_BY_USER')";
                    columnCount = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sQLInfo));
                }
                if (columnCount > 0)
                {
                    sSQL = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(" + lTableID + ",'" + sUserTableName + "'," + iNLSCode + ",'" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','SYSTEM' ,'SYSTEM')";
                }
                else
                {
                    sSQL = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE) VALUES(" + lTableID + ",'" + sUserTableName + "'," + iNLSCode + ")";
                }
                //ajain279: RMA-52849 ends

                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
            }
            else
            {
                sSQL = "UPDATE GLOSSARY SET SYSTEM_TABLE_NAME = '" + sSysTableName.Trim() + "',GLOSSARY_TYPE_CODE = " + lGlossaryTypeCode + ",PRIMARY_KEY_COLUMN = '" + primaryKeyColumn + "' WHERE TABLE_ID=" + lTableID;
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
            }

            //stamp glossary for recache
            UpdateGlossaryTimeStamp("GLOSSARY");

            return lTableID;
        }

        /// <summary>
        /// used to process all forms db upgrade for jurisdictional pdf forms
        /// </summary>
        /// <param name="dbsec"></param>
        /// <returns></returns>
        public static int DataBaseUpgradeA(int dbsec, DbUpgradeType type, string oDBCName)
        {
            int iReturnVal = 0;

            try
            {
                string sSQL = "DELETE FROM WCP_FORMS WHERE FILE_NAME IS NULL";
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                //rpandey20 02/27/2009  -- MITS 14446 Removing duplicate rows from table ******
                sSQL = "  DELETE FROM WCP_FORMS WHERE FORM_ID NOT IN ( ";
                sSQL += " SELECT MAX(FORM_ID) FROM WCP_FORMS WHERE PRIMARY_FORM_FLAG=0 GROUP BY FILE_NAME ";
                sSQL += "  UNION ";
                sSQL += " SELECT MAX(FORM_ID) FROM WCP_FORMS WHERE PRIMARY_FORM_FLAG=-1 GROUP BY FILE_NAME)";
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                //-------------------------------------------------------------

                sSQL = "DELETE FROM WCP_FORMS WHERE PRIMARY_FORM_FLAG=0 AND FILE_NAME IN  ";
                sSQL += " (SELECT FILE_NAME FROM WCP_FORMS GROUP BY FILE_NAME HAVING COUNT(FILE_NAME)> 1)";
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                switch (dbsec)
                {
                    case RiskmasterDBTypes.DBMS_IS_ACCESS:
                        try
                        {
                            sSQL = "DROP INDEX RM_WCP_FORMS ON WCP_FORMS";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "ALTER TABLE WCP_FORMS ADD COLUMN FILE_NAME TEXT(64) NOT NULL";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "CREATE UNIQUE INDEX RM_WCP_FORMS ON WCP_FORMS(FILE_NAME)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
                        }
                        break;
                    case RiskmasterDBTypes.DBMS_IS_DB2:
                        try
                        {
                            sSQL = "DROP INDEX RM_WCP_FORMS";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "ALTER TABLE WCP_FORMS ADD COLUMN FILE_NAME VARCHAR(64) NOT NULL";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "CREATE UNIQUE INDEX RM_WCP_FORMS ON WCP_FORMS(FILE_NAME)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
                        }
                        break;
                    case RiskmasterDBTypes.DBMS_IS_INFORMIX:
                        try
                        {
                            sSQL = "DROP INDEX RM_WCP_FORMS";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "ALTER TABLE WCP_FORMS MODIFY (FILE_NAME VARCHAR(64) NOT NULL)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "CREATE UNIQUE INDEX RM_WCP_FORMS ON WCP_FORMS(FILE_NAME)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
                        }
                        break;
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        try
                        {
                            sSQL = "DROP INDEX RM_WCP_FORMS";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "ALTER TABLE WCP_FORMS MODIFY(FILE_NAME VARCHAR2(64) NOT NULL)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "CREATE UNIQUE INDEX RM_WCP_FORMS ON WCP_FORMS(FILE_NAME)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
                        }
                        break;
                    case RiskmasterDBTypes.DBMS_IS_ODBC:
                    case RiskmasterDBTypes.DBMS_IS_SYBASE:
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                    default:
                        try
                        {
                            sSQL = "DROP INDEX WCP_FORMS.RM_WCP_FORMS";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "ALTER TABLE WCP_FORMS ALTER COLUMN FILE_NAME VARCHAR(64) NOT NULL";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                            sSQL = "CREATE UNIQUE INDEX RM_WCP_FORMS ON WCP_FORMS(FILE_NAME)";
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
                        }
                        break;
                }

                iReturnVal = 1;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: [UpdateFunctions.DataBaseUpgradeA] " + ex.Message);
            }

            return iReturnVal;
        }

        #endregion

        /// <summary>
        /// return proper error codes for forgive statements
        /// </summary>
        /// <param name="sSQL"></param>
        /// <returns></returns>
        public static string CheckForgive(string sSQL, ref bool bForgive)
        {
            bForgive = false;

            sSQL = sSQL.Replace(" \t", " ");
            sSQL = sSQL.Replace(" \t\t", " ");
            sSQL = sSQL.Replace("\t", " ");
            sSQL = sSQL.Replace(" (", "(");
            sSQL = sSQL.Trim();

            if (sSQL.Length >= 9)
            {
                if (sSQL.Substring(0, 9).ToUpper() == "[FORGIVE]")
                {
                    sSQL = sSQL.Substring(9);

                    if (sSQL.IndexOf("ALTER TABLE ") >= 0)
                    {
                        sSQL = "[FORGIVE_ALTER] " + sSQL;
                    }
                    else if (sSQL.IndexOf("CREATE TABLE ") >= 0)
                    {
                        sSQL = "[FORGIVE_CREATETABLE] " + sSQL;
                    }
                    else if (sSQL.IndexOf("CREATE INDEX ") >= 0)
                    {
                        sSQL = "[FORGIVE_CREATEINDEX] " + sSQL;
                    }
                    else if (sSQL.IndexOf("CREATE UNIQUE INDEX ") >= 0)
                    {
                        sSQL = "[FORGIVE_CREATEINDEX] " + sSQL;
                    }
                    else if (sSQL.IndexOf("DROP INDEX ") >= 0)
                    {
                        sSQL = "[FORGIVE_DROPINDEX] " + sSQL;
                    }
                    else if (sSQL.IndexOf("DROP TABLE ") >= 0)
                    {
                        sSQL = "[FORGIVE_DROPTABLE] " + sSQL;
                    }
                    else if (sSQL.IndexOf("INSERT INTO ") >= 0)
                    {
                        sSQL = "[FORGIVE_INSERT] " + sSQL;
                    }
                    else
                    {
                        sSQL = "[FORGIVE] " + sSQL;
                    }
                }
            }

            if (sSQL.IndexOf("[FORGIVE] ") >= 0)
            {
                sSQL = sSQL.Substring(10);
                bForgive = true; //traditional - FORGIVE EVERYTHING
                sNativeError = string.Empty;
                sODBCError = string.Empty;
            }
            else if (sSQL.IndexOf("[FORGIVE_ALTER] ") >= 0)
            {
                sSQL = sSQL.Substring(15);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "2705";
                            sODBCError = "S0021";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "1430";
                            sODBCError = String.Empty;
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "S0021";
                            break;
                        }
                }
            }
            else if (sSQL.IndexOf("[FORGIVE_CREATETABLE] ") >= 0)
            {
                sSQL = sSQL.Substring(22);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "2714";
                            sODBCError = "S0001";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "955";
                            sODBCError = "S0001";
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "S0001";
                            break;
                        }
                }
            }
            else if (sSQL.IndexOf("[FORGIVE_CREATEINDEX] ") >= 0)
            {
                sSQL = sSQL.Substring(22);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "1913";
                            sODBCError = "S0011";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "955";
                            sODBCError = "S0001";
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "S0011";
                            break;
                        }
                }
            }
            else if (sSQL.IndexOf("[FORGIVE_DROPTABLE] ") >= 0)
            {
                sSQL = sSQL.Substring(20);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "3701";
                            sODBCError = "S0002";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "942";
                            sODBCError = "S0002";
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "S0002";
                            break;
                        }
                }
            }
            else if (sSQL.IndexOf("[FORGIVE_DROPINDEX] ") >= 0)
            {
                sSQL = sSQL.Substring(20);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "3703";
                            sODBCError = "S0012";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "1418";
                            sODBCError = String.Empty;
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "S0012";
                            break;
                        }
                }
            }
            else if (sSQL.IndexOf("[FORGIVE_INSERT] ") >= 0)
            {
                sSQL = sSQL.Substring(17);
                bForgive = true; //FORGIVE EVERYTHING - log if not a duplicate

                switch (DisplayDBUpgrade.g_dbMake)
                {
                    case RiskmasterDBTypes.DBMS_IS_SQLSRVR:
                        {
                            sNativeError = "2601";
                            sODBCError = "23000";
                            break;
                        }
                    case RiskmasterDBTypes.DBMS_IS_ORACLE:
                        {
                            sNativeError = "1";
                            sODBCError = "23000";
                            break;
                        }
                    default:
                        {
                            sNativeError = String.Empty;
                            sODBCError = "23000";
                            break;
                        }
                }
            }

            return sSQL;
        }

        /// <summary>
        /// convert data types per DBType for use in alter table statements
        /// </summary>
        /// <param name="nFieldType"></param>
        /// <param name="nSize"></param>
        /// <returns></returns>
        public static string sTypeMap(int nFieldType, int nSize)
        {
            var sType = string.Empty;

            switch (nFieldType)
            {
                case (0):
                case (3):
                case (4):
                case (10):
                case (12):
                case (13)://string, date, time, claim lookup, event lookup, vehicle lookup
                    {
                        switch (DisplayDBUpgrade.g_dbMake)
                        {
                            case (RiskmasterDBTypes.DBMS_IS_SQLSRVR):
                                {
                                    sType = "VARCHAR";
                                    break;
                                }
                            case (RiskmasterDBTypes.DBMS_IS_ORACLE):
                                {
                                    sType = "VARCHAR2";
                                    break;
                                }
                        }
                        sType += "(" + nSize + ")";
                        break;
                    }
                case (6):
                case (7):
                case (8):
                case (9):
                case (14):
                case (15):
                case (22): //User look up
                case (16)://code, primary key, entity, state, multi-code, multi-entity, multi-state
                case (31)://MITS # 29793 - 20120926 - bsharma33 - BR Id # 5.1.22 (Adding a new supplemental field type "checkbox" ) 
                    {
                        switch (DisplayDBUpgrade.g_dbMake)
                        {
                            case (RiskmasterDBTypes.DBMS_IS_SQLSRVR):
                                {
                                    sType = "INT";
                                    break;
                                }
                            case (RiskmasterDBTypes.DBMS_IS_ORACLE):
                                {
                                    sType = "NUMBER(10,0)";
                                    break;
                                }
                        }
                        break;
                    }
                case (1):
                case (2):// number, currency (float)
                    {
                        switch (DisplayDBUpgrade.g_dbMake)
                        {
                            case (RiskmasterDBTypes.DBMS_IS_SQLSRVR):
                                {
                                    sType = "FLOAT";
                                    break;
                                }
                            case (RiskmasterDBTypes.DBMS_IS_ORACLE):
                                {
                                    sType = "NUMBER";
                                    break;
                                }
                        }
                        break;
                    }
                case (5):
                case (25): // HTML text 
                case (11): //free text (and old multi-valued)
                case (23): //hyperlink - Added for RMA- 35232
                    {
                        switch (DisplayDBUpgrade.g_dbMake)
                        {
                            case (RiskmasterDBTypes.DBMS_IS_SQLSRVR):
                                {
                                    sType = "TEXT";
                                    break;
                                }
                            case (RiskmasterDBTypes.DBMS_IS_ORACLE):
                                {
                                    sType = "CLOB";
                                    break;
                                }
                        }
                        break;
                    }
            }

            //add null for sql and oracle fields
            if (DisplayDBUpgrade.g_dbMake == RiskmasterDBTypes.DBMS_IS_SQLSRVR | DisplayDBUpgrade.g_dbMake == RiskmasterDBTypes.DBMS_IS_ORACLE)
            {
                sType += " NULL";
            }

            return sType;
        }

        /// <summary>
        /// updates the XML Views in the dB for Form Data Manager
        /// </summary>
        /// <returns></returns>
        public static bool UpdateFDMViews(bool bIsSilent, DbUpgradeType type, string oDBCName)
        {
            DisplayDBUpgrade.g_ViewConnectString = DisplayDBUpgrade.GetDbUpgradeConnectionStrings(DbUpgradeConnectionStrings.RMViews);
            bool bInsertXmlViews = (DisplayDBUpgrade.INSERTXMLVIEWS.ToUpper() == bool.TrueString.ToUpper()) ? true : false;

            string sLogPath = DisplayDBUpgrade.GetLogFilePath(type, oDBCName);
            string strViewsPath = String.Format("{0}\\views", Application.StartupPath);
            string strUxViewPath = String.Format("{0}\\uxviews", Application.StartupPath);
            if (!Directory.Exists(strViewsPath))
            {
                strViewsPath = String.Format(@"{0}\..\..\views", Application.StartupPath);
                if (!Directory.Exists(strViewsPath))
                {
                    DisplayDBUpgrade.LogErrors(sLogPath, "---Error: views directory not found!");
                    DisplayDBUpgrade.LogErrors(sLogPath, "\r\n===================================================================================");

                    return false;
                }
            }

            if (!bIsSilent)
            {
                frmWizard.SetOverallProgressBarProperties(0, type);
                frmWizard.SetCurrentProgressBarProperties(0, type);
                frmWizard.UpdateCurrentProgressBar(0, type);
                frmWizard.UpdateOverallProgressBar(0, type);
                frmWizard.SetOverallProgressBarProperties(4, type);
            }

            if (bInsertXmlViews)
            {
                DisplayDBUpgrade.LogErrors(sLogPath, "\r\nCopying Existing Views Started - " + DateTime.Now);
                DisplayDBUpgrade.LogErrors(sLogPath, "===================================================================================\r\n");
                frmWizard.UpdateDBName("Copying views");
                bool bCopySuccess = CopyExistingViews(DisplayDBUpgrade.g_iDSNID, type, oDBCName);

                if (UpdateFunctions._bCopyCustomViews)
                {
                    CopyExistingCustomViews(type);//DisplayDBUpgrade.g_iDSNID);
                }

                if (bCopySuccess)
                {
                    DisplayDBUpgrade.LogErrors(sLogPath, "\r\n===================================================================================");
                    DisplayDBUpgrade.LogErrors(sLogPath, "Copying Existing Views Finished - " + DateTime.Now + "\r\n");
                }
                else
                {
                    DisplayDBUpgrade.LogErrors(sLogPath, "\r\n===================================================================================");
                    DisplayDBUpgrade.LogErrors(sLogPath, "Views already exist or were not found - " + DateTime.Now + "\r\n");
                }

                DisplayDBUpgrade.LogErrors(sLogPath, "\r\nUpdating Views Started - " + DateTime.Now);
                DisplayDBUpgrade.LogErrors(sLogPath, "===================================================================================\r\n");
                frmWizard.UpdateOverallProgressBar(1, type);
                try
                {
                    int lViewCnt = 0;

                    string[] fFiles = Directory.GetFiles(strViewsPath);

                    if (!bIsSilent)
                    {
                        frmWizard.SetCurrentProgressBarProperties(fFiles.Length, type);
                    }

                    foreach (string strFileName in fFiles)
                    {
                        frmWizard.UpdateDBName(strFileName);
                        FileInfo objFileInfo = new FileInfo(strFileName);
                        lViewCnt++;
                        if (objFileInfo.Extension.ToLower().Equals(".xml"))
                        {
                            string sFile = objFileInfo.Name;
                            if (!bIsSilent)
                            {
                                frmWizard.UpdateExecutingText("Updating view: " + sFile, type);
                                frmWizard.UpdateScriptName(oDBCName + "(DSN) -- Updating view: " + sFile, type);
                                frmWizard.UpdateCurrentProgressBar(lViewCnt, type);
                            }

                            InsertSystemDataScreen(strFileName, 0, strUxViewPath, sLogPath, oDBCName);
                        }
                    }
                    frmWizard.UpdateOverallProgressBar(2, type);
                    frmWizard.UpdateDBName("Updating UX");
                    UpdateModifiedInUX(DisplayDBUpgrade.g_iDSNID, oDBCName, sLogPath, type, bIsSilent);
                    frmWizard.UpdateOverallProgressBar(3, type);
                    frmWizard.UpdateDBName("Updating ux views");
                    UpdateUXViews(DisplayDBUpgrade.g_iDSNID, strUxViewPath, oDBCName, sLogPath);
                    frmWizard.UpdateOverallProgressBar(4, type);
                }
                catch (Exception ex)
                {
                    DisplayDBUpgrade.LogErrors(sLogPath, "-Error: " + ex.Message);
                    DisplayDBUpgrade.LogErrors(sLogPath, "\r\n===================================================================================");
                    DisplayDBUpgrade.LogErrors(sLogPath, "Updating Views Finished - " + DateTime.Now + "\r\n");
                    return false;
                }

                DisplayDBUpgrade.LogErrors(sLogPath, "\r\n===================================================================================");
                DisplayDBUpgrade.LogErrors(sLogPath, "Updating Views Finished - " + DateTime.Now + "\r\n");
            }

            return true;
        }

        /// <summary>
        /// insert form XML into database
        /// </summary>
        /// <param name="strFormPath"></param>
        /// <param name="lViewID"></param>
        /// <returns></returns>
        public static bool InsertSystemDataScreen(string strFormPath, int lViewID, string sUxFilePath, string sLogPath, string dsnName)
        {
            string sFormName = String.Empty;
            string sFormTitle = String.Empty;
            const string strParameterName = "XMLVIEW";
            const string strParameterNameUX = "UX_XMLVIEW";
            StringBuilder strSQLBuilder = new StringBuilder();
            XmlDocument dom = new XmlDocument();
            XslCompiledTransform XctModify;
            Riskmaster.Common.Constants objConst = new Riskmaster.Common.Constants();
            XmlDocument objUpdXml = null;
            string strFile = string.Empty;
            XmlDocument domCustom = new XmlDocument();
            string strCustomPath = string.Empty;
            bool bcustom = false;
            try
            {
                XctModify = new XslCompiledTransform();
                XctModify.Load(typeof(xmlTransform));
                FileInfo objFileInfo = new FileInfo(strFormPath);
                sFormName = objFileInfo.Name;
                dom.Load(strFormPath);
                sFormTitle = (dom.SelectSingleNode("//form/@title") != null) ? dom.SelectSingleNode("//form/@title").InnerText
                                                                             : "Unspecified";
                string sCustomFileName = Path.Combine("Custom", sFormName);
                strCustomPath = Path.Combine(Path.GetFullPath(strFormPath).Replace(sFormName, ""), sCustomFileName);

                if (File.Exists(strCustomPath))
                {
                    domCustom.Load(strCustomPath);
                    bcustom = true;
                    MergeXmls(dom.DocumentElement, domCustom.DocumentElement, dom);
                }

                //Delete existing view
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, RISKMASTERScripts.DeletePowerViews(lViewID, sFormName, DisplayDBUpgrade.g_iDSNID));
                string strParameterType = RiskmasterDBTypes.ConvertDBParameters(DisplayDBUpgrade.g_dbMake);
                string strParameter = string.Format("~{0}~", strParameterName);
                string strParameterUX = string.Format("~{0}~", strParameterNameUX);

                if (sFormName != "personinvolvedlist.xml")
                {
                    if (objConst.UxViews.Exists(x => string.Equals(x, sFormName)))
                    {
                        objUpdXml = new XmlDocument();
                        if (File.Exists(sUxFilePath + "\\" + sFormName))
                        {
                            strFile = System.IO.File.ReadAllText(sUxFilePath + "\\" + sFormName);
                            objUpdXml.LoadXml(strFile);
                        }
                    }
                    else
                    {
                        objUpdXml = new XmlDocument();
                        XsltArgumentList xslArg = new XsltArgumentList();
                        StringWriter sw = new StringWriter();

                        //rsolanki2: Performance updates                 
                        XctModify.Transform(dom, xslArg, sw);
                        objUpdXml.LoadXml(sw.ToString());
                    }
                }

                strSQLBuilder.Append("INSERT INTO NET_VIEW_FORMS (VIEW_ID, DATA_SOURCE_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML, UX_VIEW_XML)");
                strSQLBuilder.Append("VALUES (");
                strSQLBuilder.Append(lViewID);
                strSQLBuilder.Append(",");
                strSQLBuilder.Append(DisplayDBUpgrade.g_iDSNID);
                strSQLBuilder.Append(",");
                strSQLBuilder.Append(string.Format("'{0}'", sFormName));
                strSQLBuilder.Append(",1,");
                strSQLBuilder.Append(string.Format("'{0}'", sFormTitle));
                strSQLBuilder.Append(",");
                strSQLBuilder.Append(strParameter);
                strSQLBuilder.Append(",");
                strSQLBuilder.Append(strParameterUX);
                strSQLBuilder.Append(")");

                NameValueCollection nvColl = new NameValueCollection { { strParameterName, dom.OuterXml } };

                if (objUpdXml != null)
                {
                    objUpdXml = PVFormEdit.UpdateColRowSpan<XmlDocument>(objUpdXml);
                    nvColl.Add(strParameterUX, objUpdXml.OuterXml);
                }

                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, strSQLBuilder.ToString(), nvColl);
                if (bcustom)
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, RISKMASTERScripts.DeletePowerViews(-1, sFormName, DisplayDBUpgrade.g_iDSNID));
                    strSQLBuilder.Length = 0;
                    strSQLBuilder.Append("INSERT INTO NET_VIEW_FORMS (VIEW_ID, DATA_SOURCE_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML)");
                    strSQLBuilder.Append("VALUES (");
                    strSQLBuilder.Append(-1);
                    strSQLBuilder.Append(",");
                    strSQLBuilder.Append(DisplayDBUpgrade.g_iDSNID);
                    strSQLBuilder.Append(",");
                    strSQLBuilder.Append(string.Format("'{0}'", sFormName));
                    strSQLBuilder.Append(",1,");
                    strSQLBuilder.Append(string.Format("'{0}'", sFormTitle));
                    strSQLBuilder.Append(",");
                    strSQLBuilder.Append(strParameter);
                    strSQLBuilder.Append(")");

                    NameValueCollection nvCollCustom = new NameValueCollection { { strParameterName, dom.OuterXml } };
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, strSQLBuilder.ToString(), nvCollCustom);
                }
                return true;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(sLogPath, "-Error: " + dsnName + "(DSN) -- " + ex.Message, "VIEW", GetErrorDic(sFormName, 0, dsnName + "(DSN) -- " + ex.Message, dsnName + "(DSN) -- " + ex.Message, "VIEW"), DbUpgradeType.RMViews);
                return false;
            }
        }

        /// <summary>
        /// copy views data from source dB to new VIEWS dB
        /// </summary>
        /// <param name="iDSN"></param>
        /// <returns></returns>
        public static void CopyExistingCustomViews(DbUpgradeType type)
        {
            XmlDocument dom = new XmlDocument();
            XslCompiledTransform XctModify;
            XctModify = new XslCompiledTransform();
            XctModify.Load(typeof(xmlTransform));

            string sSQL = "DELETE FROM NET_VIEW_FORMS WHERE VIEW_ID < 0 AND  DATA_SOURCE_ID = "
                + DisplayDBUpgrade.g_iDSNID;

            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sSQL);

            sSQL = "SELECT VIEW_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID < 0 ";// AND DATA_SOURCE_ID = " + DisplayDBUpgrade.g_iDSNID;
            StringBuilder strSQLBuild = new StringBuilder();

            frmWizard.UpdateExecutingText("Copying Custom Views.......", type);
            using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
            {
                while (rdr.Read())
                {
                    strSQLBuild.Remove(0, strSQLBuild.Length);//clear existing string

                    dom.LoadXml(rdr["VIEW_XML"].ToString());

                    XmlDocument objUpdXml = new XmlDocument();
                    XsltArgumentList xslArg = new XsltArgumentList();
                    StringWriter sw = new StringWriter();

                    XctModify.Transform(dom, xslArg, sw);
                    objUpdXml.LoadXml(sw.ToString());

                    DbConnection oConnection = null;
                    DbCommand oCommand = null;
                    DbParameter objParam = null;
                    DbParameter objParamUX = null;

                    oConnection = DbFactory.GetDbConnection(DisplayDBUpgrade.g_ViewConnectString);
                    oConnection.Open();
                    oCommand = oConnection.CreateCommand();

                    strSQLBuild.AppendFormat("INSERT INTO NET_VIEW_FORMS (VIEW_ID, DATA_SOURCE_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML, UX_VIEW_XML) VALUES ({0},{1},'{2}',1,'{3}','{4}',~VXML~, ~UX_VXML~)",
                        rdr["VIEW_ID"], //param 0
                        DisplayDBUpgrade.g_iDSNID, //param 1
                        sSQLStringLiteral(rdr["FORM_NAME"].ToString()), //param 2
                        sSQLStringLiteral(rdr["CAPTION"].ToString())); //param 3
                    oCommand.Parameters.Clear();
                    objParam = oCommand.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = sSQLStringLiteral(rdr["VIEW_XML"].ToString());
                    objParam.ParameterName = "VXML";
                    objParam.SourceColumn = "VIEW_XML";
                    oCommand.Parameters.Add(objParam);
                    objParamUX = oCommand.CreateParameter();
                    objParamUX.Direction = ParameterDirection.Input;
                    objParamUX.Value = sSQLStringLiteral(objUpdXml.OuterXml);
                    objParamUX.ParameterName = "UX_VXML";
                    objParamUX.SourceColumn = "UX_VIEW_XML";
                    oCommand.Parameters.Add(objParamUX);
                    oCommand.CommandText = strSQLBuild.ToString();
                    oCommand.ExecuteNonQuery();

                    oConnection.Close();
                    oConnection.Dispose();
                }
            }
        }

        /// <summary>
        /// copy views data from source dB to new VIEWS dB
        /// </summary>
        /// <param name="iDSN"></param>
        /// <returns></returns>
        public static bool CopyExistingViews(int iDSN, DbUpgradeType type, string oDBCName)
        {
            StringBuilder strSQLBuild = new StringBuilder();
            XmlDocument dom = new XmlDocument();
            XslCompiledTransform XctModify;
            //string sPath = string.Empty;

            try
            {
                XctModify = new XslCompiledTransform();
                XctModify.Load(typeof(xmlTransform));
                string sSQL = "SELECT COUNT(*) ROWCNT FROM NET_VIEW_FORMS WHERE VIEW_ID > 0 AND DATA_SOURCE_ID = " + DisplayDBUpgrade.g_iDSNID;
                int lCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL);

                if (lCount > 0)
                {
                    return true;
                }

                frmWizard.UpdateExecutingText("Copying Views.......", type);

                sSQL = "SELECT * FROM NET_VIEWS WHERE VIEW_ID > 0";

                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
                {
                    while (rdr.Read())
                    {
                        //clear existing string
                        strSQLBuild.Remove(0, strSQLBuild.Length);

                        strSQLBuild.Append("INSERT INTO NET_VIEWS (VIEW_ID, DATA_SOURCE_ID, VIEW_NAME, VIEW_DESC, HOME_PAGE, PAGE_MENU) ");
                        strSQLBuild.Append("VALUES(");
                        strSQLBuild.Append(rdr["VIEW_ID"]);
                        strSQLBuild.Append(",");
                        strSQLBuild.Append(DisplayDBUpgrade.g_iDSNID);
                        strSQLBuild.Append(",'");
                        strSQLBuild.Append(rdr["VIEW_NAME"].ToString().Replace("'", "''"));
                        strSQLBuild.Append("','");
                        strSQLBuild.Append(rdr["VIEW_DESC"].ToString().Replace("'", "''"));
                        strSQLBuild.Append("','");
                        strSQLBuild.Append(rdr["HOME_PAGE"].ToString().Replace("'", "''"));
                        strSQLBuild.Append("','");
                        strSQLBuild.Append(rdr["PAGE_MENU"]);
                        strSQLBuild.Append("')");

                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, strSQLBuild.ToString());
                    }
                }

                //copy net_views_members table
                #region NET_VIEWS_MEMBERS
                sSQL = "SELECT * FROM NET_VIEWS_MEMBERS WHERE VIEW_ID > 0";
                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
                {
                    while (rdr.Read())
                    {
                        //clear existing string
                        strSQLBuild.Remove(0, strSQLBuild.Length);

                        strSQLBuild.Append("INSERT INTO NET_VIEWS_MEMBERS (VIEW_ID, DATA_SOURCE_ID, MEMBER_ID, ISGROUP) ");
                        strSQLBuild.Append("VALUES(");
                        strSQLBuild.Append(rdr["VIEW_ID"]);
                        strSQLBuild.Append(",");
                        strSQLBuild.Append(DisplayDBUpgrade.g_iDSNID);
                        strSQLBuild.Append(",");
                        strSQLBuild.Append(rdr["MEMBER_ID"]);
                        strSQLBuild.Append(",");
                        strSQLBuild.Append(rdr["ISGROUP"]);
                        strSQLBuild.Append(")");

                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, strSQLBuild.ToString());
                    }
                }
                #endregion

                //copy net_view_forms table
                #region NET_VIEW_FORMS
                sSQL = "SELECT * FROM NET_VIEW_FORMS WHERE VIEW_ID > 0";
                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
                {
                    while (rdr.Read())
                    {
                        strSQLBuild.Remove(0, strSQLBuild.Length);//clear existing string

                        dom.LoadXml(rdr["VIEW_XML"].ToString());

                        XmlDocument objUpdXml = new XmlDocument();
                        XsltArgumentList xslArg = new XsltArgumentList();
                        StringWriter sw = new StringWriter();

                        //rsolanki2: Performance updates                 
                        XctModify.Transform(dom, xslArg, sw);
                        objUpdXml.LoadXml(sw.ToString());

                        DbConnection oConnection = null;
                        DbCommand oCommand = null;
                        DbParameter objParam = null;
                        DbParameter objParamUX = null;

                        oConnection = DbFactory.GetDbConnection(DisplayDBUpgrade.g_ViewConnectString);
                        oConnection.Open();
                        oCommand = oConnection.CreateCommand();

                        strSQLBuild.AppendFormat("INSERT INTO NET_VIEW_FORMS (VIEW_ID, DATA_SOURCE_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML, UX_VIEW_XML) VALUES ({0},{1},'{2}',1,'{3}','{4}',~VXML~,~UX_VXML~)",
                            rdr["VIEW_ID"], //param 0
                            DisplayDBUpgrade.g_iDSNID, //param 1
                            sSQLStringLiteral(rdr["FORM_NAME"].ToString()), //param 2
                            sSQLStringLiteral(rdr["CAPTION"].ToString())); //param 3
                        oCommand.Parameters.Clear();
                        objParam = oCommand.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = sSQLStringLiteral(rdr["VIEW_XML"].ToString());
                        objParam.ParameterName = "VXML";
                        objParam.SourceColumn = "VIEW_XML";
                        oCommand.Parameters.Add(objParam);
                        objParamUX = oCommand.CreateParameter();
                        objParamUX.Direction = ParameterDirection.Input;
                        objParamUX.Value = sSQLStringLiteral(objUpdXml.OuterXml);
                        objParamUX.ParameterName = "UX_VXML";
                        objParamUX.SourceColumn = "UX_VIEW_XML";
                        oCommand.Parameters.Add(objParamUX);
                        oCommand.CommandText = strSQLBuild.ToString();
                        oCommand.ExecuteNonQuery();

                        oConnection.Close();
                        oConnection.Dispose();
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                frmWizard.UpdateExecutingText(String.Empty, type);
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "-Error: " + ex.Message + "\r\n" + strSQLBuild.ToString());
                return false;
            }

            return true;
        }

        /// <summary>
        /// update power views
        /// </summary>
        /// <returns></returns>
        public static bool UpdatePowerViews(bool bIsSilent, DbUpgradeType type, string oDBCName)
        {
            XmlDocument dom = new XmlDocument();
            NameValueCollection collViews = new NameValueCollection();

            if (!bIsSilent)
            {
                //frmWizard.UpdateScriptName("Updating Powerviews.....", type);
            }
            else
            {
                Console.WriteLine("Updating Powerviews");
            }

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\nUpdating Powerviews Started - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================\r\n");

            //Go through powerview screens that have known changes
            using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, RISKMASTERScripts.GetPowerViews(DisplayDBUpgrade.g_iDSNID)))
            {
                while (rdr.Read())
                {
                    collViews.Add(rdr["VIEW_ID"].ToString(), rdr["FORM_NAME"].ToString());
                }
            }

            if (!bIsSilent)
            {
                frmWizard.SetCurrentProgressBarProperties(collViews.Count, type);
                frmWizard.UpdateCurrentProgressBar(0, type);
                //frmWizard.SetOverallProgressBarProperties(collViews.Count, type);
                //frmWizard.UpdateOverallProgressBar(0, type);
            }

            foreach (string myKey in collViews.AllKeys)
            {
                foreach (string myValue in collViews.GetValues(myKey))
                {
                    bool bModified = false;
                    string strSQL = String.Empty;
                    string strViewXML = String.Empty;

                    if (!bIsSilent)
                    {
                        frmWizard.UpdateExecutingText(String.Format("Updating form: {0} in Powerview ID: {1}", myValue, myKey), type);
                    }

                    strSQL = RISKMASTERScripts.GetPowerViewsByName(Convert.ToInt32(myKey), myValue, DisplayDBUpgrade.g_iDSNID);

                    using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, strSQL))
                    {
                        while (rdr.Read())
                        {
                            strViewXML = rdr["VIEW_XML"].ToString();
                        }
                    }

                    if (String.IsNullOrEmpty(strViewXML))
                    {
                        continue;
                    }
                    else
                    {
                        dom.LoadXml(strViewXML);
                    }

                    switch (myValue)
                    {
                        case "eventdatedtext.xml":
                            #region eventdatedtext.xml
                            {
                                XmlElement xmlElement = (XmlElement)dom.SelectSingleNode("//group[@name='datedtext']");
                                if (xmlElement != null)
                                {
                                    xmlElement.SetAttribute("name", "datetextgroup");
                                    bModified = true;
                                }
                                break;
                            }
                        #endregion
                        case "entitymaint.xml":
                            #region entitymaint.xml
                            {
                                XmlElement xmlElement = (XmlElement)dom.SelectSingleNode("//control[@name='EntityXOperatingAsGrid' and @hidenodes='|OperatingId|EntityId|Initial|']");
                                if (xmlElement != null)
                                {
                                    xmlElement.SetAttribute("hidenodes", "|OperatingId|EntityId|");
                                    bModified = true;
                                }
                                break;
                            }
                        #endregion
                        case "people.xml":
                            #region people.xml
                            {
                                XmlElement xmlElement = (XmlElement)dom.SelectSingleNode("//control[@name='EntityXOperatingAsGrid' and @hidenodes='|OperatingId|EntityId|Initial|']");
                                if (xmlElement != null)
                                {
                                    xmlElement.SetAttribute("hidenodes", "|OperatingId|EntityId|");
                                    bModified = true;
                                }
                                break;
                            }
                        #endregion
                        case "event.xml":
                            #region event.xml
                            {
                                XmlElement xmlElement = (XmlElement)dom.SelectSingleNode("//control[@name='eventdescription' and @readonly='true']");
                                if (xmlElement != null)
                                {
                                    xmlElement.RemoveAttribute("readonly");
                                    bModified = true;
                                }
                                break;
                            }
                        #endregion
                        default:
                            break;
                    }

                    //Update the xml
                    if (bModified)
                    {
                        string sSQL = String.Format("UPDATE NET_VIEW_FORMS SET VIEW_XML = '{0}' WHERE VIEW_ID = {1} AND FORM_NAME = '{2}'", sSQLStringLiteral(dom.OuterXml), Convert.ToInt32(myKey), myValue);

                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sSQL);
                    }
                }

                // akaushik5 Added for MITS 30290 Starts
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CREATEDYNAMICVIEWS"])
                    && ConfigurationManager.AppSettings["CREATEDYNAMICVIEWS"].ToLower().Equals("true"))
                {
                    if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["DYNAMICVIEWS"]))
                    {
                        StringBuilder sInsertQuery = new StringBuilder();
                        List<string> dynamicViews = ConfigurationManager.AppSettings["DYNAMICVIEWS"].Split(',').ToList();
                        dynamicViews.ForEach(x =>
                        {
                            string sSql = string.Format("SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE VIEW_ID={0} AND FORM_NAME='{1}' AND DATA_SOURCE_ID = {2}", Convert.ToInt32(myKey), string.Format("{0}d.xml", x), DisplayDBUpgrade.g_iDSNID);
                            int lCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSql);

                            if (lCount == 0)
                            {
                                sInsertQuery.Remove(0, sInsertQuery.Length);
                                string caption = string.Empty;
                                string viewXml = string.Empty;
                                string pageContent = string.Empty;
                                sSql = RISKMASTERScripts.GetDynamicPowerViews(DisplayDBUpgrade.g_iDSNID, Convert.ToInt32(myKey), string.Format("{0}.xml", x));
                                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, sSql))
                                {
                                    while (rdr.Read())
                                    {
                                        sInsertQuery.Remove(0, sInsertQuery.Length);

                                        using (DbConnection oConnection = DbFactory.GetDbConnection(DisplayDBUpgrade.g_ViewConnectString))
                                        {
                                            oConnection.Open();
                                            using (DbCommand oCommand = oConnection.CreateCommand())
                                            {
                                                DbParameter objParam = null;

                                                sInsertQuery.AppendFormat("INSERT INTO NET_VIEW_FORMS ( DATA_SOURCE_ID, VIEW_ID, FORM_NAME, TOPLEVEL, CAPTION, VIEW_XML) VALUES ({0},{1},'{2}',1,'{3}',~VXML~)",
                                                    DisplayDBUpgrade.g_iDSNID,
                                                    rdr["VIEW_ID"],
                                                    sSQLStringLiteral(string.Format("{0}d.xml", x)), //param 2
                                                    sSQLStringLiteral(rdr["CAPTION"].ToString())); //param 3
                                                oCommand.Parameters.Clear();
                                                objParam = oCommand.CreateParameter();
                                                objParam.Direction = ParameterDirection.Input;
                                                objParam.Value = sSQLStringLiteral(rdr["VIEW_XML"].ToString());
                                                objParam.ParameterName = "VXML";
                                                objParam.SourceColumn = "VIEW_XML";
                                                oCommand.Parameters.Add(objParam);
                                                oCommand.CommandText = sInsertQuery.ToString();
                                                oCommand.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        );
                    }
                }
                // akaushik5 Added for MITS 30290 Ends
            }

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "Updating Powerviews Finished - " + DateTime.Now + "\r\n");

            return true;
        }

        private static string TransformView(string viewXml)
        {
            string transformedView = string.Empty;
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            XElement element = new XElement("form");
            XElement group = XElement.Parse(viewXml);
            element.Add(group);
            UXXsltTransform.Transform(element.CreateReader(), xslArg, sw);
            group = XElement.Parse(sw.ToString());
            if (!object.ReferenceEquals(group, null) && !object.ReferenceEquals(group.Descendants("group"), null) && group.Descendants("group").Count() > 0)
            {
                transformedView = group.Descendants("group").FirstOrDefault().ToString();
            }

            return transformedView;
        }

        /// <summary>
        /// Updates the ux views.
        /// </summary>
        /// <param name="dsnId">The DSN identifier.</param>
        public static void UpdateModifiedInUX(int dsnId, string dsnName, string sLogPath, DbUpgradeType type, bool bIsSilent)
        {
            string sql = string.Empty;
            string sSQL = string.Empty;
            string sFormName = string.Empty;
            string viewList = "'adjuster.xml','adjusterdatedtext.xml','arbitration.xml','attachdiary.xml','casemanagement.xml','casemanagementlist.xml','casemgrnotes.xml','claimant.xml','claimgc.xml','claimva.xml','claimwc.xml','cmxaccommodation.xml','cmxcmgrhist.xml','cmxmedmgtsavings.xml','cmxtreatmentpln.xml','cmxvocrehab.xml','defendant.xml','demandoffer.xml','event.xml','eventdatedtext.xml','eventintervention.xml','expert.xml','fallinfo.xml','funds.xml','insuredloss.xml','jurisdictionlicensecodes.xml','liabilityloss.xml','litigation.xml','medwatch.xml','medwatchtest.xml','osha.xml','picertification.xml','pidependent.xml','pidriver.xml','pieducation.xml','piemployee.xml','piinjury.xml','pimedstaff.xml','pimedstaffcertification.xml','pimedstaffprivilege.xml','piother.xml','pipatient.xml','piphysician.xml','piprevhospital.xml','piprivilege.xml','piprocedure.xml','pirestriction.xml','piworkloss.xml','propertyloss.xml','providercontract.xml','qmcommdeptreview.xml','qminitialreview.xml','qmphysadvreview.xml','qmqualmgrreview.xml','reservecurrent.xml','salvage.xml','sentinel.xml','siteunit.xml','subrogation.xml','unit.xml','vssassignment.xml'";
            try
            {
                List<dynamic> configSections = new List<dynamic>();
                XmlDocument uxXML = new XmlDocument();
                sSQL = string.Format("SELECT VIEW_ID, FORM_NAME, UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID > 0 AND DATA_SOURCE_ID = {0} AND FORM_NAME IN({1})", dsnId, viewList);
                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, sSQL))
                {
                    while (rdr.Read())
                    {
                        dynamic data = new ExpandoObject();
                        data.formName = sSQLStringLiteral(rdr["FORM_NAME"].ToString());
                        data.uxViewXml = rdr.GetString("UX_VIEW_XML");
                        data.viewId = rdr["VIEW_ID"];
                        configSections.Add(data);

                        //sFormName = sSQLStringLiteral(rdr["FORM_NAME"].ToString());
                        //if (!string.IsNullOrEmpty(rdr.GetString("UX_VIEW_XML")))
                        //{
                        //    uxXML.LoadXml(rdr.GetString("UX_VIEW_XML"));
                        //    XmlElement element = uxXML.SelectSingleNode("//form") as XmlElement;
                        //    element.SetAttribute("modifiedinux", "true");
                        //    sql = string.Format("UPDATE NET_VIEW_FORMS SET UX_VIEW_XML = '{0}' WHERE VIEW_ID = {1} AND FORM_NAME = '{2}'", sSQLStringLiteral(uxXML.OuterXml), rdr["VIEW_ID"], sFormName);
                        //    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sql);
                        //}
                    }
                }

                configSections.ForEach(x =>
                {
                    sFormName = x.formName;
                    if (!string.IsNullOrEmpty(x.uxViewXml))
                    {
                        if (!bIsSilent)
                        {
                            frmWizard.SetCurrentProgressBarProperties(0, type);
                            frmWizard.SetCurrentProgressBarProperties(3, type);
                            frmWizard.UpdateCurrentProgressBar(1, type);
                            frmWizard.UpdateScriptName(dsnName + "(DSN) -- Updating view: " + sFormName, type);
                        }


                        uxXML.LoadXml(x.uxViewXml);
                        if (!bIsSilent)
                            frmWizard.UpdateCurrentProgressBar(2, type);
                        XmlElement element = uxXML.SelectSingleNode("//form") as XmlElement;
                        element.SetAttribute("modifiedinux", "true");
                        uxXML = PVFormEdit.UpdateColRowSpan<XmlDocument>(uxXML);
                        sql = string.Format("UPDATE NET_VIEW_FORMS SET UX_VIEW_XML = '{0}' WHERE VIEW_ID = {1} AND FORM_NAME = '{2}'", sSQLStringLiteral(uxXML.OuterXml), x.viewId, sFormName);
                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sql);

                        if (!bIsSilent)
                            frmWizard.UpdateCurrentProgressBar(3, type);
                    }
                });
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(sLogPath, "-Error: " + dsnName + "(DSN) -- " + ex.Message, "VIEW", GetErrorDic(sFormName, 0, dsnName + "(DSN) -- " + ex.Message, dsnName + "(DSN) -- " + ex.Message, "VIEW"), DbUpgradeType.RMViews);
            }
        }

        /// <summary>
        /// Updates the ux views.
        /// </summary>
        /// <param name="dsnId">The DSN identifier.</param>
        public static void UpdateUXViews(int dsnId, string uxFilePath, string dsnName, string sLogPath)
        {
            XmlDocument dom = new XmlDocument();
            XslCompiledTransform XctModify;
            string sSQL = string.Empty;
            //string sPath = string.Empty;
            XmlDocument objUpdXml = null;
            string strFile = string.Empty;
            string sFormName = string.Empty;
            Riskmaster.Common.Constants objConst = new Riskmaster.Common.Constants();
            try
            {
                XctModify = new XslCompiledTransform();
                XctModify.Load(typeof(xmlTransform));
                XmlDocument uxXML = new XmlDocument();
                bool updateUxView = true;
                sSQL = "SELECT FORM_NAME, UX_VIEW_XML, VIEW_XML, VIEW_ID FROM NET_VIEW_FORMS WHERE VIEW_ID > 0 AND DATA_SOURCE_ID = " + dsnId;
                List<dynamic> configSections = new List<dynamic>();
                using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, sSQL))
                {
                    while (rdr.Read())
                    {
                        dynamic data = new ExpandoObject();
                        data.formName = rdr["FORM_NAME"];
                        data.uxViewXml = rdr["UX_VIEW_XML"];
                        data.viewXml = rdr.GetString("VIEW_XML");
                        data.viewId = rdr["VIEW_ID"];
                        data.sViewXml = rdr.GetString("UX_VIEW_XML");
                        configSections.Add(data);
                    }
                }

                configSections.ForEach(p =>
                {
                    updateUxView = true;
                    sFormName = sSQLStringLiteral(p.formName.ToString());
                    if (!string.IsNullOrEmpty(p.uxViewXml.ToString()))
                    {
                        uxXML.LoadXml(p.sViewXml);
                        XmlElement element = uxXML.SelectSingleNode("//form") as XmlElement;
                        updateUxView = !(!object.ReferenceEquals(element, null) && element.HasAttribute("modifiedinux") && element.GetAttribute("modifiedinux").Equals("true", StringComparison.InvariantCultureIgnoreCase));
                    }
                    else
                    {
                        updateUxView = true;
                    }

                    if (updateUxView)
                    {
                        if (sFormName != "personinvolvedlist.xml")
                        {
                            if (objConst.UxViews.Exists(x => string.Equals(x, sFormName)))
                            {
                                if (string.IsNullOrEmpty(p.viewXml))
                                {
                                    return;
                                }

                                dom.LoadXml(p.viewXml);
                                XmlNodeList xNodeList = dom.SelectNodes("//form//control[starts-with(@name,'supp_')]");

                                objUpdXml = new XmlDocument();
                                if (File.Exists(uxFilePath + "\\" + sFormName))
                                {
                                    strFile = System.IO.File.ReadAllText(uxFilePath + "\\" + sFormName);
                                    objUpdXml.LoadXml(strFile);

                                    if (!object.ReferenceEquals(dom.SelectSingleNode("//form//group[@name='suppgroup']"), null))
                                    {
                                        XmlElement xElement = dom.CreateElement("group");

                                        foreach (XmlAttribute xAttr in dom.SelectSingleNode("//form//group[@name='suppgroup']").Attributes) xElement.SetAttribute(xAttr.Name, xAttr.Value);

                                        XmlNode xDispNode = dom.CreateNode(XmlNodeType.Element, "displaycolumn", string.Empty);
                                        xElement.AppendChild(xDispNode);

                                        foreach (System.Xml.XmlNode xNode in xNodeList) xDispNode.AppendChild(xNode);

                                        XmlDocument xdoc = new XmlDocument();
                                        xdoc.LoadXml(TransformView(xElement.OuterXml));
                                        xElement.InnerXml = xdoc.SelectSingleNode("//group").InnerXml;
                                        XmlNode finalNode = objUpdXml.ImportNode(xElement, true);
                                        objUpdXml.DocumentElement.AppendChild(finalNode);
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(p.viewXml))
                                {
                                    dom.LoadXml(p.viewXml);

                                    objUpdXml = new XmlDocument();
                                    XsltArgumentList xslArg = new XsltArgumentList();
                                    StringWriter sw = new StringWriter();

                                    //rsolanki2: Performance updates                 
                                    XctModify.Transform(dom, xslArg, sw);
                                    objUpdXml.LoadXml(sw.ToString());
                                }
                            }
                        }

                        if (objUpdXml != null)
                        {
                            objUpdXml = PVFormEdit.UpdateColRowSpan<XmlDocument>(objUpdXml);
                            string sql = String.Format("UPDATE NET_VIEW_FORMS SET UX_VIEW_XML = '{0}' WHERE VIEW_ID = {1} AND FORM_NAME = '{2}'", sSQLStringLiteral(objUpdXml.OuterXml), p.viewId, sSQLStringLiteral(p.formName.ToString()));

                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sql);
                            objUpdXml = null;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(sLogPath, "-Error: " + dsnName + "(DSN) -- " + ex.Message, "VIEW", GetErrorDic(sFormName, 0, dsnName + "(DSN) -- " + ex.Message, dsnName + "(DSN) -- " + ex.Message, "VIEW"), DbUpgradeType.RMViews);
            }
        }

        /// <summary>
        /// update wpa diary
        /// </summary>
        //public static void UpdateWPADiary(bool bIsSilent)
        //{
        //    if (!bIsSilent)
        //    {
        //        frmWizard.SetCurrentProgressBarProperties(0);
        //        frmWizard.SetOverallProgressBarProperties(0);
        //        frmWizard.UpdateExecutingText(String.Empty);
        //        //frmWizard.UpdateScriptName("Updating WPA_DIARY_ENTRY.ATTACH_TABLE column.....");
        //        frmWizard.UpdateScriptName("Updating WPA Diaries.....");
        //    }
        //    else
        //    {
        //        //Console.WriteLine("Updating WPA Diaries");
        //    }

        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "\r\n");
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "Updating WPA Diaries Started - " + DateTime.Now);
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "===================================================================================");
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "\r\n");

        //    try
        //    {
        //        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateDiary());
        //    }
        //    catch(Exception ex)
        //    {
        //        DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "-Error: Updating WPA Diaries - " + ex.Message);
        //    }

        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "\r\n");
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "===================================================================================");
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "Updating WPA Diaries Finished - " + DateTime.Now);
        //    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(), "\r\n");
        //}

        /// <summary>
        /// refresh BES views for SQL Server
        /// </summary>
        public static void RefreshSQLServerBESViews(bool bIsSilent, DbUpgradeType type, string oDBCName)
        {
            int iErrorCnt = 0;
            string sSqlQuery = String.Empty;

            if (!bIsSilent)
            {
                frmWizard.SetCurrentProgressBarProperties(0, type);
                frmWizard.SetOverallProgressBarProperties(0, type);
                frmWizard.UpdateExecutingText(String.Empty, type);
                frmWizard.UpdateScriptName("Refreshing BES Views.....");
            }
            else
            {
                Console.WriteLine("Refreshing BES Views");
            }

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "Refreshing BES Views Started - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");

            using (DbReader rdr = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetBESTables()))
            {
                while (rdr.Read())
                {
                    string strTableSchema = rdr["TABLE_SCHEMA"].ToString();
                    string strTableName = rdr["TABLE_NAME"].ToString();
                    string strTableType = rdr["TABLE_TYPE"].ToString();

                    if (strTableType.ToUpper() == "BASE TABLE")
                    {
                        sSqlQuery = RISKMASTERScripts.GrantPermsToBESView(strTableSchema, strTableName);

                        try
                        {
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSqlQuery);
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "-Error: Updating - " + strTableSchema + "." + strTableName + " - " + ex.Message);
                            iErrorCnt++;
                        }
                    }
                }
            }

            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "===================================================================================");
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "Refreshing BES views Finished - " + DateTime.Now);
            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "\r\n");

            if (iErrorCnt > 0)
            {
                string sErrorMessage = iErrorCnt.ToString() + " BES View(s) did not update properly...<br />Please contact RISKMASTER support.";
                if (!bIsSilent)
                {
                    frmWizard.ErrorDisplay(sErrorMessage, "error", eWizardButtonState.False, String.Empty);
                }
                else
                {
                    Console.Error.WriteLine("Error: " + sErrorMessage);
                }

                DisplayDBUpgrade.bStop = true;
            }
        }

        /// <summary>
        /// This function will parse Alter and sp_rename statement
        /// and update HIST_TRACK_DICTIONARY_TABLE accordingly.
        /// </summary>
        /// <param name="sSQL">sSQL Statement</param>
        private static void UpdateHistTrackDictionary(string sSQL, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            string sTableName = string.Empty;
            string sOperation = string.Empty;
            string sRestQuery = string.Empty;
            string sColName = string.Empty;
            string sDataType = string.Empty;
            string sRegExp = string.Empty;
            int iRecordAffected = 0;
            int iTableId = 0;
            int iSize = 0;
            int? iPrecision = null;
            int? iScale = null;

            sSQL = sSQL.Trim().ToUpper();
            if (ValidateDataType(sSQL))
            {
                //parse alter statement and get Table name, operation and rest part of the query
                Regex regex = new Regex(@"ALTER[\s]+TABLE[\s]+(?<TABLENAME>[A-Za-z0-9_]*)[\s]+" +
                                        @"(?<OPERATION>[A-Za-z0-9_]*)[\s]*(?<RESTPART>.*)", RegexOptions.IgnoreCase);
                Match match = regex.Match(sSQL);
                if (match.Success)
                {
                    sTableName = match.Groups["TABLENAME"].Value.Trim();
                    sOperation = match.Groups["OPERATION"].Value.Trim();
                    sRestQuery = match.Groups["RESTPART"].Value.Trim();
                    iTableId = GetHistTrackTableID(sTableName);
                    if (iTableId > 0)
                    {
                        switch (sOperation)
                        {
                            case "ADD":
                                if (sRestQuery.Contains("CONSTRAINT "))
                                {   //insert into sync table
                                    InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                }
                                else
                                {
                                    sRestQuery.TrimStart('(').TrimEnd(')').Trim();
                                    string[] sArray = sRestQuery.Split(',');
                                    for (int iCount = 0; iCount < sArray.Length; iCount++)
                                    {
                                        string sRquery = sArray[iCount];
                                        sRegExp = @"^(?<COLNAME>[a-zA-z0-9_]*)[\s]+(?<DATATYPE>[a-zA-z0-9_]+)[\s]*" +
                                                  @"(?<SIZE>[\(][\s]*[0-9]*[\s]*,*[0-9]*[\s]*[\)])*";
                                        GetMetaDataOfColumn(sRquery, sRegExp, ref sColName, ref sDataType, ref iSize, ref iPrecision, ref iScale);

                                        //Add new record in Hist_Track_Dictionary table
                                        AddHistTrackDictionaryLine(sColName, sDataType, iTableId, iSize, iPrecision, iScale, type, oDBCName, iLineCount);
                                    }
                                    //insert into sync table
                                    InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                }
                                break;
                            case "ALTER":
                                sRegExp = @"COLUMN[\s]*(?<COLNAME>[a-zA-z0-9_]*)[\s]+(?<DATATYPE>[a-zA-z0-9_]+)[\s]*" +
                                          @"(?<SIZE>[\(][\s]*[0-9]*[\s]*,*[0-9]*[\s]*[\)]*)*";
                                GetMetaDataOfColumn(sRestQuery, sRegExp, ref sColName, ref sDataType, ref iSize, ref iPrecision, ref iScale);
                                //update existing record in Hist_Track_Dictionary table
                                iRecordAffected = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackDictionary(sColName, sDataType, iTableId, iSize, iPrecision, iScale));
                                if (iRecordAffected > 0 && IsTrackingEnabledClmn(sColName, iTableId))
                                {
                                    //set UPDATED_FLAG of the table in Hist_Track_Table
                                    //so whenever History Tracking Executables runs , changetable get reconfigured 
                                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackTableFlag(iTableId));
                                }

                                //insert into sync table
                                InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                break;

                            case "MODIFY":
                                sRegExp = @"\([\s]*(?<COLNAME>[a-zA-z0-9_]*)[\s]+(?<DATATYPE>[a-zA-z0-9_]+)[\s]*" +
                                          @"(?<SIZE>[\(][\s]*[0-9]*[\s]*,*[0-9]*[\s]*[\)])*";
                                GetMetaDataOfColumn(sRestQuery, sRegExp, ref sColName, ref sDataType, ref iSize, ref iPrecision, ref iScale);
                                //update existing record in Hist_Track_Dictionary table
                                iRecordAffected = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackDictionary(sColName, sDataType, iTableId, iSize, iPrecision, iScale));
                                if (iRecordAffected > 0 && IsTrackingEnabledClmn(sColName, iTableId))
                                {   //set UPDATED_FLAG of the table in Hist_Track_Table
                                    //so whenever History Tracking Executables runs , changetable get reconfigured 
                                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackTableFlag(iTableId));

                                }
                                //insert into sync table
                                InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                break;
                            case "RENAME":
                                regex = new Regex(@"COLUMN[\s]*(?<FROMCOLNAME>[a-zA-z0-9_]*)[\s]+TO[\s]+(?<TOCOLNAME>[a-zA-z0-9_]+)", RegexOptions.IgnoreCase);
                                match = regex.Match(sRestQuery);
                                if (match.Success)
                                {
                                    sColName = match.Groups["FROMCOLNAME"].Value.Trim();
                                    string sToColName = match.Groups["TOCOLNAME"].Value.Trim();
                                    //update existing record in Hist_Track_Dictionary table
                                    iRecordAffected = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackDictionary(sColName, sToColName, iTableId));
                                    if (iRecordAffected > 0 && IsTrackingEnabledClmn(sToColName, iTableId))
                                    {
                                        //set UPDATED_FLAG of the table in Hist_Track_Table
                                        //so whenever History Tracking Executables runs , changetable get reconfigured 
                                        ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackTableFlag(iTableId));
                                    }
                                    //insert into sync table
                                    InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                }
                                break;
                            case "DROP":
                                if (sRestQuery.Contains("CONSTRAINT "))
                                {
                                    //insert into sync table
                                    InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                                }
                                else
                                {
                                    regex = new Regex(@"COLUMN[\s]*(?<COLNAME>[a-zA-z0-9_]*)[\s]*", RegexOptions.IgnoreCase);
                                    match = regex.Match(sRestQuery);
                                    if (match.Success)
                                    {
                                        sColName = match.Groups["COLNAME"].Value.Trim();
                                        //Delete record from Hist_Track_Dictionary table
                                        iRecordAffected = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.DeleteHistTrackDictionaryLine(sColName, iTableId));
                                        if (iRecordAffected > 0 && IsTrackingEnabledClmn(sColName, iTableId))
                                        {
                                            //Delete entry of column from Hist_Track_Columns table
                                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.DeleteHisttrackClmnLine(sColName, iTableId));
                                            //set UPDATED_FLAG of the table in Hist_Track_Table table
                                            //so whenever History Tracking Executables runs , changetable get reconfigured
                                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackTableFlag(iTableId));
                                        }

                                    }
                                }
                                break;

                        }
                    }

                }

                //parsing sp_rename statement
                regex = new Regex(@"SP_RENAME[\s]+['](?<TABLENAME>[a-zA-Z0-9_]+)[\.]" +
                                  @"(?<FROMCOLNAME>[a-zA-Z0-9_]+)['][\s]*[,][\s]*['](?<TOCOLNAME>[a-zA-Z0-9_]+)[']", RegexOptions.IgnoreCase);
                match = regex.Match(sSQL);
                if (match.Success)
                {
                    sTableName = match.Groups["TABLENAME"].Value;
                    iTableId = GetHistTrackTableID(sTableName);
                    if (iTableId > 0)
                    {
                        sColName = match.Groups["FROMCOLNAME"].Value;
                        string sToColName = match.Groups["TOCOLNAME"].Value;
                        //update existing record in Hist_Track_Dictionary table
                        iRecordAffected = ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackDictionary(sColName, sToColName, iTableId));
                        if (iRecordAffected > 0 && IsTrackingEnabledClmn(sToColName, iTableId))
                        {
                            //set UPDATED_FLAG of the table in Hist_Track_Dictionary table
                            //so whenever History Tracking Executables runs , changetable get reconfigured
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.UpdateHistTrackTableFlag(iTableId));
                        }
                    }

                    //insert into sync table
                    InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                }

                //parsing DROP INDEX statement
                regex = new Regex(@"DROP[\s]+INDEX[\s]+[a-zA-Z0-9_]+[\s]+ON[\s]+(?<TABLENAME>[a-zA-Z0-9_]+)", RegexOptions.IgnoreCase);
                match = regex.Match(sSQL);
                if (match.Success)
                {
                    sTableName = match.Groups["TABLENAME"].Value;
                    iTableId = GetHistTrackTableID(sTableName);
                    if (iTableId > 0)
                    {
                        //insert into sync table
                        InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                    }
                }

                //parsing CREATE UNIQUE INDEX statement
                regex = new Regex(@"CREATE[\s]+UNIQUE[\s]+INDEX[\s]+[a-zA-Z0-9_]+[\s]+ON[\s]+(?<TABLENAME>[a-zA-Z0-9_]+)", RegexOptions.IgnoreCase);
                match = regex.Match(sSQL);
                if (match.Success)
                {
                    sTableName = match.Groups["TABLENAME"].Value;
                    iTableId = GetHistTrackTableID(sTableName);
                    if (iTableId > 0)
                    {
                        //insert into sync table
                        InsertHistTrackSync(sTableName, sSQL, type, oDBCName, iLineCount);
                    }
                }
            }

        }

        /// <summary>
        /// This function fetch metadata of column 
        /// by parsing the rest part of the query
        /// </summary>
        /// <param name="sRquery">rest part of the query</param>
        /// <param name="strRegExpr">regular expression</param>
        /// <param name="sColName">Column Name</param>
        /// <param name="sDataType">Data type of Column</param>
        /// <param name="iSize">size</param>
        /// <param name="iPrecision">Precesion</param>
        /// <param name="iScale">Scale</param>
        private static void GetMetaDataOfColumn(string sRquery, string strRegExpr, ref string sColName, ref string sDataType, ref int iSize, ref int? iPrecision, ref int? iScale)
        {

            string sSize = string.Empty;
            iSize = 0;
            iPrecision = null;
            iScale = null;
            Regex regex = new Regex(strRegExpr, RegexOptions.IgnoreCase);
            Match match = regex.Match(sRquery);
            if (match.Success)
            {
                sColName = match.Groups["COLNAME"].Value.Trim();
                sDataType = match.Groups["DATATYPE"].Value.Trim();
                sSize = match.Groups["SIZE"].Value.Trim();

                //removing the ( ) from size
                sSize = sSize.TrimStart('(').TrimEnd(')');

                if (!string.IsNullOrEmpty(sSize))
                {
                    //if datatype is VARCHAR OR VARCHAR2
                    if (sDataType.IndexOf("VARCHAR") >= 0)
                    {
                        iSize = Convert.ToInt32(sSize);
                    }
                    //In case of NUMBER like NUMBER(5,2)or NUMBER(10)
                    else
                    {

                        if (sSize.IndexOf(',') > 0)
                        {
                            regex = new Regex(@"^(?<PRECISION>[\d]*)[\s]*[,][\s]*(?<SCALE>[\d]*)", RegexOptions.IgnoreCase);
                            match = regex.Match(sSize);
                            iPrecision = Convert.ToInt32(match.Groups["PRECISION"].Value.Trim());
                            iScale = Convert.ToInt32(match.Groups["SCALE"].Value.Trim());
                        }
                        else
                        {
                            iPrecision = Convert.ToInt32(sSize);
                            iScale = 0;
                        }
                    }

                }
            }
        }

        /// <summary>
        /// This function will add new record in HIST_TRACK_DICTIONARY 
        /// table
        /// </summary>
        /// <param name="sColName">Column Name</param>
        /// <param name="sDataType">Data type</param>
        /// <param name="iTableId">Table id</param>
        /// <param name="iSize">Size</param>
        /// <param name="iPrecision">Precision</param>
        /// <param name="iScale">Scale</param>
        /// <returns>if record added reurns 1 else 0 </returns>
        private static int AddHistTrackDictionaryLine(string sColName, string sDataType, int iTableId, int iSize, int? iPrecision, int? iScale, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int iRowCnt = 0;
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            StringBuilder sbSQL = new StringBuilder();
            Dictionary<string, object> dictFields = new Dictionary<string, object>();

            //test for whether a row already exists for specified criteria 

            sbSQL.Append("SELECT COLUMN_ID FROM HIST_TRACK_DICTIONARY ");
            sbSQL.AppendFormat(" WHERE TABLE_ID ={0} AND COLUMN_NAME ='{1}'", iTableId, sColName);
            try
            {
                try
                {
                    iRowCnt = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sbSQL.ToString()));
                }
                catch (Exception exc)
                {
                    iRowCnt = 0;
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + exc.Message);

                }

                if (iRowCnt != 0)//row exists return value
                {
                    return iRowCnt;
                }


                if (iDBMake == RiskmasterDBTypes.DBMS_IS_ORACLE)
                    dictFields.Add("COLUMN_ID", "HIST_TRACK_DICTIONARY_SEQ.NEXTVAL");
                dictFields.Add("TABLE_ID", iTableId);
                dictFields.Add("COLUMN_NAME", sColName);
                dictFields.Add("DATATYPE", sDataType);
                dictFields.Add("USER_PROMPT", sColName);
                dictFields.Add("COLUMN_SIZE", iSize);
                if (iPrecision != null)
                    dictFields.Add("NUMERIC_PRECISION", iPrecision);
                if (iScale != null)
                    dictFields.Add("NUMERIC_SCALE", iScale);


                strSQLquery = RISKMASTERScripts.InsertNewRow("HIST_TRACK_DICTIONARY", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

                if (String.IsNullOrEmpty(strSQLquery))
                {
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.AddHistTrackDictionaryLine] " + strErrDesc + " The statement has been terminated.");
                }
                else
                {
                    ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
                }

                return 1;
            }
            catch (Exception ex)
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.ProcessPseudoStatement]" + ex.Message);

                return 0;
            }
        }

        /// <summary>
        /// Get table id from HIST_TRACK_TABLE
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <returns>Table Id</returns>
        private static int GetHistTrackTableID(string sTableName)
        {
            return ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, RISKMASTERScripts.GetHistTrackTableID(sTableName));
        }

        /// <summary>
        /// Check whether tracking is enabled 
        /// on the column or not
        /// </summary>
        /// <param name="sColname">Column name</param>
        /// <param name="iTableId">Table Id</param>
        /// <returns>True/False</returns>
        private static bool IsTrackingEnabledClmn(string sColname, int iTableId)
        {
            int iRowCount = 0;
            StringBuilder sbSql = new StringBuilder();
            sbSql.Append("SELECT HC.COLUMN_ID FROM HIST_TRACK_COLUMNS HC INNER JOIN HIST_TRACK_DICTIONARY HD ");
            sbSql.Append(" ON HC.COLUMN_ID = HD.COLUMN_ID WHERE ");
            sbSql.AppendFormat(" HD.TABLE_ID ={0} AND HD.COLUMN_NAME ='{1}' ", iTableId, sColname);

            iRowCount = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sbSql.ToString()));
            if (iRowCount > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// This function insert record into 
        /// HIST_TRACK_SYNC table
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <param name="sSql">sql statement</param>
        /// <returns></returns>
        private static int InsertHistTrackSync(string sTableName, string sSql, DbUpgradeType type, string oDBCName, int iLineCount)
        {
            int iRowId = 0;
            string strSQLquery = String.Empty;
            string strErrDesc = String.Empty;
            Dictionary<string, object> dictFields = new Dictionary<string, object>();

            iRowId = GetMaxRecordID("HIST_TRACK_SYNC", "ROW_ID");


            dictFields.Add("ROW_ID", iRowId);
            dictFields.Add("TABLE_NAME", sTableName);
            dictFields.Add("SQL_STMNT", sSql);


            strSQLquery = RISKMASTERScripts.InsertNewRow("HIST_TRACK_SYNC", dictFields, ref strErrDesc, DisplayDBUpgrade.g_sConnectString);

            if (String.IsNullOrEmpty(strSQLquery))
            {
                DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), "--- Error Msg: " + iLineCount + " - [UpdateFunctions.InsertHistTrackSync] " + strErrDesc + " The statement has been terminated.");
            }
            else
            {
                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, strSQLquery);
            }

            return iRowId;
        }

        /// <summary>
        /// This function will execute each sql statement in HIST_TRACK_SYNC
        /// table on History tracking database.
        /// </summary>
        /// <param name="strDBConnString">connction string of history tracking db</param>
        /// <param name="bIsSilent">mode</param>
        public static void ExecuteHistTrackSyncSQL(string strDBConnString, bool bIsSilent)
        {
            int iSqlCount = -1;
            int iProgressCount = 0;
            int iRowId = 0;
            int iHistTrackDbId = 0;
            string sTableName = string.Empty;
            string sNewTableName = string.Empty;
            string sSQL = String.Empty;
            string sPattern = string.Empty;
            string sReplacement = string.Empty;
            bool bFound = false;
            Regex regex = null;
            Match match = null;
            iHistTrackDbId = GetDatabaseID();
            sSQL = "SELECT COUNT(*) FROM HIST_TRACK_SYNC";
            iSqlCount = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);

            if (!bIsSilent)
            {
                //set status bar maximum on process form
                frmWizard.SetCurrentProgressBarProperties(iSqlCount);
            }
            sSQL = "SELECT ROW_ID,TABLE_NAME,SQL_STMNT FROM HIST_TRACK_SYNC";
            using (DbReader objReader = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
            {
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        bFound = false;
                        iProgressCount++;
                        iRowId = objReader.GetInt32("ROW_ID");
                        sTableName = objReader.GetString("TABLE_NAME").ToUpper();
                        sSQL = objReader.GetString("SQL_STMNT").ToUpper();
                        sNewTableName = sTableName + "_HIST_" + iHistTrackDbId.ToString();


                        //alter statement
                        if (!bFound)
                        {
                            sPattern = @"ALTER[\s]+TABLE[\s]+(?<TABLENAME>[A-Za-z0-9_]*)[\s]+(?<OPERATION>[A-Za-z0-9_]*)[\s]*(?<RESTPART>.*)";
                            sReplacement = @"ALTER TABLE " + sNewTableName + @" ${OPERATION}  ${RESTPART}";
                            regex = new Regex(sPattern, RegexOptions.IgnoreCase);
                            match = regex.Match(sSQL);
                            if (match.Success)
                            {
                                bFound = true;
                                sSQL = Regex.Replace(sSQL, sPattern, sReplacement);

                            }
                        }

                        if (!bFound)
                        {
                            sPattern = @"SP_RENAME[\s]+['](?<TABLENAME>[a-zA-Z0-9_]+)[\.](?<FROMCOLNAME>[a-zA-Z0-9_]+)['][\s]*[,][\s]*['](?<TOCOLNAME>[a-zA-Z0-9_]+)[']";
                            sReplacement = @"SP_RENAME '" + sNewTableName + @".${FROMCOLNAME}', '${TOCOLNAME}'";
                            regex = new Regex(sPattern, RegexOptions.IgnoreCase);
                            match = regex.Match(sSQL);
                            if (match.Success)
                            {
                                bFound = true;
                                sSQL = Regex.Replace(sSQL, sPattern, sReplacement);

                            }
                        }

                        if (!bFound)
                        {
                            sPattern = @"CREATE[\s]+UNIQUE[\s]+INDEX[\s]+(?<INDEXNAME>[a-zA-Z0-9_]+)[\s]+ON[\s]+(?<TABLENAME>[a-zA-Z0-9_]+)(?<RESTPART>.*)";
                            sReplacement = @"CREATE UNIQUE INDEX ${INDEXNAME} ON " + sNewTableName + @"${RESTPART}";
                            regex = new Regex(sPattern, RegexOptions.IgnoreCase);
                            match = regex.Match(sSQL);
                            if (match.Success)
                            {
                                bFound = true;
                                sSQL = Regex.Replace(sSQL, sPattern, sReplacement);

                            }
                        }

                        if (!bFound)
                        {
                            sPattern = @"DROP[\s]+INDEX[\s]+(?<INDEXNAME>[a-zA-Z0-9_]+)[\s]+ON[\s]+(?<TABLENAME>[a-zA-Z0-9_]+)";
                            sReplacement = @"DROP INDEX  ${INDEXNAME} ON " + sNewTableName;
                            regex = new Regex(sPattern, RegexOptions.IgnoreCase);
                            match = regex.Match(sSQL);
                            if (match.Success)
                            {
                                bFound = true;
                                sSQL = Regex.Replace(sSQL, sPattern, sReplacement);

                            }
                        }

                        if (!bIsSilent)
                        {
                            frmWizard.UpdateExecutingText(sSQL);
                        }
                        try
                        {
                            // run sql query on History Tracking database and delete record from HIST_TRACK_SYNC table 
                            ADONetDbAccess.ExecuteNonQuery(strDBConnString, sSQL);
                            sSQL = string.Format("DELETE FROM HIST_TRACK_SYNC WHERE ROW_ID = {0}", iRowId);
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);

                        }
                        catch (Exception ex)
                        {
                            sSQL = string.Format("DELETE FROM HIST_TRACK_SYNC WHERE ROW_ID = {0}", iRowId);
                            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                            DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(DbUpgradeType.Default, ""), ex.Message);
                        }
                        if (!bIsSilent)
                        {
                            frmWizard.UpdateCurrentProgressBar(iProgressCount);
                        }
                    }//end while
                }
            }//end using
        }

        private static bool ValidateDataType(string sSql)
        {
            bool bValidDataType = true; ;
            string[] sArrDataType = new string[] { " VARCHAR(MAX)", " CLOB", " TEXT", " BFILE", " BLOB", " LONG", " NCLOB", " ROWID", " UROWID" };
            for (int iCounter = 0; iCounter < sArrDataType.Length; iCounter++)
            {
                if (sSql.Contains(sArrDataType[iCounter]))
                {
                    bValidDataType = false;
                    break;

                }
            }

            return bValidDataType;
        }
        /// <summary>
        /// This function wil retrieve database id.
        /// </summary>
        /// <returns></returns>
        private static int GetDatabaseID()
        {
            string sDbName = string.Empty;
            string sSql = string.Empty;
            int iDbId = 0;
            int iPos1;
            int iPos2;
            DbConnection objDbConn = null;
            try
            {

                objDbConn = DbFactory.GetDbConnection(DisplayDBUpgrade.g_sConnectString);
                objDbConn.Open();
                if ((objDbConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                {
                    sSql = "SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='" + objDbConn.Database + "'";
                    iDbId = objDbConn.ExecuteInt(sSql);

                }
                else
                {
                    iPos1 = DisplayDBUpgrade.g_sConnectString.IndexOf("UID=");
                    iPos2 = DisplayDBUpgrade.g_sConnectString.IndexOf("PWD=");
                    sDbName = DisplayDBUpgrade.g_sConnectString.Substring(iPos1 + 4, iPos2 - iPos1 - 5);
                    sSql = "SELECT USER_ID FROM USER_USERS WHERE USERNAME='" + sDbName.Trim().ToUpper() + "'";
                    iDbId = objDbConn.ExecuteInt(sSql);
                }

                objDbConn.Close();
                return iDbId;
            }
            finally
            {
                if (objDbConn != null)
                    objDbConn.Close();
            }


        }
        private static bool InsertAggregateLimitforGroup(int lCodeID, string sTempdate, string sUser, DbUpgradeType type, string oDBCName)
        {
            int iLimitID = 0;
            int iHistLimitID = 0;
            string sSQL = string.Empty;
            sSQL = string.Format("SELECT CLAIM_X_POL_DED_AGG_LIMIT_ID FROM CLAIM_X_POL_DED_AGG_LIMIT WHERE COV_GROUP_CODE = {0} ", lCodeID);
            iLimitID = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
            if (iLimitID <= 0)
            {
                iLimitID = DisplayDBUpgrade.GetNextUID("CLAIM_X_POL_DED_AGG_LIMIT");
                if (iLimitID <= 0)
                {
                    string strMessage = "-Error: Unable to assign next ID for CLAIM_X_POL_DED_AGG_LIMIT table";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                    return false;
                }
                //insert the values into the codes text table
                sSQL = string.Format("INSERT INTO CLAIM_X_POL_DED_AGG_LIMIT (CLAIM_X_POL_DED_AGG_LIMIT_ID, COV_GROUP_CODE,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,ADDED_BY_USER,UPDATED_BY_USER) VALUES ({0},{1},'{2}','{2}','{3}','{3}')", iLimitID, lCodeID, sTempdate, sUser);

                ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
                iHistLimitID = DisplayDBUpgrade.GetNextUID("CLAIM_X_POL_DED_AGG_LIMIT_HIST");
                if (iHistLimitID <= 0)
                {
                    string strMessage = "-Error: Unable to assign next ID for CLAIM_X_POL_DED_AGG_LIMIT_HIST table";
                    DisplayDBUpgrade.LogErrors(DisplayDBUpgrade.GetLogFilePath(type, oDBCName), strMessage);
                    return false;
                }
                sSQL = string.Format("INSERT INTO CLAIM_X_POL_DED_AGG_LIMIT_HIST (DED_AGG_LIMIT_HIST_ID,CLAIM_X_POL_DED_AGG_LIMIT_ID, COV_GROUP_CODE,DATE_AGG_LIMIT_CHGD,AGG_LIMIT_CHGD_BY) VALUES ({0},{1},{2},'{3}','{4}')", iHistLimitID, iLimitID, lCodeID, sTempdate, sUser);
                ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL);
                //stamp codes for recache
                UpdateGlossaryTimeStamp("CLAIM_X_POL_DED_AGG_LIMIT_HIST");


            }

            return true;


        }
        private static bool InsertCodeDescription(int lCodeId, int iLNSCode, string sShortCode, string sDescription)
        {
            int iCount = 0;

            string sSQL = string.Empty;
            sSQL = String.Format("SELECT COUNT(*) FROM COVERAGE_GROUP_TEXT WHERE COVERAGE_GROUP_ID = {0} AND LANGUAGE_CODE = {1} ", lCodeId, iLNSCode);
            iCount = Convert.ToInt32(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_sConnectString, sSQL));
            if (iCount <= 0)
            {
                sSQL = string.Format("INSERT INTO COVERAGE_GROUP_TEXT VALUES({0},'{1}',{2},'{3}')", lCodeId, iLNSCode, sShortCode, sDescription);

                ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
                //stamp codes for recache
                UpdateGlossaryTimeStamp("COVERAGE_GROUP_TEXT");


            }
            return true;
        }


        //asharma326 JIRA# 6422 Starts 
        /// <summary>
        /// Add HTML Text default settings if setting not avail in DB.
        /// </summary>
        internal static void UpdateSessionCustomizeTable()
        {
            string s_Content = string.Empty, s_InsertContent = string.Empty;
            XmlDocument xdoc = new XmlDocument();
            try
            {
                xdoc.LoadXml(Convert.ToString(ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_SessionConnectString, @"SELECT CONTENT FROM CUSTOMIZE WHERE FILENAME = 'customize_settings'")));
                if (xdoc.SelectSingleNode("//customize_settings/RMAdminSettings/TextAreaSize/HtmlText") == null)
                {
                    var node = xdoc.SelectSingleNode("//customize_settings/RMAdminSettings/TextAreaSize");
                    XmlDocumentFragment xmlDocFrag = xdoc.CreateDocumentFragment();
                    xmlDocFrag.InnerXml = "<HtmlText><Width default=\"30\">30</Width><Height default=\"5\">5</Height></HtmlText>";
                    node.AppendChild(xmlDocFrag);
                    s_InsertContent = xdoc.InnerXml.ToString();
                    ADONetDbAccess.ExecuteString(DisplayDBUpgrade.g_SessionConnectString, @"UPDATE CUSTOMIZE SET CONTENT = '" + s_InsertContent + "'  WHERE FILENAME = 'customize_settings'");
                }
            }
            catch
            {
                //no need to catch internal error.
            }
        }
        //asharma326 JIRA# 6422 Ends


        /// <summary>
        /// Adds the state of the user grid.
        /// </summary>
        /// <param name="iDSNId">The i DSN identifier.</param>
        /// <param name="iUserId">The i user identifier.</param>
        /// <param name="sGridId">The s grid identifier.</param>
        /// <param name="sGridState">State of the s grid.</param>
        /// <param name="db">The database.</param>
        /// <returns></returns>
        private static int AddUserGridState(int iDSNId, int iUserId, string sGridId, string sGridState, int db, string gridType = "UXNONCRUDGRID")
        {
            sGridState = sGridState.Replace("replacecomma", ",");
            string sSQL = "SELECT ROW_ID FROM USER_GRID_STATE WHERE USERID = 0 AND DSNID = 0 AND GRIDID ='" + sGridId + "'";
            int iResId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL);
            if (iResId != 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                dbWriter.Tables.Add("USER_GRID_STATE");
                dbWriter.Where.Add((String.Format("ROW_ID={0}", iResId)));
                dbWriter.Fields.Add("DSNID", iDSNId);
                dbWriter.Fields.Add("USERID", iUserId);
                dbWriter.Fields.Add("GRIDID", sGridId);
                dbWriter.Fields.Add("GRID_STATE", sGridState);
                dbWriter.Fields.Add("TYPE", gridType);
                iResId = dbWriter.Execute();
                return iResId;
            }
            else
            {
                if (db == RiskmasterDBTypes.DBMS_IS_SQLSRVR)
                {
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("USER_GRID_STATE");
                    dbWriter.Fields.Add("DSNID", iDSNId);
                    dbWriter.Fields.Add("USERID", iUserId);
                    dbWriter.Fields.Add("GRIDID", sGridId);
                    dbWriter.Fields.Add("GRID_STATE", sGridState);
                    dbWriter.Fields.Add("TYPE", gridType);
                    iResId = dbWriter.Execute();
                }
                else if (db == RiskmasterDBTypes.DBMS_IS_ORACLE)
                {
                    int iNextId = ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, "SELECT SEQ_GRID_ROWID.NEXTVAL FROM DUAL");
                    DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_ViewConnectString);
                    dbWriter.Tables.Add("USER_GRID_STATE");
                    dbWriter.Fields.Add("ROW_ID", iNextId);
                    dbWriter.Fields.Add("DSNID", iDSNId);
                    dbWriter.Fields.Add("USERID", iUserId);
                    dbWriter.Fields.Add("GRIDID", sGridId);
                    dbWriter.Fields.Add("GRID_STATE", sGridState);
                    dbWriter.Fields.Add("TYPE", gridType);
                    iResId = dbWriter.Execute();
                }
            }
            return iResId;
        }
        /// <summary>
        /// This function wil merge base and custom xml
        /// added by swati agarwal 11/18/2013
        /// </summary>
        /// <returns></returns>

        static void MergeXmls(XmlNode xNodeBase, XmlNode xNodeCustom, XmlDocument xBaseDoc)
        {
            XmlNode xBase = null;
            //XmlNode xNewCustomChild = null;
            string sPath = string.Empty;
            bool bNewBaseNodeFound = false;

            if (xNodeCustom.HasChildNodes)
            {
                foreach (XmlNode xNodeCustomChild in xNodeCustom.ChildNodes)
                {
                    if (xNodeCustomChild.NodeType == XmlNodeType.Comment)
                    {
                        continue;
                    }
                    else if (xNodeCustomChild.Attributes["name"] != null)
                    {
                        xBase = xNodeBase.SelectSingleNode("./" + xNodeCustomChild.Name + "[@name='" + xNodeCustomChild.Attributes["name"].Value + "']");
                    }
                    else if (xNodeCustomChild.Attributes["type"] != null)
                    {
                        xBase = xNodeBase.SelectSingleNode("./" + xNodeCustomChild.Name + "[@type='" + xNodeCustomChild.Attributes["type"].Value + "']");
                    }
                    else
                    {
                        xBase = xNodeBase.SelectSingleNode("./" + xNodeCustomChild.Name);
                        if (xBase != null)
                        {
                            sPath = "./" + xNodeCustomChild.Name + "/";
                            if (xNodeCustomChild.HasChildNodes)
                            {
                                foreach (XmlNode xNewCustomChild in xNodeCustomChild.ChildNodes)
                                {
                                    if (xNewCustomChild.NodeType == XmlNodeType.Comment)
                                    {
                                        continue;
                                    }
                                    else if (xNewCustomChild.Attributes["name"] != null)
                                    {
                                        xBase = xNodeBase.SelectSingleNode(sPath + xNewCustomChild.Name + "[@name='" + xNewCustomChild.Attributes["name"].Value + "']");
                                    }
                                    else if (xNewCustomChild.Attributes["type"] != null)
                                    {
                                        xBase = xNodeBase.SelectSingleNode(sPath + xNewCustomChild.Name + "[@type='" + xNewCustomChild.Attributes["type"].Value + "']");
                                    }
                                    else
                                    {
                                        xBase = null;
                                    }

                                    if (xBase != null)
                                    {
                                        bNewBaseNodeFound = true;
                                        break;
                                    }
                                }

                                if (!bNewBaseNodeFound)
                                {
                                    xBase = xNodeBase.SelectSingleNode("./" + xNodeCustomChild.Name);
                                }
                            }
                        }
                    }

                    if (xBase != null)
                    {
                        if (bNewBaseNodeFound)
                        {
                            MergeXmls(xBase.ParentNode, xNodeCustomChild, xBaseDoc);
                            bNewBaseNodeFound = false;
                        }
                        else
                        {
                            MergeXmls(xBase, xNodeCustomChild, xBaseDoc);
                        }
                    }
                    else
                    {
                        //Add custom Node as child node of base node
                        AddNode(xNodeBase, xNodeCustomChild, xBaseDoc);
                    }
                }
            }

            //Merge Attributes of current node
            foreach (XmlAttribute xAttr in xNodeCustom.Attributes)
            {
                ((XmlElement)xNodeBase).SetAttribute(xAttr.Name, xAttr.Value);
            }
        }

        private static void AddNode(XmlNode xParentNode, XmlNode xchildNode, XmlDocument xBaseDoc)
        {
            XmlNode xNewNode = xBaseDoc.CreateNode(XmlNodeType.Element, xchildNode.Name, string.Empty);
            xNewNode.InnerXml = xchildNode.InnerXml;
            foreach (XmlAttribute xAttr in xchildNode.Attributes)
            {
                ((XmlElement)xNewNode).SetAttribute(xAttr.Name, xAttr.Value);
            }
            xParentNode.AppendChild(xNewNode);
        }
        //change end here by swati

        #region PVUpgrade

        /// <summary>
        /// Converts Legacy PowerViews to RMX compatibility
        /// </summary>
        public void ConvertLegacyPV(bool bSilent, DbUpgradeType type, bool _isSilent, KeyValuePair<string, int> kvp)
        {
            string sSQL = string.Empty;
            string uxSQL = string.Empty;

            DbReader oReader = null;
            int iViewID = 0;
            string sViewName = string.Empty;
            string sViewHome = string.Empty;
            string sViewDesc = string.Empty;
            string sPageMenu = string.Empty;
            string sMapFile = string.Empty;
            string sListFile = string.Empty;
            string sIgnoreChangeFile = string.Empty;
            DataSet oDSBaseView = null;
            DbTransaction oTransaction = null;
            DbCommand oCommand = null;
            DbConnection oConnection = null;
            XmlDocument oFormListDoc = null;
            XmlDocument oControlMapDoc = null;
            bool isRMXViewUpgrade = true;
            string sControlType = string.Empty;

            TextWriterTraceListener oTraceListener = null;
            TraceSwitch oTraceSwitch = null;

            PowerView oPView = null;
            ArrayList oPViewList = null;

            DataSet ds = null;
            PVFormEdit objPVFormEdit = null;
            string sFormName = string.Empty;
            XmlDocument xdocInput = new XmlDocument();
            XmlDocument xdocOutput = new XmlDocument();
            bool bTransactionCommitted = false;

            ArrayList alIgnoreFormNames = new ArrayList();
            Hashtable htChangeFormNames = new Hashtable();
            ArrayList alPickBaseFormNames = new ArrayList();
            ArrayList alNewFDMFormNames = new ArrayList();//Added by Shivendu for MITS 17587
            try
            {
                string sLogFile = String.Format("{0}PvUpgrade({1}).log", AppDomain.CurrentDomain.BaseDirectory, kvp.Key);
                string sErrorLogFile = String.Format("{0}PvUpgrade({1})_Error.log", AppDomain.CurrentDomain.BaseDirectory, kvp.Key);
                oTraceListener = new TextWriterTraceListener(sLogFile);
                //Check for the mapping files
                string sPath = AppDomain.CurrentDomain.BaseDirectory;
                sMapFile = String.Format(@"{0}\Mapping.xml", AppDomain.CurrentDomain.BaseDirectory);
                sListFile = String.Format(@"{0}\formlist.xml", AppDomain.CurrentDomain.BaseDirectory);
                sIgnoreChangeFile = String.Format(@"{0}\Ignore_Change.xml", AppDomain.CurrentDomain.BaseDirectory);
                if (!File.Exists(sMapFile) || !File.Exists(sListFile))
                {
                    throw new Exception("Mapping.xml or formlist.xml file missing");
                }

                Trace.Listeners.Add(oTraceListener);
                Trace.AutoFlush = true;
                oTraceSwitch = new TraceSwitch("mySwitch", "Entire application");
                StringBuilder strSQL = new StringBuilder();
                Dictionary<string, string> dictParams = new Dictionary<string, string>();
                strSQL.Append("SELECT * FROM NET_VIEW_FORMS WHERE VIEW_ID = 0  AND DATA_SOURCE_ID = ~DSN_ID~ AND FORM_NAME NOT LIKE 'admintracking|%'");
                dictParams.Add("DSN_ID", kvp.Value.ToString());

                oDSBaseView = DbFactory.ExecuteDataSet(DisplayDBUpgrade.g_ViewConnectString, strSQL.ToString(), dictParams, frmWizard.iClientId);
                oFormListDoc = GetFormList(sListFile, kvp.Key, string.Empty, string.Empty);
                oControlMapDoc = new XmlDocument();
                oControlMapDoc.Load(sMapFile);
                oPViewList = new ArrayList();
                sSQL = string.Format("SELECT * FROM NET_VIEWS WHERE VIEW_ID > 0 AND DATA_SOURCE_ID = {0} ORDER BY VIEW_NAME", kvp.Value);

                oReader = DbFactory.GetDbReader(DisplayDBUpgrade.g_ViewConnectString, sSQL);
                while (oReader.Read())
                {
                    try
                    {
                        sViewName = oReader.GetString("VIEW_NAME");
                        sViewHome = oReader.GetString("HOME_PAGE");
                        sViewDesc = oReader.GetString("VIEW_DESC");
                        sPageMenu = oReader.GetString("PAGE_MENU");
                        iViewID = oReader.GetInt32("VIEW_ID");
                        oPView = new PowerView(oTraceListener, oTraceSwitch);
                        oPView.Initialization(iViewID, sViewName, kvp.Key, string.Empty, string.Empty,
                            DisplayDBUpgrade.g_sConnectString, oFormListDoc, oControlMapDoc, oDSBaseView,
                            sViewHome, sViewDesc, sPageMenu);
                        oPViewList.Add(oPView);
                    }
                    catch (Exception ex)
                    {
                        DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                    }

                }
                oReader.Close();
                if (!isRMXViewUpgrade && oPViewList.Count == 0)
                {
                    MessageBox.Show("No RmNet Powerviews found for upgrade.");
                    return;
                }


                if (!_isSilent)
                {
                    frmWizard.SetOverallProgressBarProperties(0, DbUpgradeType.RMViews);
                    frmWizard.SetCurrentProgressBarProperties(0, DbUpgradeType.RMViews);
                    frmWizard.UpdateCurrentProgressBar(0, DbUpgradeType.RMViews);
                    frmWizard.UpdateOverallProgressBar(0, DbUpgradeType.RMViews);
                    frmWizard.SetOverallProgressBarProperties(oPViewList.Count, DbUpgradeType.RMOshaMigration);
                }


                for (int i = 0; i < oPViewList.Count; i++)
                {
                    oPView = (PowerView)oPViewList[i];
                    try
                    {
                        if (!_isSilent)
                        {
                            UpdateStatus(String.Format(kvp.Key + "(DSN) -- Updating view: {0}", oPView.ViewName), type);
                            frmWizard.SetCurrentProgressBarProperties(2, type);
                        }

                        oPView.IsRMNetView = !isRMXViewUpgrade;
                        oPView.GetExistingFormXMLs(kvp.Value.ToString());

                        oPView.DSNID = kvp.Value;

                        if (!_isSilent)
                            frmWizard.UpdateCurrentProgressBar(1, type);

                        if ((isRMXViewUpgrade && (!oPView.IsRMNetView)) || ((!isRMXViewUpgrade) && oPView.IsRMNetView))
                        {
                            oPView.UpgradeView(isRMXViewUpgrade);
                        }

                    }

                    catch (Exception ex)
                    {
                        DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(oPView.ViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                    }

                    if (!_isSilent)
                    {
                        frmWizard.UpdateCurrentProgressBar(2, type);
                        frmWizard.UpdateOverallProgressBar(i + 1, DbUpgradeType.RMOshaMigration);
                    }
                }

                oConnection = DbFactory.GetDbConnection(DisplayDBUpgrade.g_ViewConnectString);
                oConnection.Open();

                if (!isRMXViewUpgrade && oPView.IsRMNetView)
                {
                    oCommand = oConnection.CreateCommand();
                    oTransaction = oConnection.BeginTransaction();
                    oCommand.Transaction = oTransaction;
                }

                if (!_isSilent)
                {
                    frmWizard.SetOverallProgressBarProperties(0, DbUpgradeType.RMViews);
                    frmWizard.SetCurrentProgressBarProperties(0, DbUpgradeType.RMViews);
                    frmWizard.UpdateCurrentProgressBar(0, DbUpgradeType.RMViews);
                    frmWizard.UpdateOverallProgressBar(0, DbUpgradeType.RMViews);
                    frmWizard.SetOverallProgressBarProperties(oPViewList.Count, DbUpgradeType.RMOshaMigration);
                }

                for (int i = 0; i < oPViewList.Count; i++)
                {

                    oPView = (PowerView)oPViewList[i];
                    try
                    {
                        if (!_isSilent)
                        {
                            UpdateStatus(kvp.Key + "(DSN) -- Updating database for view: " + oPView.ViewName, type);
                            frmWizard.SetCurrentProgressBarProperties(2, type);
                        }

                        if (!_isSilent)
                            frmWizard.UpdateCurrentProgressBar(1, type);

                        oPView.DSNID = kvp.Value;
                        if (isRMXViewUpgrade && !oPView.IsRMNetView)
                        {

                            oPView.SaveUpgradedView();
                        }
                        else if (!isRMXViewUpgrade && oPView.IsRMNetView)
                        {

                            oPView.SaveUpgradedView(oCommand);
                        }
                    }
                    catch (Exception ex)
                    {
                        DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(oPView.ViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                    }
                    if (!_isSilent)
                    {
                        frmWizard.UpdateCurrentProgressBar(2, type);
                        frmWizard.UpdateOverallProgressBar(i + 1, DbUpgradeType.RMOshaMigration);
                    }

                }

                if (!isRMXViewUpgrade)
                {
                    strSQL.Remove(0, strSQL.Length);
                    strSQL.Append("SELECT FORM_NAME,VIEW_XML, NET_VIEW_FORMS.VIEW_ID VIEW_ID, VIEW_NAME FROM NET_VIEW_FORMS ");
                    strSQL.Append(" LEFT OUTER JOIN NET_VIEWS ON NET_VIEW_FORMS.VIEW_ID=NET_VIEWS.VIEW_ID ");
                    strSQL.Append(" WHERE UPPER(FORM_NAME) NOT LIKE '%LIST.XML' AND UPPER(FORM_NAME) NOT LIKE '%.XSL' AND");
                    strSQL.Append(" UPPER(FORM_NAME) NOT LIKE '%.SCC' AND NET_VIEW_FORMS.DATA_SOURCE_ID ='" + kvp.Value.ToString() + "' AND NET_VIEWS.VIEW_ID != 0");
                    ds = DbFactory.GetDataSet(DisplayDBUpgrade.g_ViewConnectString, strSQL.ToString(), frmWizard.iClientId);
                    objPVFormEdit = new Riskmaster.Application.RMUtilities.PVFormEdit(string.Empty, string.Empty, kvp.Key, kvp.Value.ToString(), DisplayDBUpgrade.g_sConnectString, frmWizard.iClientId);

                    GetIgnoreChangeFormNames(sIgnoreChangeFile, ref alIgnoreFormNames, ref htChangeFormNames);

                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        int iRecordCount = 0;
                        if (!_isSilent)
                        {
                            frmWizard.SetOverallProgressBarProperties(0, DbUpgradeType.RMViews);
                            frmWizard.SetCurrentProgressBarProperties(0, DbUpgradeType.RMViews);
                            frmWizard.UpdateCurrentProgressBar(0, DbUpgradeType.RMViews);
                            frmWizard.UpdateOverallProgressBar(0, DbUpgradeType.RMViews);
                            frmWizard.SetOverallProgressBarProperties(ds.Tables[0].Rows.Count, DbUpgradeType.RMOshaMigration);
                        }
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            if (!_isSilent)
                            {
                                UpdateStatus(kvp.Key + "(DSN) -- Updating database for view: " + sViewName, type);
                                frmWizard.SetCurrentProgressBarProperties(2, type);
                            }


                            sFormName = row["FORM_NAME"].ToString();
                            sViewName = row["VIEW_NAME"].ToString();
                            try
                            {
                                if (alIgnoreFormNames.Contains(sFormName))
                                {
                                    continue;
                                }

                                if (!_isSilent)
                                    frmWizard.UpdateCurrentProgressBar(1, type);

                                if (htChangeFormNames.ContainsKey(sFormName))
                                {
                                    sSQL = "UPDATE NET_VIEW_FORMS SET FORM_NAME = '" + htChangeFormNames[sFormName] + "' WHERE DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = " + Convert.ToInt32(row["VIEW_ID"]) + " AND FORM_NAME = '" + sFormName + "'";

                                    oCommand = oConnection.CreateCommand();
                                    oCommand.CommandText = sSQL;
                                    oCommand.ExecuteNonQuery();

                                    sFormName = htChangeFormNames[sFormName].ToString();
                                }
                                xdocInput.LoadXml(GetTemplate(sFormName, Convert.ToInt32(row["VIEW_ID"])));

                                xdocOutput = objPVFormEdit.Get(xdocInput);

                                CreateSaveXmlIn(ref xdocOutput, kvp);
                            }
                            catch (Exception ex)
                            {
                                DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                            }
                            if (!_isSilent)
                            {
                                frmWizard.UpdateCurrentProgressBar(2, type);
                                frmWizard.UpdateOverallProgressBar(iRecordCount++, DbUpgradeType.RMOshaMigration);
                            }
                        }
                    }


                }

                string sUpgradeFrom = string.Empty;
                GetPickBaseFormNames(sIgnoreChangeFile, ref alPickBaseFormNames, ref sUpgradeFrom);
                string sBaseXml = string.Empty;
                string uxBaseXml = string.Empty;
                XmlDocument objBaseXml = new XmlDocument();
                XmlDocument objUXBaseXml = default(XmlDocument);
                string sViewId = string.Empty;
                string sPickBaseFormNames = string.Empty;
                foreach (FormBase.FormNames objPickBaseFormNames in alPickBaseFormNames)
                {
                    if (sUpgradeFrom == R4_RELEASE || (sUpgradeFrom == R5PS2_RELEASE && !objPickBaseFormNames.PowerViewAvailable))
                    {
                        sPickBaseFormNames = objPickBaseFormNames.FormName;
                        sSQL = "SELECT VIEW_XML, UX_VIEW_XML FROM NET_VIEW_FORMS WHERE FORM_NAME = '" + sPickBaseFormNames + "' AND DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = 0";
                        try
                        {
                            using (DbReader reader = DbFactory.ExecuteReader(DisplayDBUpgrade.g_ViewConnectString, sSQL))
                            {
                                if (reader.Read())
                                {
                                    sBaseXml = reader.GetString("VIEW_XML");
                                    uxBaseXml = reader.GetString("UX_VIEW_XML");
                                }
                            }

                            if (string.IsNullOrEmpty(sBaseXml))
                            {
                                continue;
                            }

                            objBaseXml.LoadXml(sBaseXml);
                            dictParams = new Dictionary<string, string>();//amitosh
                            dictParams.Add("XML", objBaseXml.OuterXml);

                            if (!string.IsNullOrEmpty(uxBaseXml))
                            {
                                objUXBaseXml = new XmlDocument();
                                objUXBaseXml.LoadXml(uxBaseXml);
                                objUXBaseXml = PVFormEdit.UpdateColRowSpan<XmlDocument>(objUXBaseXml);
                                dictParams.Add("UX_VIEW_XML", objUXBaseXml.OuterXml);
                            }

                            sSQL = "SELECT NET_VIEW_FORMS.VIEW_ID VIEW_ID, NET_VIEWS.VIEW_NAME VIEW_NAME FROM NET_VIEW_FORMS INNER JOIN NET_VIEWS ON NET_VIEW_FORMS.VIEW_ID = NET_VIEWS.VIEW_ID AND NET_VIEW_FORMS.DATA_SOURCE_ID = NET_VIEWS.DATA_SOURCE_ID WHERE FORM_NAME = '" + sPickBaseFormNames + "' AND NET_VIEWS.DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND NET_VIEWS.VIEW_ID != 0";
                            ds = DbFactory.GetDataSet(DisplayDBUpgrade.g_ViewConnectString, sSQL, frmWizard.iClientId);

                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow row in ds.Tables[0].Rows)
                                {
                                    sViewId = row["VIEW_ID"].ToString();
                                    sViewName = row["VIEW_NAME"].ToString();
                                    try
                                    {
                                        ((XmlElement)objBaseXml.SelectSingleNode("//form")).SetAttribute("viewid", sViewId);

                                        if (!object.ReferenceEquals(objUXBaseXml, null))
                                        {
                                            ((XmlElement)objUXBaseXml.SelectSingleNode("//form")).SetAttribute("viewid", sViewId);
                                        }

                                        sSQL = "UPDATE NET_VIEW_FORMS SET VIEW_XML = ~XML~" + (objUXBaseXml != null ? ", UX_VIEW_XML = ~UX_VIEW_XML~" : string.Empty) +
                                          " WHERE DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = " + sViewId + " AND FORM_NAME = '" + sPickBaseFormNames + "'";

                                        ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sSQL, dictParams);

                                    }
                                    catch (Exception ex)
                                    {
                                        DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                                    }
                                }
                            }
                            else
                            {

                                sSQL = "SELECT distinct(VIEW_ID) FROM NET_VIEWS WHERE DATA_SOURCE_ID = " + kvp.Value.ToString();
                                oReader = DbFactory.GetDbReader(DisplayDBUpgrade.g_ViewConnectString, sSQL);

                                while (oReader.Read())
                                {
                                    ((XmlElement)objBaseXml.SelectSingleNode("//form")).SetAttribute("viewid", oReader.GetInt32("VIEW_ID").ToString());

                                    sSQL = "INSERT INTO  NET_VIEW_FORMS (DATA_SOURCE_ID,VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,VIEW_XML) values ( " +
                                      kvp.Value.ToString() + "," + oReader.GetInt32("VIEW_ID") + ",'" + sPickBaseFormNames + "',1,'" + objPickBaseFormNames.Caption + "',~XML~)";

                                    ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sSQL, dictParams);

                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sPickBaseFormNames, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                        }
                    }
                }

                GetNewFDMFormNames(sIgnoreChangeFile, ref alNewFDMFormNames, ref sUpgradeFrom);
                sBaseXml = string.Empty;
                sViewId = string.Empty;
                string sNewFDMFormNames;
                int countFundsRow = 0;
                string sCaption = string.Empty;
                foreach (FormBase.FormNames objNewFDMFormNames in alNewFDMFormNames)
                {
                    if (sUpgradeFrom == "R4" || (sUpgradeFrom == "R5PS2" && !objNewFDMFormNames.PowerViewAvailable))
                    {
                        sNewFDMFormNames = objNewFDMFormNames.FormName;
                        sSQL = "SELECT VIEW_XML,CAPTION FROM NET_VIEW_FORMS WHERE FORM_NAME = '" + sNewFDMFormNames + "' AND DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = 0";

                        try
                        {
                            ds = DbFactory.GetDataSet(DisplayDBUpgrade.g_ViewConnectString, sSQL, kvp.Value);
                            if (ds.Tables[0].Rows.Count == 0)
                            {
                                continue;
                            }

                            sBaseXml = ds.Tables[0].Rows[0]["VIEW_XML"].ToString();
                            sCaption = ds.Tables[0].Rows[0]["CAPTION"].ToString();
                            objBaseXml.LoadXml(sBaseXml);

                            sSQL = "SELECT DISTINCT NET_VIEW_FORMS.VIEW_ID VIEW_ID, NET_VIEWS.VIEW_NAME VIEW_NAME FROM NET_VIEW_FORMS INNER JOIN NET_VIEWS ON NET_VIEW_FORMS.VIEW_ID = NET_VIEWS.VIEW_ID AND NET_VIEW_FORMS.DATA_SOURCE_ID = NET_VIEWS.DATA_SOURCE_ID WHERE FORM_NAME = '" + sNewFDMFormNames + "' AND NET_VIEWS.DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND NET_VIEWS.VIEW_ID != 0";
                            ds = DbFactory.GetDataSet(DisplayDBUpgrade.g_ViewConnectString, sSQL, kvp.Value);
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                sViewId = row["VIEW_ID"].ToString();
                                sViewName = row["VIEW_NAME"].ToString();
                                try
                                {
                                    ((XmlElement)objBaseXml.SelectSingleNode("//form")).SetAttribute("viewid", sViewId);

                                    sSQL = "SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE FORM_NAME = '" + sNewFDMFormNames + "' AND DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = " + sViewId;
                                    countFundsRow = Convert.ToInt32(DbFactory.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sSQL));
                                    dictParams = new Dictionary<string, string>();
                                    dictParams.Add("XML", objBaseXml.OuterXml);

                                    if (countFundsRow != 0)
                                    {
                                        sSQL = "UPDATE NET_VIEW_FORMS SET VIEW_XML = ~XML~" +
                                          " WHERE DATA_SOURCE_ID = " + kvp.Value.ToString() + " AND VIEW_ID = " + sViewId + " AND FORM_NAME = '" + sNewFDMFormNames + "'";
                                    }
                                    else
                                    {
                                        sSQL = String.Format("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,VIEW_XML,PAGE_NAME,LAST_UPDATED,DATA_SOURCE_ID,CAPTION) VALUES ({0},'{1}',1,~XML~,'{2}','{3:yyyyMMddHHmmss}','{4}','{5}')", sViewId, sNewFDMFormNames, sNewFDMFormNames.Replace("xml", "aspx"), System.DateTime.Now, kvp.Value.ToString(), sCaption);
                                    }

                                    ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sSQL, dictParams);
                                    countFundsRow = 0;
                                }
                                catch (Exception ex)
                                {
                                    DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sViewName, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sNewFDMFormNames, 0, ex.Message, ex.StackTrace, "VIEW"), type);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (oCommand != null && !bTransactionCommitted)
                    if (oCommand.Transaction != null)
                    {
                        oCommand.Transaction.Rollback();
                    }

                oTraceListener.WriteLine(String.Format("{0}. {1}", ex.Message, ex.StackTrace));

            }
            finally
            {
                if (oReader != null)
                    oReader.Close();

                if (oConnection != null)
                    oConnection.Close();

                if (oTraceListener != null)
                    oTraceListener.Close();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sListFile"></param>
        /// <param name="DisplayDBUpgrade.sSelectedDSNName"></param>
        /// <param name="sUser"></param>
        /// <param name="string.Empty"></param>
        /// <returns></returns>
        private XmlDocument GetFormList(string sListFile, string sDSNName, string sUser, string sPassWord)
        {
            XmlDocument objXMLDocFormList = new XmlDocument();
            XmlElement objSelectElement = null;
            XmlElement objRowText = null;
            DataModelFactory objDmf = null;
            ADMTableList objAdmLst = null;
            ArrayList arrAdm = null;
            string[] retItem = new string[3];
            string sErrorLogFile = String.Format("{0}PvUpgrade({1})_Error.log", AppDomain.CurrentDomain.BaseDirectory, sDSNName);
            objXMLDocFormList.Load(sListFile);
            objSelectElement = (XmlElement)objXMLDocFormList.SelectSingleNode("//forms");
            objDmf = DataModelFactory.CreateDataModelFactory(DisplayDBUpgrade.g_sConnectString, frmWizard.iClientId);
            objAdmLst = (ADMTableList)objDmf.GetDataModelObject("ADMTableList", false);
            arrAdm = objAdmLst.TableUserNames();

            foreach (string[] arrItem in arrAdm)
            {
                try
                {
                    objRowText = objXMLDocFormList.CreateElement("form");
                    objRowText.SetAttribute("name", arrItem[1]);
                    objRowText.SetAttribute("file", "admintracking" + "%" + arrItem[0] + ".xml");
                    objRowText.SetAttribute("toplevel", "1");
                    objSelectElement.AppendChild((XmlNode)objRowText);
                }
                catch (Exception)
                {
                }
            }

            return objXMLDocFormList;
        }

        /// <summary>
        /// Update the status
        /// </summary>
        /// <param name="sViewName"></param>
        /// <param name="sFormName"></param>
        private void UpdateStatus(string sViewName, string sFormName, DbUpgradeType type, KeyValuePair<string, int> kvp)
        {
            frmWizard.UpdateScriptName(kvp.Key + "(DSN) -- " + String.Format("Converting: {0} -- {1}", sViewName, sFormName), type);
        }

        /// <summary>
        /// Update the status
        /// </summary>
        /// <param name="strLabelText">string containing the label text</param>
        private void UpdateStatus(string strLabelText, DbUpgradeType type)
        {
            UpdateStatus(strLabelText, true, type);
        }

        /// <summary>
        /// Update the status
        /// </summary>
        /// <param name="strLabelText">string containing the label text</param>
        /// <param name="blnUpdateProgressBar">boolean indicating whether or not to update the progress bar</param>
        private void UpdateStatus(string strLabelText, bool blnUpdateProgressBar, DbUpgradeType type)
        {
            frmWizard.UpdateScriptName(strLabelText, type);
        } 

        /// <summary>
        /// ExecutePVUpgrade
        /// </summary>
        /// <param name="m_RMXPageConnectionString"></param>
        /// <param name="strSQLStatement"></param>
        /// <param name="dictParams"></param>
        /// <returns></returns>
        private static int ExecutePVUpgrade(string m_RMXPageConnectionString, string strSQLStatement, Dictionary<string, string> dictParams)
        {
            int iUpdate = 0;

            iUpdate = DbFactory.ExecuteNonQuery(m_RMXPageConnectionString, strSQLStatement, dictParams);
            return iUpdate;
        }

        /// <summary>
        /// Function added by Shivendu for MITS 17587
        /// </summary>
        /// <param name="p_sIgnoreChangeFile"></param>
        /// <param name="p_alPickBaseForms"></param>
        private void GetNewFDMFormNames(string p_sIgnoreChangeFile, ref ArrayList p_alNewFDMForms, ref string p_sUpgradeFrom)
        {
            RetrieveFormName("/Ignore_Change/NewFDMForm/formname", p_sIgnoreChangeFile, ref p_alNewFDMForms, ref p_sUpgradeFrom);
        }

        private void RetrieveFormName(string p_sPath, string p_sIgnoreChangeFile, ref ArrayList p_alForms, ref string p_sUpgradeFrom)
        {
            XmlDocument objIgnoreChange = new XmlDocument();
            XmlNodeList objList = null;
            XmlNode objUpgradeFrom = null;
            objIgnoreChange.Load(p_sIgnoreChangeFile);
            objList = objIgnoreChange.SelectNodes(p_sPath);
            FormBase.FormNames objFormName;
            foreach (XmlNode objPickBase in objList)//amitosh
            {
                if (objPickBase.Attributes["oldname"] != null)
                {
                    if (objPickBase.Attributes["powerviewavailable"] != null && objPickBase.Attributes["powerviewavailable"].Value.ToUpper() == "TRUE")
                        objFormName = new FormBase.FormNames(objPickBase.InnerText, true, objPickBase.Attributes["oldname"].Value.ToUpper(), objPickBase.Attributes["caption"].Value.ToUpper());
                    else
                        objFormName = new FormBase.FormNames(objPickBase.InnerText, false, objPickBase.Attributes["oldname"].Value.ToUpper(), objPickBase.Attributes["caption"].Value.ToUpper());
                }
                else
                {
                    if (objPickBase.Attributes["powerviewavailable"] != null && objPickBase.Attributes["powerviewavailable"].Value.ToUpper() == "TRUE")
                        objFormName = new FormBase.FormNames(objPickBase.InnerText, true);
                    else
                        objFormName = new FormBase.FormNames(objPickBase.InnerText, false);
                }

                if (objPickBase.Attributes["caption"] != null)
                {
                    if (objPickBase.Attributes["caption"] != null && !string.IsNullOrWhiteSpace(objPickBase.Attributes["caption"].Value))
                        objFormName.Caption = objPickBase.Attributes["caption"].Value;
                }

                p_alForms.Add(objFormName);
            }

            objUpgradeFrom = objIgnoreChange.SelectSingleNode("/Ignore_Change/UpgradeFrom");
            if (objUpgradeFrom != null)
            {
                p_sUpgradeFrom = objUpgradeFrom.InnerText;
            }
        }

        private void GetPickBaseFormNames(string p_sIgnoreChangeFile, ref ArrayList p_alPickBaseForms, ref string p_sUpgradeFrom)
        {
            RetrieveFormName("/Ignore_Change/PickFromBase/formname", p_sIgnoreChangeFile, ref p_alPickBaseForms, ref p_sUpgradeFrom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_xdocOutput"></param>
        private void CreateSaveXmlIn(ref XmlDocument p_xdocOutput, KeyValuePair<string, int> kvp)
        {
            XslCompiledTransform XctModify;
            PVFormEdit objPVFormEdit = null;
            XmlDocument objSaveXmlIn = new XmlDocument();
            XslCompiledTransform xsl = new XslCompiledTransform();
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            XctModify = new XslCompiledTransform();
            string sPath = string.Empty;
            FileInfo Fi;

            try
            {
                sPath = Path.Combine(Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath), "Modify.xslt");
                Fi = new FileInfo(sPath);

                if (!Fi.Exists)
                {
                    sPath = RMConfigurator.AppFilesPath;
                    sPath = Path.Combine(Path.GetDirectoryName(sPath), @"wcfservice\bin\Modify.xslt");
                    Fi = new FileInfo(sPath);
                    if (!Fi.Exists)
                    {
                        throw new Exception();
                    }
                }

                XctModify = new XslCompiledTransform();
                XctModify.Load(sPath);
            }
            catch (Exception)
            {
                MessageBox.Show("file 'Modify.xslt' not found. Please make sure the BasePath entry is updated in App.config file");
                System.Windows.Forms.Application.Exit();
            }
            finally
            {
                Fi = null;
            }

            XctModify.Transform(p_xdocOutput, xslArg, sw);
            objSaveXmlIn.LoadXml(sw.ToString());
            objPVFormEdit = new Riskmaster.Application.RMUtilities.PVFormEdit(string.Empty, string.Empty, kvp.Key, kvp.Value.ToString(), DisplayDBUpgrade.g_sConnectString, frmWizard.iClientId);
            objPVFormEdit.Save(objSaveXmlIn);
        }

        /// <summary>
        /// GetTemplate
        /// </summary>
        /// <param name="sFormName"></param>
        /// <param name="iViewId"></param>
        /// <returns></returns>
        private string GetTemplate(string sFormName, int iViewId)
        {
            StringBuilder sXmlIn = new StringBuilder();
            XDocument xDoc = new XDocument(new XElement("form",
                new XElement("group",
                    new XElement("sysrequired"),
                    new XElement("CommandButtons"),
                    new XElement("FormFields"),
                    new XElement("FormList"),
                    new XElement("ButtonList"),
                    new XElement("ToolBarButtons"),
                    new XElement("ToolBarList"),
                    new XElement("PVFormEdit",
                        new XElement("FormName", sFormName),
                        new XElement("Reset", 0),
                        new XElement("Fields"),
                        new XElement("Captions"),
                        new XElement("Helps"),
                        new XElement("ReadOnly"),
                        new XElement("Buttons"),
                        new XElement("ButtonCaptions"),
                        new XElement("Toolbar"),
                        new XElement("ToolbarCaptions")
                    ),
                    new XElement("PVList",
                        new XElement("RowId", iViewId.ToString())),
                    new XElement("OnlyTopDownLayout", "False"),
                    new XElement("ReadOnlyForm", "False"),
                    new XElement("IsTopDownLayout", "False"),
                    new XElement("IgnoreScripting", "True")
                )
            ));

            //return the XDocument as a string
            return xDoc.ToString();
        }

        private void GetIgnoreChangeFormNames(string p_sIgnoreChangeFile, ref ArrayList p_alIgnoreForms, ref Hashtable p_htChangeForms)
        {
            XmlDocument objIgnoreChange = new XmlDocument();
            XmlNodeList objIgnoreList = null;
            XmlNodeList objChangeList = null;
            objIgnoreChange.Load(p_sIgnoreChangeFile);
            objIgnoreList = objIgnoreChange.SelectNodes("/Ignore_Change/Ignore/formname");
            foreach (XmlNode objIgnore in objIgnoreList)
            {
                p_alIgnoreForms.Add(objIgnore.InnerText);
            }

            objChangeList = objIgnoreChange.SelectNodes("/Ignore_Change/Change/formname");
            foreach (XmlNode objChange in objChangeList)
            {
                p_htChangeForms.Add(objChange.InnerText, objChange.Attributes["changedName"].Value);
            }
        }

        /// <summary>
        /// Converts older versions of RMX PowerViews to their
        /// ASP.Net equivalents required for RISKMASTER X R5
        /// </summary>
        /// <param name="strPVFormName"></param>
        /// <returns>boolean indicating whether or not the upgrade 
        /// process was successful</returns>
        public bool ConvertPVtoAspx(string strPVFormName, bool bSilent, DbUpgradeType type, bool _isSilent, KeyValuePair<string, int> kvp)
        {
            XmlDocument xdoc = new XmlDocument();
            XmlDocument xdocAdmin = new XmlDocument();
            XmlDocument xUxViewdocAdmin = new XmlDocument();
            XmlDocument xdocJuris = new XmlDocument();
            StringBuilder convertedAspx;
            int iUpdate = 0;
            int iAdminTableRows = 0;
            StringBuilder sbSql = new StringBuilder();
            StringBuilder sbSelectSql = new StringBuilder();
            StringBuilder sbAdminTablesCount = new StringBuilder();
            string sSQLAdminTablesList = string.Empty;
            ArrayList retAdminTables = new ArrayList();
            bool bSuccess = false;
            string sPageName = string.Empty;
            string sFormName = string.Empty;
            string sViewName = string.Empty;
            XmlDocument objJuris = null;
            StringBuilder sResponse = new StringBuilder();
            PowerViewMode CurrentMode = PowerViewMode.ALL;
            UpgradeSection CurrentSection;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            const string BASE_VIEWS = "0";
            const string CUSTOM_VIEWS = "-1"; //Rsolanki2: Custom Views would have the viweId as -1 
            PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(frmWizard.iClientId);
            bool bIsReadonly = false;
            bool bIsTopdown = false;
            string viewId = string.Empty;
            string sErrorLogFile = String.Format("{0}PvUpgrade({1})_Error.log", AppDomain.CurrentDomain.BaseDirectory, kvp.Key);
            try
            {
                CurrentSection = UpgradeSection.ALL;
                using (DataSet dstViews = DbFactory.GetDataSet(DisplayDBUpgrade.g_ViewConnectString, GetViews(strPVFormName, CurrentSection, kvp), frmWizard.iClientId))
                {
                    int intViewCount = GetViewCount(strPVFormName, CurrentSection, kvp);
                    if (!_isSilent)
                    {
                        frmWizard.SetOverallProgressBarProperties(0, DbUpgradeType.RMOshaMigration);
                        frmWizard.SetCurrentProgressBarProperties(0, DbUpgradeType.RMOshaMigration);
                        frmWizard.UpdateCurrentProgressBar(0, DbUpgradeType.RMOshaMigration);
                        frmWizard.UpdateOverallProgressBar(0, DbUpgradeType.RMOshaMigration);
                        frmWizard.SetOverallProgressBarProperties(dstViews.Tables[0].Rows.Count, DbUpgradeType.RMOshaMigration);
                    }

                    if (intViewCount == 0)
                    {
                        throw new ApplicationException("There are currently no PowerViews available to convert.");
                    }
                    int iOverall = 0;
                    using (DataTableReader drView = dstViews.Tables[0].CreateDataReader())
                    {
                        while (drView.Read())
                        {
                            if (!_isSilent)
                                frmWizard.SetCurrentProgressBarProperties(2, type);

                            //Clear the contents of the StringBuilder
                            sbSql.Length = 0;

                            // Perform the increment on the ProgressBar.
                            sViewName = IsBaseView(drView["VIEW_NAME"].ToString());
                            sFormName = drView["FORM_NAME"].ToString();
                            try
                            {
                                string strViewXML = drView["VIEW_XML"].ToString();
                                string strViewID = drView["VIEW_ID"].ToString();
                                viewId = drView["VIEW_ID"].ToString();
                                string strUXViewXML = drView["UX_VIEW_XML"].ToString();

                                if (!_isSilent)
                                    UpdateStatus(sViewName, sFormName, type, kvp);

                                xdoc.LoadXml(strViewXML);

                                if (strViewID == BASE_VIEWS || strViewID == CUSTOM_VIEWS)
                                {
                                    // akaushik5 Changed for MITS 30290 Starts
                                    //if (sFormName.IndexOf("admintracking") < 0 && sFormName.IndexOf("claimwc.xml") < 0)
                                    if (sFormName.IndexOf("admintracking") < 0 && sFormName.IndexOf("claimwc.xml") < 0 && sFormName.IndexOf("claimwcd.xml") < 0)
                                    // akaushik5 Changed for MITS 30290 Ends
                                    {
                                        PowerViewUpgrade.UpgradeSupplementalFields(DisplayDBUpgrade.g_sConnectString, xdoc, null, CurrentMode, "", CurrentSection, frmWizard.iClientId);
                                    }
                                    // akaushik5 Changed for MITS 30290 Starts
                                    //else if (sFormName.IndexOf("claimwc.xml") > -1)
                                    else if (sFormName.IndexOf("claimwc.xml") > -1 || sFormName.IndexOf("claimwcd.xml") > -1)
                                    // akaushik5 Changed for MITS 30290 Ends
                                    {
                                        objJuris = new XmlDocument();
                                        PowerViewUpgrade.UpgradeSupplementalFields(DisplayDBUpgrade.g_sConnectString, xdoc, objJuris, CurrentMode, "", CurrentSection, frmWizard.iClientId);
                                    }
                                    //if condition added to generate the aspx of admintracking tables
                                    else if (sFormName.IndexOf("admintracking.xml") > -1)
                                    {
                                        retAdminTables = PowerViewUpgrade.GetAdminTables(DisplayDBUpgrade.g_sConnectString, frmWizard.iClientId);
                                        XslCompiledTransform XctModify = new XslCompiledTransform();
                                        XctModify.Load(typeof(xmlTransform));
                                        //   xUXViewdoc.LoadXml(strUXViewXML);
                                        foreach (string[] arrItem in retAdminTables)
                                        {
                                            string strAdminFormName = arrItem[0];

                                            //Display the currently updating Admin table name
                                            if (!_isSilent)
                                                UpdateStatus(sViewName, string.Format("{0}|{1}", sFormName, strAdminFormName), type, kvp);

                                            xdocAdmin.LoadXml(xdoc.OuterXml);
                                            xUxViewdocAdmin.LoadXml(strUXViewXML);
                                            //Clear the contents of the StringBuilder
                                            sbSql.Length = 0;

                                            sbAdminTablesCount.Length = 0;

                                            ((XmlElement)xdocAdmin.GetElementsByTagName("form")[0]).SetAttribute("supp", arrItem[0].ToString());
                                            ((XmlNode)xdocAdmin.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = String.Format("admintracking|{0}", strAdminFormName);

                                            //Upgrade the supplemental fields for Admin Tracking tables
                                            PowerViewUpgrade.UpgradeSupplementalFields(DisplayDBUpgrade.g_sConnectString, xdocAdmin, null, CurrentMode, "", CurrentSection, frmWizard.iClientId);

                                            bIsReadonly = IsReadonlyForm(xdocAdmin);
                                            bIsTopdown = IsTopdownForm(xdocAdmin);

                                            ((XmlElement)xUxViewdocAdmin.GetElementsByTagName("form")[0]).SetAttribute("supp", arrItem[0].ToString());
                                            ((XmlNode)xUxViewdocAdmin.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = String.Format("admintracking|{0}", strAdminFormName);

                                            //Upgrade the supplemental fields for Admin Tracking tables
                                            PowerViewUpgrade.UpgradeSupplementalFields(DisplayDBUpgrade.g_sConnectString, xUxViewdocAdmin, null, CurrentMode, "", CurrentSection, frmWizard.iClientId);

                                            bIsReadonly = IsReadonlyForm(xUxViewdocAdmin);
                                            bIsTopdown = IsTopdownForm(xUxViewdocAdmin);

                                            pvUpgrade.UpgradeXmlToAspx(bIsReadonly, bIsTopdown, xdocAdmin, sFormName.Insert(sFormName.IndexOf('.'), strAdminFormName), out convertedAspx);

                                            bool blnParsed = false;

                                            iAdminTableRows = GetFormCount(string.Format("admintracking|{0}.xml", strAdminFormName), out blnParsed, kvp);
                                            XsltArgumentList xslArg = new XsltArgumentList();
                                            StringWriter sw = new StringWriter();
                                            XctModify.Transform(xUxViewdocAdmin, xslArg, sw);
                                            XmlDocument objUpdXml = new XmlDocument();
                                            objUpdXml.LoadXml(sw.ToString());
                                            objUpdXml = PVFormEdit.UpdateColRowSpan<XmlDocument>(objUpdXml);
                                            if (blnParsed && iAdminTableRows <= 0)
                                            {
                                                dictParams.Clear();
                                                dictParams.Add("XML", xdocAdmin.OuterXml);
                                                dictParams.Add("ASPX", convertedAspx.ToString());
                                                dictParams.Add("UXVIEWXML", objUpdXml.OuterXml);
                                                sSQLAdminTablesList = String.Format("INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,VIEW_XML,PAGE_CONTENT,PAGE_NAME,LAST_UPDATED,DATA_SOURCE_ID,UX_VIEW_XML) VALUES (0,'admintracking|{0}.xml',1,'{1}',~XML~,~ASPX~,'admintracking{0}.aspx','{2:yyyyMMddHHmmss}','{3}',~UXVIEWXML~)", strAdminFormName, arrItem[1], System.DateTime.Now, kvp.Value);

                                                iUpdate = DbFactory.ExecuteNonQuery(DisplayDBUpgrade.g_ViewConnectString, sSQLAdminTablesList, dictParams);
                                            }
                                            else
                                            {

                                                sPageName = sFormName.Replace("xml", "aspx");
                                                sbSql.AppendFormat(String.Format("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '{0:yyyyMMddHHmmss}',PAGE_NAME = 'admintracking{1}.aspx', UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = 'admintracking|{1}.xml' AND VIEW_ID = {2} AND DATA_SOURCE_ID ='{3}'", System.DateTime.Now, strAdminFormName, strViewID, kvp.Value));

                                                dictParams.Clear();
                                                dictParams.Add("XML", xdocAdmin.OuterXml);
                                                dictParams.Add("ASPX", convertedAspx.ToString());
                                                dictParams.Add("UXVIEWXML", objUpdXml.OuterXml);
                                                iUpdate = ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sbSql.ToString(), dictParams);

                                            }
                                        }
                                        continue;
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else
                                {
                                    if (sFormName.IndexOf("admintracking") > -1)
                                    {
                                        xUxViewdocAdmin.LoadXml(strUXViewXML);
                                        XmlElement element = xUxViewdocAdmin.SelectSingleNode("//form") as XmlElement;
                                        bool updateUxView = !(!object.ReferenceEquals(element, null) && element.HasAttribute("modifiedinux") && element.GetAttribute("modifiedinux").Equals("true", StringComparison.InvariantCultureIgnoreCase));

                                        if (updateUxView)
                                        {
                                            XslCompiledTransform XctModify = new XslCompiledTransform();
                                            XctModify.Load(typeof(xmlTransform));

                                            string stempXML = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, "SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE DATA_SOURCE_ID=" + kvp.Value + " AND VIEW_ID=0 AND FORM_NAME='" + sFormName + "'"));
                                            sbSql.AppendFormat(String.Format("UPDATE NET_VIEW_FORMS SET LAST_UPDATED = '{0:yyyyMMddHHmmss}', UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '{1}' AND VIEW_ID = {2} AND DATA_SOURCE_ID ='{3}'", System.DateTime.Now, sFormName, strViewID, kvp.Value));

                                            dictParams.Clear();
                                            dictParams.Add("UXVIEWXML", stempXML);
                                            iUpdate = ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sbSql.ToString(), dictParams);
                                        }

                                    }
                                }
                                if (!_isSilent)
                                    frmWizard.UpdateCurrentProgressBar(1, type);

                                if (strViewID != BASE_VIEWS && strViewID != CUSTOM_VIEWS && sFormName.ToLower().IndexOf("split.xml") > -1)
                                {
                                    AddNewReserveTypeControl(ref xdoc);
                                    //Mona:MITS 22993: Supp fields do not line-up correctly in PowerView for Fund_trans_split 
                                    ChangeClassOfSuppControl(ref xdoc, "popuprow");
                                }
                                bIsReadonly = IsReadonlyForm(xdoc);
                                bIsTopdown = IsTopdownForm(xdoc);
                                pvUpgrade.UpgradeXmlToAspx(bIsReadonly, bIsTopdown, xdoc, sFormName, out convertedAspx);
                                sPageName = sFormName.Replace("xml", "aspx").Replace("|", "");
                                sbSql.Clear();
                                sbSql.Append(String.Format("UPDATE NET_VIEW_FORMS SET PAGE_CONTENT = ~ASPX~,PAGE_NAME = '{0}',LAST_UPDATED = '{1:yyyyMMddHHmmss}' WHERE FORM_NAME = '{2}' AND VIEW_ID = {3} AND DATA_SOURCE_ID ='{4}'", sPageName, System.DateTime.Now, sFormName, strViewID, kvp.Value));
                                dictParams.Clear();
                                dictParams.Add("ASPX", convertedAspx.ToString());
                                iUpdate = ExecutePVUpgrade(DisplayDBUpgrade.g_ViewConnectString, sbSql.ToString(), dictParams);
                                iOverall++;
                                if (!_isSilent)
                                {
                                    frmWizard.UpdateCurrentProgressBar(2, type);
                                    frmWizard.UpdateOverallProgressBar(iOverall, DbUpgradeType.RMOshaMigration);
                                }
                            }
                            catch (Exception ex)
                            {
                                if (!_isSilent)
                                {
                                    frmWizard.UpdateCurrentProgressBar(2, type);
                                    frmWizard.UpdateOverallProgressBar(iOverall, DbUpgradeType.RMOshaMigration);
                                }
                                DisplayDBUpgrade.LogErrors(sErrorLogFile, ex.Message.ToString(), "VIEW", GetErrorDic(sFormName + viewId, 0, ex.Message, ex.StackTrace.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0], "VIEW"), type);
                            }
                        }//while 
                    } // using DataTableReader

                    bSuccess = true;
                } // using DataSet
            }//try
            catch (Exception ex)
            {
                MessageBox.Show(String.Format("Error encountered while upgrading RMX Powerview: {0} -- {1}: {2}", sViewName, sFormName, ex.Message), RMXR5_PV_UPGRADE_CAPTION);
                throw ex;
            }

            return bSuccess;
        }

        /// <summary>
        /// Adds the control ReserveTypeCodeFt to existing power views:smishra25
        /// </summary>
        /// <param name="p_NewFormXmlDoc"></param>
        private void AddNewReserveTypeControl(ref XmlDocument p_NewFormXmlDoc)
        {
            XmlNode objNewReserveTypeCodeFt = p_NewFormXmlDoc.SelectSingleNode("//control[@name='ReserveTypeCodeFt']");
            if (objNewReserveTypeCodeFt == null)
            {
                XmlNode objSplitDetailGroup = p_NewFormXmlDoc.SelectSingleNode("//group[@name='splitdetaiilgroup']");
                if (objSplitDetailGroup != null)
                {
                    objSplitDetailGroup.InnerXml = "<displaycolumn><control name='ReserveTypeCodeFt' class='popuprow' id='ReserveTypeCodeFt' type='code' required='yes' title='Reserve Type:' codetable='RESERVE_TYPE' codeid='' ref='/option/ReserveTypeCode' /></displaycolumn>" + objSplitDetailGroup.InnerXml;
                }
            }
        }

        /// <summary>        
        /// Mona:MITS 22993: Supp fields do not line-up correctly in PowerView for Fund_trans_split 
        /// changes the class of Supplemental fields of split.xml from "half" to "popuprow"        
        /// </summary>
        /// <param name="p_XmlDoc">View Xml</param>
        /// <param name="sTargetClass">New value of Class attribute</param>
        private void ChangeClassOfSuppControl(ref XmlDocument p_XmlDoc, string sTargetClass)
        {
            XmlNodeList objSuppControls = p_XmlDoc.SelectNodes("//control[@fieldtype='supplementalfield']");
            foreach (XmlNode objSupp in objSuppControls)
            {
                objSupp.Attributes["class"].Value = sTargetClass;
            }
        }

        /// <summary>
        /// Provides the string of all Namespaces to import into the converted .aspx pages
        /// </summary>
        /// <returns>string containing the required namespaces to be imported</returns>
        private static string ImportNamespaces()
        {
            StringBuilder strImportNamespaces = new StringBuilder();

            strImportNamespaces.Append("<%@ Import Namespace=\"System.Data\" %>");
            strImportNamespaces.Append("<%@ Import Namespace=\"System.Xml\" %>");

            return strImportNamespaces.ToString();
        }

        /// <summary>
        /// Provides a string of all register directives to be included in the converted .aspx pages
        /// </summary>
        /// <returns>string containing all the required register directives to be included in the .aspx pages</returns>
        private static string RegisterDirectives()
        {
            StringBuilder strRegisterDirectives = new StringBuilder();

            strRegisterDirectives.Append("<%@ Register Assembly=\"AjaxControlToolkit\" Namespace=\"AjaxControlToolkit\" TagPrefix=\"cc1\" %>");
            strRegisterDirectives.Append("<%@ Register Src=\"~/UI/Shared/Controls/CodeLookUp.ascx\" TagName=\"CodeLookUp\" TagPrefix=\"uc\" %>");
            strRegisterDirectives.Append("<%@ Register Src=\"~/UI/Shared/Controls/UserControlDataGrid.ascx\" TagName=\"UserControlDataGrid\" TagPrefix=\"dg\" %>");
            strRegisterDirectives.Append("<%@ Register Src=\"~/UI/Shared/Controls/MultiCodeLookup.ascx\" TagName=\"MultiCode\" TagPrefix=\"uc\" %>");
            strRegisterDirectives.Append("<%@ Register Src=\"~/UI/Shared/Controls/PleaseWaitDialog.ascx\" TagName=\"PleaseWaitDialog\"   TagPrefix=\"uc\" %>");
            strRegisterDirectives.Append("<%@ Register Assembly=\"MultiCurrencyCustomControl\" Namespace=\"MultiCurrencyCustomControl\"  TagPrefix=\"mc\" %>");//Deb

            return strRegisterDirectives.ToString();
        } // method: RegisterDirectives

        /// <summary>
        /// Check if the the form is a readonly form
        /// </summary>
        /// <param name="oXmlDoc"></param>
        /// <returns></returns>
        private bool IsReadonlyForm(XmlDocument oXmlDoc)
        {
            bool bReadonly = false;
            XmlNode oNode = oXmlDoc.SelectSingleNode("//form");
            if (oNode != null)
            {
                XmlAttribute oAttrReadonly = oNode.Attributes["readonly"];
                if (oAttrReadonly != null)
                {
                    if (oAttrReadonly.Value != "0" && oAttrReadonly.Value != "false")
                        bReadonly = true;
                }
            }

            return bReadonly;
        }

        /// <summary>
        /// Check the form is a topdown latout
        /// </summary>
        /// <param name="oXmlDoc"></param>
        /// <returns></returns>
        private bool IsTopdownForm(XmlDocument oXmlDoc)
        {
            bool bTopdown = false;
            XmlNode oNode = oXmlDoc.SelectSingleNode("//form");
            if (oNode != null)
            {
                XmlAttribute oAttrReadonly = oNode.Attributes["LayOut"];
                if (oAttrReadonly != null)
                {
                    if (oAttrReadonly.Value != "0")
                        bTopdown = true;
                }
            }

            return bTopdown;
        }

        /// <summary>
        /// IsBaseView
        /// </summary>
        /// <param name="sViewName"></param>
        /// <returns></returns>
        private static string IsBaseView(string sViewName)
        {
            if (string.IsNullOrEmpty(sViewName))
            {
                sViewName = "Base View";
            }

            return sViewName;
        }

        /// <summary>
        /// Gets the number of Views for the specified Form Name
        /// </summary>
        /// <param name="strFormName">string indicating the name of the PowerView</param>
        /// <param name="currentSelection">Option selected</param>
        /// <returns></returns>
        private int GetViewCount(string strFormName, UpgradeSection currentSelection, KeyValuePair<string, int> kvp)
        {
            StringBuilder sbSelectSql = new StringBuilder();
            int iTotalCount = 0;
            string sErrorLogFile = String.Format("{0}PvUpgrade({1})_Error.log", AppDomain.CurrentDomain.BaseDirectory, kvp.Key);
            try
            {
                sbSelectSql.Append("SELECT COUNT(*) FROM NET_VIEW_FORMS ");
                sbSelectSql.Append(" LEFT OUTER JOIN NET_VIEWS ON NET_VIEW_FORMS.VIEW_ID=NET_VIEWS.VIEW_ID AND NET_VIEW_FORMS.DATA_SOURCE_ID=NET_VIEWS.DATA_SOURCE_ID");
                sbSelectSql.Append(String.Format(" WHERE UPPER(FORM_NAME) NOT LIKE '%LIST.XML' AND UPPER(FORM_NAME) NOT LIKE '%.XSL' AND UPPER(FORM_NAME) NOT LIKE '%.SCC' AND NET_VIEW_FORMS.DATA_SOURCE_ID ='{0}'", kvp.Value));

                if (!string.IsNullOrEmpty(strFormName))
                {
                    if (currentSelection.Equals(UpgradeSection.ONLYJURIS) && !string.IsNullOrEmpty(RMConfigurationManager.GetAppSetting("DynamicViews")) && RMConfigurationManager.GetAppSetting("DynamicViews").Contains(strFormName.Replace(".xml", string.Empty)))
                    {
                        sbSelectSql.AppendFormat(string.Format("AND UPPER(FORM_NAME) IN ('{0}','{1}')", strFormName.ToUpper(), string.Format("{0}d.xml", strFormName.Replace(".xml", string.Empty)).ToUpper()));
                    }
                    else
                    {
                        sbSelectSql.AppendFormat(string.Format("AND UPPER(FORM_NAME) IN ({0})", strFormName.ToUpper()));
                    }
                }//if

                int intRowCount = Convert.ToInt32(DbFactory.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, sbSelectSql.ToString()));

                int iJurisCount = 0;
                if (currentSelection == UpgradeSection.ALL || currentSelection == UpgradeSection.ONLYJURIS)
                {
                    sbSelectSql.Length = 0;
                    sbSelectSql.Append("SELECT COUNT(DISTINCT SUPP_TABLE_NAME) FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME LIKE 'WC%SUPP' AND SUPP_TABLE_NAME LIKE '%'");
                    iJurisCount = Convert.ToInt32(DbFactory.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sbSelectSql.ToString()));
                }

                int iAdminCount = 0;
                if (currentSelection == UpgradeSection.ALL || currentSelection == UpgradeSection.ONLYSUPP)
                {
                    if (string.IsNullOrEmpty(strFormName) || (string.Compare(strFormName, "admintracking.xml", true) == 0))
                    {
                        iAdminCount = PowerViewUpgrade.GetAdminTables(DisplayDBUpgrade.g_sConnectString, frmWizard.iClientId).Count;
                    }
                }

                iTotalCount = intRowCount + iJurisCount + iAdminCount;
            }
            catch (Exception)
            {
            }
            return iTotalCount;
        }

        /// <summary>
        /// Gets the number of Views for the specified Form Name
        /// </summary>
        /// <param name="strFormName">string indicating the name of the PowerView</param>
        /// <param name="currentSelection">The current selection.</param>
        /// <returns></returns>
        private string GetViews(string strFormName, UpgradeSection currentSelection, KeyValuePair<string, int> kvp)
        {
            StringBuilder sbSelectSql = new StringBuilder();
            sbSelectSql.Append("SELECT FORM_NAME,VIEW_XML, NET_VIEW_FORMS.VIEW_ID, VIEW_NAME,UX_VIEW_XML FROM NET_VIEW_FORMS ");
            sbSelectSql.Append(" LEFT OUTER JOIN NET_VIEWS ON NET_VIEW_FORMS.VIEW_ID=NET_VIEWS.VIEW_ID AND NET_VIEW_FORMS.DATA_SOURCE_ID=NET_VIEWS.DATA_SOURCE_ID ");
            sbSelectSql.Append(String.Format(" WHERE UPPER(FORM_NAME) NOT LIKE '%LIST.XML' AND UPPER(FORM_NAME) NOT LIKE '%.XSL' AND UPPER(FORM_NAME) NOT LIKE '%.SCC' AND NET_VIEW_FORMS.DATA_SOURCE_ID ='{0}'", kvp.Value));

            if (!string.IsNullOrEmpty(strFormName))
            {
                if (currentSelection.Equals(UpgradeSection.ONLYJURIS) && !string.IsNullOrEmpty(RMConfigurationManager.GetAppSetting("DynamicViews")) && RMConfigurationManager.GetAppSetting("DynamicViews").Contains(strFormName.Replace(".xml", string.Empty)))
                {
                    sbSelectSql.AppendFormat(string.Format("AND UPPER(FORM_NAME) IN ('{0}','{1}')", strFormName.ToUpper(), string.Format("{0}d.xml", strFormName.Replace(".xml", string.Empty)).ToUpper()));
                }
                else
                {
                    sbSelectSql.AppendFormat(string.Format("AND UPPER(FORM_NAME) IN ({0})", strFormName.ToUpper()));
                }
            }//if

            sbSelectSql.Append(" ORDER BY NET_VIEW_FORMS.VIEW_ID, FORM_NAME");
            return sbSelectSql.ToString();
        }

        /// <summary>
        /// Gets the number of forms affected by the update operation
        /// </summary>
        /// <param name="strFormName"></param>
        /// <param name="blnParsed"></param>
        /// <returns></returns>
        private int GetFormCount(string strFormName, out bool blnParsed, KeyValuePair<string, int> kvp)
        {
            int iAdminTableRows = 0;

            string strSQL = String.Format("SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME LIKE '{0}' AND DATA_SOURCE_ID = '{1}'", strFormName, kvp.Value);

            iAdminTableRows = Conversion.CastToType<int>(DbFactory.ExecuteScalar(DisplayDBUpgrade.g_ViewConnectString, strSQL).ToString(), out blnParsed);

            return iAdminTableRows;
        }

        #endregion

        private static Dictionary<string, Dictionary<string, string>> GetErrorDic(string sScriptFilename, int iLine, string sError, string sSQL, string oDBCName)
        {
            Dictionary<string, Dictionary<string, string>> errorDescDic = new Dictionary<string, Dictionary<string, string>>();
            Dictionary<string, string> TempDesc = new Dictionary<string, string>()
            {
                {"errorFileName", sScriptFilename},
                {"errorLineNumber", iLine.ToString()},
                {"errorMessage", sError},
                {"errorSQL", sSQL}
            };
            errorDescDic.Add(oDBCName, TempDesc);
            return errorDescDic;
        }

        private static bool AddCodeRelationship(string sRelTypeShortCode, string sCode1ShortCode, string sCode1TableName, string sCode2ShortCode, string sCode2TableName, int sMapping, string strDBConnString)
        {
            int sRelTypeTableId = GetTableID("CODE_REL_TYPE");
            int relTypeCode = GetCodeIDWithShort(sRelTypeShortCode, sRelTypeTableId);

            int code1TableId = GetTableID(sCode1TableName);
            int code2TableId = GetTableID(sCode2TableName);
            int code1 = GetCodeIDWithShort(sCode1ShortCode, code1TableId);
            int code2 = GetCodeIDWithShort(sCode2ShortCode, code2TableId);
            if (code1 == 0 || code2 == 0)
                return false;

            int nxtRowId = DisplayDBUpgrade.GetNextUID("CODE_X_CODE");

            string checkExistingSQL1 = String.Format("SELECT COUNT(1) FROM CODE_X_CODE WHERE CODE1 = {0} AND CODE2 = {1} AND REL_TYPE_CODE = {2}", code1, code2, relTypeCode);
            string checkExistingSQL2 = String.Format("SELECT COUNT(1) FROM CODE_X_CODE WHERE CODE2 = {0} AND CODE1 = {1} AND REL_TYPE_CODE = {2}", code1, code2, relTypeCode);

            int checkExisting1 = ADONetDbAccess.ExecuteScalar(strDBConnString, checkExistingSQL1);
            int checkExisting2 = ADONetDbAccess.ExecuteScalar(strDBConnString, checkExistingSQL2);
            if (checkExisting1 == 0 && checkExisting2 == 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(strDBConnString);
                dbWriter.Tables.Add("CODE_X_CODE");
                dbWriter.Fields.Add("ROW_ID", nxtRowId);
                dbWriter.Fields.Add("CODE1", code1);
                dbWriter.Fields.Add("CODE2", code2);
                dbWriter.Fields.Add("REL_TYPE_CODE", relTypeCode);
                dbWriter.Fields.Add("DELETED_FLAG", sMapping);
                dbWriter.Fields.Add("ADDED_BY_USER", "csc");
                dbWriter.Fields.Add("UPDATED_BY_USER", "csc");
                dbWriter.Fields.Add("DTTM_RCD_ADDED", DateTime.Now.ToString("yyyyMMddHHmmss"));
                dbWriter.Execute();
            }
            return true;
        }

        private static void AddCodeRelationship(int RelTypeCodeId, string sRelTypeShortCode, int Code1, int Code2, int sMapping)
        {
            int nxtRowId = DisplayDBUpgrade.GetNextUID("CODE_X_CODE");
            DbWriter dbWriter = DbFactory.GetDbWriter(DisplayDBUpgrade.g_sConnectString);
            dbWriter.Tables.Add("CODE_X_CODE");
            dbWriter.Fields.Add("ROW_ID", nxtRowId);
            dbWriter.Fields.Add("CODE1", Code1);
            dbWriter.Fields.Add("CODE2", Code2);
            dbWriter.Fields.Add("REL_TYPE_CODE", RelTypeCodeId);
            dbWriter.Fields.Add("DELETED_FLAG", sMapping);
            dbWriter.Fields.Add("ADDED_BY_USER", "csc");
            dbWriter.Fields.Add("UPDATED_BY_USER", "csc");
            dbWriter.Fields.Add("DTTM_RCD_ADDED", DateTime.Now.ToString("yyyyMMddHHmmss"));
            dbWriter.Execute();
        }

        private static void PIAddNewMappings(int RelTypeCodeId)
        {
            List<string> sTmpArray = new List<string>();
            string sSQL = string.Empty;
            int Code1 = default(int);
            int Code2 = default(int);
            sSQL = "SELECT * FROM CODE_X_CODE WHERE REL_TYPE_CODE=" + GetCodeIDWithShort("RCCRT", GetTableID("CODE_REL_TYPE")) + " AND DELETED_FLAG = 0";
            ADONetDbAccess.ExecuteNonQuery(DisplayDBUpgrade.g_sConnectString, sSQL);
            using (DbReader objReader = ADONetDbAccess.ExecuteReader(DisplayDBUpgrade.g_sConnectString, sSQL))
            {
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        string sRelTypeShortCode = "RCCRTN";
                        Code1 = objReader.GetInt32("CODE1");
                        Code2 = objReader.GetInt32("CODE2");
                        int sMapping = 0;
                        AddCodeRelationship(RelTypeCodeId, sRelTypeShortCode, Code1, Code2, sMapping);
                    }
                }
            }
        }
        private static bool CheckIFPINewMappingAdded(string sRelTypeShortCode)
        {
            List<string> sTmpArray = new List<string>();
            string sSC = String.Empty;
            string sDescription = String.Empty;
            int lTableID = GetTableID("CODE_REL_TYPE");
            string sSQL = "SELECT CODE_ID FROM CODES WHERE TABLE_ID = " + lTableID + " AND SHORT_CODE = '" +
                              sSQLStringLiteral(sRelTypeShortCode.Trim()) + "'";
            int lCodeID = Convert.ToInt32(ADONetDbAccess.ExecuteScalar(DisplayDBUpgrade.g_sConnectString, sSQL));
            return lCodeID > 0;
        }
    }
}
