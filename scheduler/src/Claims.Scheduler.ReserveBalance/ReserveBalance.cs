namespace Claims.Scheduler.ReserveBalance
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;

    public class ReserveBalance
    {
        private string m_sDataSource = string.Empty;
        private string m_sLoginName = string.Empty;
        private string m_sDbConnstring = string.Empty;
        private DbConnection m_objDbConnection = null;
        private readonly DbConnection m_objSecDbConnection = null;
        private DbCommand m_objSecDbCommand = null;
        private DbCommand m_objCmd = null;
        private string sClaimNumber;
        private int clientId = default;
        private string resBalOption;
        private string resHistOption;
        private readonly string resballob = "0";
        private string sFromDate;
        private string sToDate;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly ILogger jobLogger;
        int languageCode = 1033;

        public ReserveBalance(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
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
                int argCount = (this.parms == null) ? 0 : this.parms.Count;
                if (argCount > 0)
                {
                    GetParameters();
                }

                clientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);
                if (argCount > 0)
                {
                    UserLogin oUserLogin = new UserLogin(m_sLoginName, m_sDataSource, clientId, configKeys, connectionStringKeys);
                    languageCode = oUserLogin.objUser.NlsCode;
                    if (oUserLogin.DatabaseId <= 0)
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.AuthenticationFailure", clientId, languageCode.ToString()));
                    }

                    Initalize(oUserLogin);
                }

                OpenDbConnection();
                ProcessReserveBalanceUtility();
                if (!string.IsNullOrEmpty(resHistOption) && resHistOption.ToUpper().Equals("TRUE"))
                {
                    ProcessUpdateReserveHistory();
                    ProcessChangeAmountUtility();
                }
            }
            catch (Exception exc)
            {
                string smsg = exc.Message;
                FormatAndDisplayExcMsg(smsg);
                this.jobLogger.LogError(exc.Message);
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
        /// OpenDbConnection
        /// </summary>
        private void OpenDbConnection()
        {
            m_objDbConnection = DbFactory.GetDbConnection(m_sDbConnstring);
            m_objDbConnection.Open();
        }

        /// <summary>
        /// Processes the reserve balance utility.
        /// </summary>
        private void ProcessReserveBalanceUtility()
        {
            string serr_msg;
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL = "USP_RESERVE_BALANCE_UTILITY";
                m_objCmd.CommandText = sSQL;
                m_objCmd.CommandType = CommandType.StoredProcedure;
                DbParameter objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int32;
                objParam.Size = 100;
                objParam.ParameterName = "@psnglclaims";
                objParam.Value = resBalOption.Equals("2") ? 1 : 0;
                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@pClaimNumber";
                objParam.Value = sClaimNumber;
                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psFrom";
                if (string.IsNullOrEmpty(sFromDate))
                {
                    objParam.Value = Conversion.GetDate(sFromDate);
                }
                else if (sFromDate.Contains("/"))
                {
                    if (sFromDate.Length == 10)
                    {
                        string[] arrDate = sFromDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sFromDate;

                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psTo";
                if (string.IsNullOrEmpty(sToDate))
                {
                    objParam.Value = Conversion.GetDate(sToDate);
                }
                else if (sToDate.Contains("/"))
                {
                    if (sToDate.Length == 10)
                    {
                        string[] arrDate = sToDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sToDate;

                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int32;
                objParam.Size = 100;
                objParam.ParameterName = "@pclaimlob";
                objParam.Value = Conversion.ConvertStrToInteger(resballob);
                m_objCmd.Parameters.Add(objParam);
                DbParameter objParamout = m_objCmd.CreateParameter();
                objParamout.Direction = System.Data.ParameterDirection.Output;
                objParamout.DbType = DbType.String;
                objParamout.Size = 4000;
                objParamout.ParameterName = "@p_sqlerrm";
                m_objCmd.Parameters.Add(objParamout);
                m_objCmd.CommandText = sSQL;
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.StartedReserveBalance", clientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                bool sDisplayTimeStamp = this.configKeys.GetValue<bool>("DisplayTimeStamp");
                serr_msg = objParamout.Value.ToString();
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
                                this.jobLogger.LogInformation("0 ^*^*^ [" + sDatetime + "] " + s.Split(':')[1]);
                            }
                            catch
                            {
                                this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);
                            }
                        }
                        else
                            this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);

                    }
                }

                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.CompletedReserveBalance", clientId, languageCode.ToString()));
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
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
                this.jobLogger.LogError("1001 ^*^*^ {0} ", sMsgArray[i].Replace("'", "").Replace("-", " "));
            }
        }

        /// <summary>
        /// Initialze Global Varriables.
        /// </summary>
        /// <param name="p_oUserLogin">User Login Object</param>
        private void Initalize(UserLogin p_oUserLogin)
        {
            m_sDbConnstring = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
        }

        /// <summary>
        /// Get Parameters
        /// </summary>
        /// <exception cref="System.Exception">
        /// Invalid arguments provided.
        /// or
        /// Invalid arguments provided.
        /// or
        /// Invalid arguments provided.
        /// </exception>
        private void GetParameters()
        {
            m_sDataSource = this.parms["datasource"];
            m_sLoginName = this.parms["loginname"];
            resBalOption = this.parms["resbaloption"];
            resHistOption = this.parms["correctreservehistory"];

            switch (resBalOption)
            {
                case "2":
                    if (string.IsNullOrEmpty(this.parms["claimnumber"]))
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidArguments", clientId, languageCode.ToString()));
                    }
                    sClaimNumber = this.parms["claimnumber"];
                    break;
                case "3":
                    if (string.IsNullOrEmpty(this.parms["fromdate"]) || string.IsNullOrEmpty(this.parms["todate"]))
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidArguments", clientId, languageCode.ToString()));
                    }

                    sFromDate = this.parms["fromdate"];
                    sToDate = this.parms["todate"];
                    break;
            }
        }

        /// <summary>
        /// Processes the change amount utility.
        /// </summary>
        /// <param name="p_iClientId">The p_i client identifier.</param>
        private void ProcessChangeAmountUtility()
        {
            string serr_msg;
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL = "USP_CHANGE_AMOUNT_UTILITY";
                m_objCmd.CommandText = sSQL;
                m_objCmd.CommandType = CommandType.StoredProcedure;
                DbParameter objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int32;
                objParam.Size = 100;
                objParam.ParameterName = "@psnglclaims";
                objParam.Value = resBalOption.Equals("2") ? 1 : 0;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@pClaimNumber";
                objParam.Value = sClaimNumber;
                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psFrom";
                if (string.IsNullOrEmpty(sFromDate))
                {
                    objParam.Value = Conversion.GetDate(sFromDate);
                }
                else if (sFromDate.Contains("/"))
                {
                    if (sFromDate.Length == 10)
                    {
                        string[] arrDate = sFromDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sFromDate;

                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psTo";
                if (string.IsNullOrEmpty(sToDate))
                {
                    objParam.Value = Conversion.GetDate(sToDate);
                }
                else if (sToDate.Contains("/"))
                {
                    if (sToDate.Length == 10)
                    {
                        string[] arrDate = sToDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sToDate;
                //nagarwal42 RMA-48291 ends
                m_objCmd.Parameters.Add(objParam);
                DbParameter objParamout = m_objCmd.CreateParameter();
                objParamout.Direction = System.Data.ParameterDirection.Output;
                objParamout.DbType = DbType.String;
                objParamout.Size = 4000;
                objParamout.ParameterName = "@p_sqlerrm";
                m_objCmd.Parameters.Add(objParamout);
                m_objCmd.CommandText = sSQL;

                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.StartedChangeAmount", clientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                bool sDisplayTimeStamp = this.configKeys.GetValue<bool>("DisplayTimeStamp");
                serr_msg = objParamout.Value.ToString();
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
                                this.jobLogger.LogInformation("0 ^*^*^ [" + sDatetime + "] " + s.Split(':')[1]);
                            }
                            catch
                            {
                                this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);
                            }
                        }
                        else
                            this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);
                    }
                }
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.CompletedChangeAmount", clientId, languageCode.ToString()));
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(Globalization.GetString("Claims.Scheduler.ReserveBalance.ErrorInChangeAmount", clientId, languageCode.ToString()));
                serr_msg = ex.Message;
                this.jobLogger.LogError(serr_msg);
            }
        }

        /// <summary>
        /// Processes the update reserve history.
        /// </summary>
        /// <param name="p_iClientId">The p_i client identifier.</param>
        private void ProcessUpdateReserveHistory()
        {
            string serr_msg;
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL = "USP_UPDATE_RESERVE_HISTORY";
                m_objCmd.CommandText = sSQL;
                m_objCmd.CommandType = CommandType.StoredProcedure;
                DbParameter objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int32;
                objParam.Size = 100;
                objParam.ParameterName = "@psnglclaims";
                objParam.Value = resBalOption.Equals("2") ? 1 : 0;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@pClaimNumber";
                objParam.Value = sClaimNumber;
                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psFrom";
                if (string.IsNullOrEmpty(sFromDate))
                {
                    objParam.Value = Conversion.GetDate(sFromDate);
                }
                else if (sFromDate.Contains("/"))
                {
                    if (sFromDate.Length == 10)
                    {
                        string[] arrDate = sFromDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sFromDate;

                m_objCmd.Parameters.Add(objParam);
                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@psTo";
                if (string.IsNullOrEmpty(sToDate))
                {
                    objParam.Value = Conversion.GetDate(sToDate);
                }
                else if (sToDate.Contains("/"))
                {
                    if (sToDate.Length == 10)
                    {
                        string[] arrDate = sToDate.Split('/');
                        if (arrDate.Length == 3)
                        {
                            objParam.Value = arrDate[2] + arrDate[0] + arrDate[1];
                        }
                        else
                        {
                            throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                        }
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Claims.Scheduler.ReserveBalance.InvalidClaimDate", clientId, languageCode.ToString()));
                    }
                }
                else
                    objParam.Value = sToDate;

                m_objCmd.Parameters.Add(objParam);
                DbParameter objParamout = m_objCmd.CreateParameter();
                objParamout.Direction = System.Data.ParameterDirection.Output;
                objParamout.DbType = DbType.String;
                objParamout.Size = 4000;
                objParamout.ParameterName = "@p_sqlerrm";
                m_objCmd.Parameters.Add(objParamout);
                m_objCmd.CommandText = sSQL;
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.StartedReserveHistory", clientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                bool sDisplayTimeStamp = this.configKeys.GetValue<bool>("DisplayTimeStamp");
                serr_msg = objParamout.Value.ToString();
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
                                this.jobLogger.LogInformation("0 ^*^*^ [" + sDatetime + "] " + s.Split(':')[1]);
                            }
                            catch
                            {
                                this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);
                            }
                        }
                        else
                        {
                            this.jobLogger.LogInformation("0 ^*^*^ " + s.Split(':')[1]);
                        }
                    }
                }
                this.jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.ReserveBalance.UpdatedReserveHistory", clientId, languageCode.ToString()));
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(Globalization.GetString("Claims.Scheduler.ReserveBalance.ErrorInUpdateReserveHistory", clientId, languageCode.ToString()));
                serr_msg = ex.Message;
                this.jobLogger.LogError(serr_msg);
            }
        }
    }
}
