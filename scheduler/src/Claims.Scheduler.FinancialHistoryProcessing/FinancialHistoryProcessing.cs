namespace Claims.Scheduler.FinancialHistoryProcessing
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    public class FinancialHistoryProcessing
    {
        private string m_sDataSource = string.Empty;
        private string m_sLoginName = string.Empty;
        private string m_sDbConnstring = string.Empty;
        private string sJobID = string.Empty;
        private string sMode = string.Empty;
        private string sClaimId = string.Empty;
        private DbConnection m_objDbConnection = null;
        private readonly DbConnection m_objSecDbConnection = null;
        private DbCommand m_objSecDbCommand = null;
        private DbCommand m_objCmd = null;
        private eDatabaseType m_sDatabaseType = 0;
        private int m_iClientId = 0;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly ILogger jobLogger;
        private int languageCode = 1033;

        public FinancialHistoryProcessing(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStrings;
            this.jobLogger = logger;
        }

        public string Execute()
        {
            try
            {
                GetParameters();
                UserLogin userLogin = new UserLogin(m_sLoginName, m_sDataSource, m_iClientId, configKeys, connectionStringKeys);
                languageCode = userLogin.objUser.NlsCode;
                if (userLogin.DatabaseId <= 0)
                {
                    throw new RMAppException(Globalization.GetString("Claims.Scheduler.FinancialHistoryProcessing.AuthenticationFailure", m_iClientId, languageCode.ToString()));
                }

                Initalize(userLogin);
                OpenDbConnection();
                ProcessFinancialHistoryRebuild();
            }
            catch (Exception exc)
            {
                FormatAndDisplayExcMsg(exc.Message);
                jobLogger.LogError(exc.Message);
                throw;
            }
            finally
            {
                if (m_objDbConnection != null)
                {
                    m_objDbConnection.Close();
                    m_objDbConnection.Dispose();
                }

                if (m_objSecDbConnection != null)
                {
                    m_objSecDbConnection.Close();
                    m_objDbConnection.Dispose();
                }

                if (m_objCmd != null)
                    m_objCmd = null;

                if (m_objSecDbCommand != null)
                    m_objSecDbCommand = null;
            }

            return "success";
        }

        /// <summary>
        /// Open DbConnection.
        /// </summary>
        private void OpenDbConnection()
        {
            m_objDbConnection = DbFactory.GetDbConnection(m_sDbConnstring);
            m_objDbConnection.Open();
            m_sDatabaseType = m_objDbConnection.DatabaseType;
        }

        /// <summary>
        /// Process Financial History Rebuild.
        /// </summary>
        private void ProcessFinancialHistoryRebuild()
        {
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL = "USP_FINANCIAL_HISTORY_REBUILD";
                m_objCmd.CommandText = sSQL;
                m_objCmd.CommandType = CommandType.StoredProcedure;

                if (string.IsNullOrEmpty(sJobID)) sJobID = this.configKeys.GetValue<string>("JobId");
                DbParameter objParam = m_objCmd.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@p_jobID";
                objParam.Value = sJobID;
                m_objCmd.Parameters.Add(objParam);

                if (string.IsNullOrEmpty(sMode)) sMode = this.configKeys.GetValue<string>("Mode");
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@p_mode";
                objParam.Value = sMode;
                m_objCmd.Parameters.Add(objParam);

                if (string.IsNullOrEmpty(sClaimId)) sClaimId = this.configKeys.GetValue<string>("ClaimId");
                if (!string.IsNullOrEmpty(sClaimId))
                {
                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@p_claimid";
                    objParam.Value = sClaimId;
                    m_objCmd.Parameters.Add(objParam);
                }
                else if (eDatabaseType.DBMS_IS_ORACLE.Equals(m_sDatabaseType))
                {
                    objParam = m_objCmd.CreateParameter();                   
                    objParam.DbType = DbType.String;
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Size = 100;
                    objParam.ParameterName = "@p_claimid";
                    objParam.Value = sClaimId;
                    m_objCmd.Parameters.Add(objParam);
                }

                DbParameter objParamout = m_objCmd.CreateParameter();
                objParamout.Direction = ParameterDirection.Output;
                objParamout.DbType = DbType.String;
                objParamout.Size = 6000;
                objParamout.ParameterName = "@p_sqlerrm";
                m_objCmd.Parameters.Add(objParamout);
                m_objCmd.CommandText = sSQL;
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.FinancialHistoryProcessing.StartedFinancialHistoryRebuild", m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                this.DisplayLogs(objParamout);
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.FinancialHistoryProcessing.CompletedFinancialHistoryRebuild", m_iClientId, languageCode.ToString()));
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
            }
        }

        private void DisplayLogs(DbParameter objParamout)
        {
            bool sDisplayTimeStamp = this.configKeys.GetValue<bool>("DisplayTimeStamp");
            string serr_msg = objParamout.Value.ToString();
            string[] sOut = serr_msg.Split('|');
            foreach (string s in sOut)
            {
                if (!string.IsNullOrEmpty(s))
                {
                    if (sDisplayTimeStamp)
                    {
                        try
                        {
                            string sDatetime = DateTime.ParseExact(s.Split(':')[0], "yyyyMMddHHmmss", CultureInfo.InvariantCulture).ToString("dd-MMM-yyyy");
                            this.jobLogger.LogInformation($"[ {sDatetime} ] {s.Split(':')[1]}");
                        }
                        catch
                        {
                            this.jobLogger.LogInformation(s.Split(':')[1]);
                        }
                    }
                    else
                    {
                        this.jobLogger.LogInformation(s.Split(':')[1]);
                    }
                }
            }
        }

        /// <summary>
        /// Format Exception Message returned from Stored Procedure.
        /// </summary>
        /// <param name="smsg">Exception Message</param>
        private void FormatAndDisplayExcMsg(string smsg)
        {
            string[] sMsgArray = smsg.Split('\n');
            int iLengthofArray = sMsgArray.Length;
            for (int i = 0; i < iLengthofArray; i++)
            {
                sMsgArray[i] = sMsgArray[i].Replace("'", "").Replace("-", " ");
                this.jobLogger.LogError(sMsgArray[i]);
            }
        }

        /// <summary>
        /// Initialze Global Varriables.
        /// </summary>
        /// <param name="userLogin">User Login Object</param>
        private void Initalize(UserLogin userLogin)
        {
            m_sDbConnstring = userLogin.objRiskmasterDatabase.ConnectionString;
            m_sDatabaseType = DbFactory.GetDatabaseType(m_sDbConnstring);
        }

        /// <summary>
        /// Get Parameters.
        /// </summary>
        private void GetParameters()
        {
            #region Args Passed
            //<Task Name="FinHist" cmdline="yes"><Path>finhistrebuild.exe</Path>
            //<Args><arg>RMA141_ACOFF</arg>
            //<arg>csc</arg>
            //<arg type="password">fa6db697515ef18b</arg>
            //<arg type="user">-zerobasedfinhist zerobasedcrit=claim -full -log</arg></Args>
            //</Task>
            #endregion
            m_sDataSource = this.parms["datasource"].Trim();
            m_sLoginName = this.parms["loginname"].Trim();
            m_iClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);
            string sUserParameter = this.parms.ContainsKey("userparameter") ? this.parms["userparameter"].Replace("-log", "").Trim().ToLower() : string.Empty;
            sMode = sUserParameter switch
            {
                "-zerobasedfinhist zerobasedcrit=claim" => "2",
                "-zerobasedfinhist zerobasedcrit=event" => "4",
                "-zerobasedfinhist zerobasedcrit=claim -full" => "3",
                "-zerobasedfinhist zerobasedcrit=event -full" => "5",
                "-full" => "1",
                _ => "0",
            };
        }
    }
}
