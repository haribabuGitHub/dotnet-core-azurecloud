using System;

namespace Claims.Scheduler.ClaimBalancing
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Shared.Business.PolicyInterface;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Data.SqlClient;
    using Claims.Cache;
    using Claims.Settings;
    using DocumentFormat.OpenXml;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using Ionic.Zip;
    using System.Diagnostics;
    using Oracle.ManagedDataAccess.Client;

    public class ClaimBalancing
    {
        #region variable declaration
        public const string DEFAULT_POINT_CURRENCY = "USD";
        private string sPolicySystemId = string.Empty;
        private string sPTConnectionStr = string.Empty;
        private string sPolicySystemName = string.Empty;
        private string m_sClaimTypeCode = string.Empty;
        private readonly string m_sSendEmail = string.Empty;
        private string m_sDateofClaim = string.Empty;
        private string m_sDataSource = string.Empty;
        private string m_sLoginName = string.Empty;
        private string m_sAdminUserName = string.Empty;
        private string m_sAdminPassword = string.Empty;
        private string m_sDbConnstring = string.Empty;
        private string m_sDbConnstringGlobal = string.Empty;
        private string m_sAdminDbConnstring = string.Empty;
        private string m_sDBOUserId = string.Empty;
        private int m_iJobId = 0;
        private string sbErrMsg = string.Empty;
        private DbConnection m_objDbConnection = null;
        private string sShowClosedClaimsInGreyColor = string.Empty;
        private string sAdditionalEmailId = string.Empty;
        private string m_sOnlyOOBSheet = string.Empty;
        private int iTotalWhiteRows = 0;
        private int iTotalRedRows = 0;
        private int iTotalYellowRows = 0;
        private int iTotalGreenRows = 0;
        private int iTotalGreyRows = 0;
        private int iTotalRows = 0;
        private string m_sExcludeThisMasterComp = string.Empty;//rupal
        private readonly int m_iBatchSize = 10000;//rma 36698
        private int rowsPerSheet = 5000;//rma 36698
        private string sTempalteFileName = "";////rma 36698
        private string sReportFileName = "";////rma 36698
        private string sHistoryFileName = "";//rma 36698
        private string sFolderPath = string.Empty;
        internal bool bErrorOccured = false;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly ILogger jobLogger;
        private int m_iClientId = 0;
        int languageCode = 1033;
        private string SecurityConnectionString => this.connectionStringKeys.RMXSecurity;
        #endregion

        public ClaimBalancing(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStrings;
            this.jobLogger = logger;
        }

        public string Execute()
        {
            #region variable declaration
            string sPointLossDate;
            StringBuilder sPointSQL;
            UserLogin m_objUserLogin;
            LocalCache objCache;
            #endregion
            try
            {
                int argCount = (this.parms == null) ? 0 : this.parms.Count;
                if (argCount > 0)
                {
                    this.jobLogger.LogInformation("Claim Balancing started ");
                    GetParameters();
                    m_objUserLogin = new UserLogin(m_sLoginName, m_sDataSource, m_iClientId, configKeys, connectionStringKeys);
                    languageCode = m_objUserLogin.objUser.NlsCode;
                    if (m_objUserLogin.DatabaseId <= 0)
                    {
                        this.jobLogger.LogError("Authentication failure.");
                        throw new RMAppException("Authentication failure.");
                    }
                    Initalize(m_objUserLogin);

                    if (!string.IsNullOrEmpty(m_sAdminUserName) && !string.IsNullOrEmpty(m_sAdminPassword))
                    {
                        SetAdminParams(m_sAdminUserName, m_sAdminPassword);
                    }
                    else
                    {
                        m_sAdminDbConnstring = m_sDbConnstring;
                    }
                }

                OpenAdminDbConnection();

                m_sDateofClaim = this.parms["ClmBalanceDate"];
                sPointLossDate = ConvertDateToPoint(m_sDateofClaim);
                this.jobLogger.LogInformation("sPointLossDate" + sPointLossDate);

                objCache = new LocalCache(m_sAdminDbConnstring, m_iClientId, configKeys, connectionStringKeys);//sonali               
                sPolicySystemId = this.parms["policySystem"];
                m_sClaimTypeCode = this.parms["ClaimType"];
                sPolicySystemName = GetPolicySystemName();

                FileNamePath();

                #region get policy system's claim type short code based on rma short code
                string sClaimTypeShortCode = string.Empty;
                sClaimTypeShortCode = GetPolicySystemClaimTypeShortCode(objCache);
                #endregion

                #region get point connection string and verify the same
                if (m_sOnlyOOBSheet.ToUpper().Equals("FALSE"))//RUPAL:CLAIM BALANCING ADDITIONAL ENH
                {
                    GetPointConnStr();
                }
                #endregion

                #region if SMTP server is configured
                CheckSMTPisConfigured();
                #endregion

                if (m_sOnlyOOBSheet.ToUpper().Equals("FALSE"))//RUPAL:CLAIM BALANCING ADDITIONAL ENH
                {
                    TruncateClmBalData();
                    bool policyCurrencyOn = false;
                    sPointSQL = CheckMultiCurrencyAtPoint(sPointLossDate, sClaimTypeShortCode);

                    //rma 36698 starts
                    PrepareDataTableAndInsertToClmBalTable(sPointSQL, policyCurrencyOn);
                    //rma 36698 ends
                    this.jobLogger.LogInformation("Data successfully pulled from policy system to RMA.");
                }

                #region write dta to excel
                StringBuilder sSQL_OOB;
                sSQL_OOB = PrpareSqlForOOB(m_sExcludeThisMasterComp);
                using (DbReader objRdr = DbFactory.GetDbReader(m_sAdminDbConnstring, sSQL_OOB.ToString()))
                {
                    //rma 36698 starts
                    PrepareDataForExcel(objRdr, sFolderPath);
                    //Ankit Start Added objAppHelper & sbErrMsg parameters                    
                    //rma 36698 ends
                }
                this.jobLogger.LogInformation("Data(if any) exported to excel.");
                #endregion

                #region send email
                SendEmail();
                #endregion
                this.jobLogger.LogInformation("Claim Balancing Completed Successfully.");
            }//try block ends
            catch (Exception exc)
            {
                this.jobLogger.LogError("Claim Balancing Completed With Errors");
                FormatAndDisplayExcMsg(exc.Message);
                throw;
            }
            finally
            {
                FileToDatabase(sReportFileName, sFolderPath, m_iJobId);//rma 36698

            }
            return "success";

        }
        private void FormatAndDisplayExcMsg(string smsg)
        {
            string[] sMsgArray = smsg.Split('\n');

            int iLengthofArray = sMsgArray.Length;
            for (int i = 0; i < iLengthofArray; i++)
            {
                this.jobLogger.LogError(sMsgArray[i].Replace("'", "").Replace("-", " "));
            }
        }
        private void SendEmail()
        {
            if (string.Equals(m_sSendEmail.ToUpper(), "TRUE", StringComparison.InvariantCultureIgnoreCase))
            {
                UserLogin m_objUserLogin;
                string sEmailAddr;
                string sSMTP;
                string sAdminEmailAdd;
                string sFldpath;
                System.Data.DataTable dtSMTPSettings = RMConfigurationSettings.GetSMTPServerSettings(m_iClientId, connectionStringKeys);
                sSMTP = dtSMTPSettings.Rows[0]["SMTP_SERVER"].ToString();
                sAdminEmailAdd = dtSMTPSettings.Rows[0]["ADMIN_EMAIL_ADDR"].ToString();
                try
                {
                    m_objUserLogin = new UserLogin(m_sLoginName, m_sDataSource, m_iClientId, configKeys, connectionStringKeys);
                    sEmailAddr = GetEmailByLoginName(m_objUserLogin.LoginName, SecurityConnectionString);
                    if (!string.IsNullOrEmpty(sAdditionalEmailId))
                    {
                        if (string.IsNullOrEmpty(sEmailAddr))
                            sEmailAddr = sAdditionalEmailId;
                        else
                            sEmailAddr += "," + sAdditionalEmailId;
                    }
                    //RMA-36251: end
                    if (sEmailAddr == string.Empty || sAdminEmailAdd == string.Empty)
                        throw new RMAppException("Invalid From/To email address. Mail was not sent!");
                    Mailer objMail = new(m_iClientId, connectionStringKeys)
                    {
                        IsBodyHtml = true,
                        To = sEmailAddr,
                        From = sAdminEmailAdd,
                    };
                    objMail.To = sEmailAddr;
                    objMail.From = sAdminEmailAdd;
                    objMail.Subject = "Claim Balancing Report";
                    objMail.IsBodyHtml = true;
                    objMail.Body = "";
                    objMail.SmtpServer = sSMTP;
                    sFldpath = sFolderPath + "\\";
                    objMail.AddAttachment(sFldpath + sPolicySystemName + "_ClaimBalancing.xls");
                    objMail.SendMail();
                    this.jobLogger.LogInformation("0 ^*^*^ Mail Sent");
                }
                catch (Exception)
                {
                    this.jobLogger.LogError("0 ^*^*^ Error occoured while sending email.");
                    throw;
                }
            }
        }
        private void OpenAdminDbConnection()
        {
            DbConnection m_objDbConnectionGlobal;
            DbConnection m_objSecDbConnection;
            m_objDbConnection = DbFactory.GetDbConnection(m_sAdminDbConnstring);
            m_objDbConnectionGlobal = DbFactory.GetDbConnection(m_sDbConnstringGlobal);
            m_objDbConnectionGlobal.Open();
            m_objDbConnection.Open();
            m_objSecDbConnection = DbFactory.GetDbConnection(connectionStringKeys.RMXSecurity);
            m_objSecDbConnection.Open();
        }
        //rma 36698 starts
        private void InsertBulkDataToClaimBalancingTable(System.Data.DataTable dt)
        {
            try
            {
                string sConStr = m_sAdminDbConnstring[m_sAdminDbConnstring.IndexOf(";")..];

                    #region Insert bulk Data for SQL Server
                    using SqlBulkCopy sbc = new(sConStr);
                    sbc.DestinationTableName = "CLAIM_BALANCING";
                    sbc.BatchSize = m_iBatchSize;//10000;// Number of records to be processed in one go   
                    sbc.ColumnMappings.Add("ROW_ID", "ROW_ID");
                    sbc.ColumnMappings.Add("CLAIM_NUMBER", "CLAIM_NUMBER");
                    sbc.ColumnMappings.Add("P_CLAIM_NUMBER", "P_CLAIM_NUMBER");
                    sbc.ColumnMappings.Add("P_CLMTSEQ", "P_CLMTSEQ");
                    sbc.ColumnMappings.Add("P_POLCOVSEQ", "P_POLCOVSEQ");
                    sbc.ColumnMappings.Add("P_RESVNO", "P_RESVNO");
                    sbc.ColumnMappings.Add("P_RESVTYPE", "P_RESVTYPE");
                    sbc.ColumnMappings.Add("P_LOSSCODE", "P_LOSSCODE");
                    sbc.ColumnMappings.Add("P_CURRESV", "P_CURRESV");
                    sbc.ColumnMappings.Add("P_PAID_TOTAL", "P_PAID_TOTAL");
                    sbc.ColumnMappings.Add("P_OFFICE", "P_OFFICE");
                    sbc.ColumnMappings.Add("P_TRANS_SEQ", "P_TRANS_SEQ");
                    sbc.ColumnMappings.Add("P_CLAIMTYPE", "P_CLAIMTYPE");
                    sbc.ColumnMappings.Add("P_CLAIM_STATUS", "P_CLAIM_STATUS");
                    sbc.ColumnMappings.Add("P_LOSSDATE", "P_LOSSDATE");
                    sbc.ColumnMappings.Add("DTTM_ADDED", "DTTM_ADDED");
                    sbc.ColumnMappings.Add("P_RECSTATUS", "P_RECSTATUS");
                    sbc.ColumnMappings.Add("P_MASTERCO", "P_MASTERCO");
                    sbc.ColumnMappings.Add("P_CURRENCY", "P_CURRENCY");

                    sbc.NotifyAfter = dt.Rows.Count;// Number of records after which client has to be notified about its status                    
                    sbc.WriteToServer(dt);// Finally write to server
                    sbc.Close();
                    #endregion
            }
            catch (Exception e)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.InsertValueError", this.m_iClientId, languageCode.ToString());
                sbErrMsg += e.Message;
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(sbErrMsg.ToString());
                throw;
            }
        }

        private void InsertBulkDataToClaimBalancingTableOracle(System.Data.DataTable dt)
        {
            try
            {
                    string[] sConnStrArray = m_sAdminDbConnstring.Split(';');
                    string sDataSource = sConnStrArray[1];
                    sDataSource = sDataSource.Replace("Server", "Data Source");
                    string sUserId = sConnStrArray[3];
                    sUserId = sUserId.Replace("UID", "User Id");
                    string sPassword = sConnStrArray[4];
                    sPassword = sPassword.Replace("PWD", "Password");
                    string sOracleConnstr = sDataSource + ";" + sUserId + ";" + sPassword + ";";

                    using var connection = new OracleConnection(sOracleConnstr);
                    connection.Open();

                    int[] ids = new int[dt.Rows.Count];
                    string[] claimnumber = new string[dt.Rows.Count];
                    string[] pclaimnumber = new string[dt.Rows.Count];
                    int[] CLMTSEQ = new int[dt.Rows.Count];
                    int[] POLCOVSEQ = new int[dt.Rows.Count];
                    int[] RESVNO = new int[dt.Rows.Count];
                    string[] RESVTYPE = new string[dt.Rows.Count];
                    string[] LOSSCODE = new string[dt.Rows.Count];
                    double[] CURRRESV = new double[dt.Rows.Count];
                    double[] TOTPAYMENT = new double[dt.Rows.Count];
                    string[] CLMOFFICE = new string[dt.Rows.Count];
                    int[] TRANSSEQ = new int[dt.Rows.Count];
                    string[] CLAIMTYPE = new string[dt.Rows.Count];
                    string[] RSTATUS = new string[dt.Rows.Count];
                    string[] LOSSDTE = new string[dt.Rows.Count];
                    string[] ADDED = new string[dt.Rows.Count];
                    string[] RECSTATUS = new string[dt.Rows.Count];
                    string[] MASTERCO = new string[dt.Rows.Count];
                    string[] CURRENCY = new string[dt.Rows.Count];

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        ids[j] = Convert.ToInt32(dt.Rows[j]["ROW_ID"]);
                        claimnumber[j] = Convert.ToString(dt.Rows[j]["CLAIM_NUMBER"]);
                        pclaimnumber[j] = Convert.ToString(dt.Rows[j]["P_CLAIM_NUMBER"]);
                        CLMTSEQ[j] = Convert.ToInt32(dt.Rows[j]["P_CLMTSEQ"]);
                        POLCOVSEQ[j] = Convert.ToInt32(dt.Rows[j]["P_POLCOVSEQ"]);
                        RESVNO[j] = Convert.ToInt32(dt.Rows[j]["P_RESVNO"]);
                        RESVTYPE[j] = Convert.ToString(dt.Rows[j]["P_RESVTYPE"]);
                        LOSSCODE[j] = Convert.ToString(dt.Rows[j]["P_LOSSCODE"]);
                        CURRRESV[j] = Convert.ToDouble(dt.Rows[j]["P_CURRESV"]);
                        TOTPAYMENT[j] = Convert.ToDouble(dt.Rows[j]["P_PAID_TOTAL"]);
                        CLMOFFICE[j] = Convert.ToString(dt.Rows[j]["P_OFFICE"]);
                        TRANSSEQ[j] = Convert.ToInt32(dt.Rows[j]["P_TRANS_SEQ"]);
                        CLAIMTYPE[j] = Convert.ToString(dt.Rows[j]["P_CLAIMTYPE"]);
                        RSTATUS[j] = Convert.ToString(dt.Rows[j]["P_CLAIM_STATUS"]);
                        LOSSDTE[j] = Convert.ToString(dt.Rows[j]["P_LOSSDATE"]);
                        ADDED[j] = Convert.ToString(dt.Rows[j]["DTTM_ADDED"]);
                        RECSTATUS[j] = Convert.ToString(dt.Rows[j]["P_RECSTATUS"]);
                        MASTERCO[j] = Convert.ToString(dt.Rows[j]["P_MASTERCO"]);
                        CURRENCY[j] = Convert.ToString(dt.Rows[j]["P_CURRENCY"]);

                    }

                    OracleParameter id = new();
                    id.OracleDbType = OracleDbType.Int32;
                    id.Value = ids;
                    OracleParameter iclaimnumber = new();
                    iclaimnumber.OracleDbType = OracleDbType.Varchar2;
                    iclaimnumber.Value = claimnumber;
                    OracleParameter ipclaimnumber = new();
                    ipclaimnumber.OracleDbType = OracleDbType.Varchar2;
                    ipclaimnumber.Value = pclaimnumber;
                    OracleParameter iCLMTSEQ = new();
                    iCLMTSEQ.OracleDbType = OracleDbType.Int32;
                    iCLMTSEQ.Value = CLMTSEQ;
                    OracleParameter iPOLCOVSEQ = new();
                    iPOLCOVSEQ.OracleDbType = OracleDbType.Int32;
                    iPOLCOVSEQ.Value = POLCOVSEQ;
                    OracleParameter iRESVNO = new();
                    iRESVNO.OracleDbType = OracleDbType.Int32;
                    iRESVNO.Value = RESVNO;
                    OracleParameter iRESVTYPE = new();
                    iRESVTYPE.OracleDbType = OracleDbType.Int32;
                    iRESVTYPE.Value = RESVTYPE;
                    OracleParameter iLOSSCODE = new();
                    iLOSSCODE.OracleDbType = OracleDbType.Varchar2;
                    iLOSSCODE.Value = LOSSCODE;
                    OracleParameter iCURRRESV = new();
                    iCURRRESV.OracleDbType = OracleDbType.BinaryDouble;
                    iCURRRESV.Value = CURRRESV;
                    OracleParameter iTOTPAYMENT = new();
                    iTOTPAYMENT.OracleDbType = OracleDbType.BinaryDouble;
                    iTOTPAYMENT.Value = TOTPAYMENT;
                    OracleParameter iCLMOFFICE = new();
                    iCLMOFFICE.OracleDbType = OracleDbType.Varchar2;
                    iCLMOFFICE.Value = CLMOFFICE;
                    OracleParameter iTRANSSEQ = new();
                    iTRANSSEQ.OracleDbType = OracleDbType.Int32;
                    iTRANSSEQ.Value = TRANSSEQ;

                    OracleParameter iCLAIMTYPE = new();
                    iCLAIMTYPE.OracleDbType = OracleDbType.Varchar2;
                    iCLAIMTYPE.Value = CLAIMTYPE;

                    OracleParameter iRSTATUS = new();
                    iRSTATUS.OracleDbType = OracleDbType.Varchar2;
                    iRSTATUS.Value = RSTATUS;
                    OracleParameter iLOSSDTE = new();
                    iLOSSDTE.OracleDbType = OracleDbType.Varchar2;
                    iLOSSDTE.Value = LOSSDTE;
                    OracleParameter iADDED = new();
                    iADDED.OracleDbType = OracleDbType.Varchar2;
                    iADDED.Value = ADDED;
                    OracleParameter iRECSTATUS = new();
                    iRECSTATUS.OracleDbType = OracleDbType.Varchar2;
                    iRECSTATUS.Value = RECSTATUS;
                    OracleParameter iMASTERCO = new();
                    iMASTERCO.OracleDbType = OracleDbType.Varchar2;
                    iMASTERCO.Value = MASTERCO;
                    OracleParameter iCURRENCY = new();
                    iCURRENCY.OracleDbType = OracleDbType.Varchar2;
                    iCURRENCY.Value = CURRENCY;

                    OracleCommand cmd = connection.CreateCommand();
                    cmd.CommandText = "INSERT INTO BULKINSERTTEST (ROW_ID, CLAIM_NUMBER, P_CLAIM_NUMBER,P_CLMTSEQ,P_POLCOVSEQ,P_RESVNO,P_RESVTYPE,P_LOSSCODE,P_CURRESV,P_PAID_TOTAL,P_OFFICE,P_TRANS_SEQ,P_CLAIMTYPE,P_CLAIM_STATUS,P_LOSSDATE,DTTM_ADDED,P_RECSTATUS,P_MASTERCO,P_CURRENCY) VALUES (:1, :2, :3, :4, :5, :6, :7, :8, :9, :10, :11, :12, :13, :14, :15, :16, :17, :18, :19)";
                    cmd.ArrayBindCount = ids.Length;
                    cmd.Parameters.Add(id);
                    cmd.Parameters.Add(iclaimnumber);
                    cmd.Parameters.Add(ipclaimnumber);
                    cmd.Parameters.Add(iCLMTSEQ);
                    cmd.Parameters.Add(iPOLCOVSEQ);
                    cmd.Parameters.Add(iRESVNO);
                    cmd.Parameters.Add(iRESVTYPE);
                    cmd.Parameters.Add(iLOSSCODE);
                    cmd.Parameters.Add(iCURRRESV);
                    cmd.Parameters.Add(iTOTPAYMENT);
                    cmd.Parameters.Add(iCLMOFFICE);
                    cmd.Parameters.Add(iTRANSSEQ);
                    cmd.Parameters.Add(iCLAIMTYPE);
                    cmd.Parameters.Add(iRSTATUS);
                    cmd.Parameters.Add(iLOSSDTE);
                    cmd.Parameters.Add(iADDED);
                    cmd.Parameters.Add(iRECSTATUS);
                    cmd.Parameters.Add(iMASTERCO);
                    cmd.Parameters.Add(iCURRENCY);

                    cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.OracleDB", this.m_iClientId, languageCode.ToString());
                sbErrMsg += e.Message;
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(e.Message);
                throw;
            }
        }
        private void CheckSMTPisConfigured()
        {
            string sSMTP;
            string sAdminEmailAdd;
            if (string.Equals(m_sSendEmail.ToUpper(), "TRUE", StringComparison.InvariantCultureIgnoreCase))
            {
                System.Data.DataTable dtSMTPSettings = RMConfigurationSettings.GetSMTPServerSettings(m_iClientId, connectionStringKeys);
                sSMTP = dtSMTPSettings.Rows[0]["SMTP_SERVER"].ToString();
                sAdminEmailAdd = dtSMTPSettings.Rows[0]["ADMIN_EMAIL_ADDR"].ToString();
                if ((string.IsNullOrEmpty(sAdminEmailAdd) && string.IsNullOrEmpty(sSMTP)))
                {
                    sbErrMsg = "SMTP Server Not Configured";
                    this.jobLogger.LogError(sbErrMsg);
                    throw new RMAppException(sbErrMsg);
                }
            }
        }
        private void TruncateClmBalData()
        {
            SysSettings objSysSettings;
            DbWriter writer;
            DbReader objReader;
            string ssQLTruncate = "TRUNCATE TABLE CLAIM_BALANCING_PARMS";
            DbFactory.ExecuteNonQuery(m_sAdminDbConnstring, ssQLTruncate);
            objSysSettings = new SysSettings(m_sAdminDbConnstring, m_iClientId, configKeys, connectionStringKeys);//sonali
            int iClaimBasedDate = -1;
            if (int.Equals(objSysSettings.PolicyCvgType, 1))
            {
                iClaimBasedDate = 0;
            }
            string ssQLChkforRecord = "SELECT COUNT(POLICY_SYSTEM_ID) FROM CLAIM_BALANCING_PARMS WHERE POLICY_SYSTEM_ID= '" + sPolicySystemId + "'";
            try
            {
                using (objReader = DbFactory.GetDbReader(m_sAdminDbConnstring, ssQLChkforRecord))
                {
                    if (objReader != null && objReader.Read())
                    {
                        string ssQLDelete = "DELETE FROM CLAIM_BALANCING_PARMS";
                        DbFactory.ExecuteNonQuery(m_sAdminDbConnstring, ssQLDelete);
                    }

                    writer = DbFactory.GetDbWriter(m_sAdminDbConnstring);
                    writer.Tables.Add("CLAIM_BALANCING_PARMS");

                    if (!string.IsNullOrEmpty(m_sDateofClaim) && m_sDateofClaim != "0")
                        writer.Fields.Add("DATE_OF_CLAIM", Conversion.GetDate(m_sDateofClaim));
                    if (!string.IsNullOrEmpty(m_sClaimTypeCode) && !string.Equals(m_sClaimTypeCode, "0"))
                        writer.Fields.Add("CLAIM_TYPE", m_sClaimTypeCode);
                    writer.Fields.Add("POLICY_SYSTEM_ID", sPolicySystemId);
                    writer.Fields.Add("CLAIM_BASED_DATE", iClaimBasedDate);
                    writer.Execute();
                    writer = null;

                }
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }

            ssQLTruncate = "TRUNCATE TABLE CLAIM_BALANCING";
            DbFactory.ExecuteNonQuery(m_sAdminDbConnstring, ssQLTruncate);

        }

        private StringBuilder CheckMultiCurrencyAtPoint(string p_sPointLossDate, string p_sClaimTypeShortCode)
        {
            bool bPolicyCurrencyOn = false;
            DbReader objReader;
            string sberror;
            StringBuilder p_sPointSQL = new();
            this.jobLogger.LogInformation("Claims.Scheduler.ClaimBalancing.PullingData", this.m_iClientId, languageCode.ToString());

            string sSQL = "select SWITCHVAL from BASSYS1700 where FUNCNAME = 'ALLOW MULTI CURRENCY'";
            try
            {
                using (objReader = DbFactory.GetDbReader(sPTConnectionStr, sSQL))
                {
                    if (objReader != null && objReader.Read())
                    {
                        if (string.Equals(Conversion.ConvertObjToStr(objReader.GetValue(0)), "Y"))
                            bPolicyCurrencyOn = true;
                    }
                    else
                    {
                        bPolicyCurrencyOn = false;
                    }
                }
                if (bPolicyCurrencyOn)
                {
                    p_sPointSQL = PointSQLForCurrencyOn(p_sPointLossDate, p_sClaimTypeShortCode);
                }
                else
                {
                    p_sPointSQL = PointSQLForCurrencyOff(p_sPointLossDate, p_sClaimTypeShortCode);
                }

            }
            catch (Exception ex)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.MulticurrencyPoint", this.m_iClientId, languageCode.ToString());
                sberror = sbErrMsg + ex.Message;
                WriteErrorToFile(sberror, ex);
            }
            return p_sPointSQL;
        }

        private StringBuilder PointSQLForCurrencyOn(string sPointLossDate, string sClaimTypeShortCode)
        {
            StringBuilder sSQL = new();
            sSQL.Append("SELECT PMSPCL42.MASTERCO,TBCL006A.RESVTYPE,PMSPCL42.LOSSCAUSE, AllRecords.*,MAXTransSeqRecords.TRANSEQ MAX_TRANS_SEQ,POLICY_CURRENCY.POLICY_CURRENCY CURRENCY FROM ( ");
            sSQL.Append("SELECT PMSPCL50.CLAIM,PMSPCL50.CLMTSEQ,PMSPCL50.POLCOVSEQ,PMSPCL50.RESVNO,MAX(TRANSSEQ) TRANSEQ FROM PMSPCL50,PMSPCL20 ");
            sSQL.Append("WHERE PMSPCL50.CLAIM = PMSPCL20.CLAIM ");
            if (sPointLossDate != string.Empty)
                sSQL.Append(" AND (PMSPCL20.LOSSDTE >= '" + sPointLossDate + "')");
            if (sClaimTypeShortCode != string.Empty)
                sSQL.Append(" AND (PMSPCL20.CLAIMTYPE='" + sClaimTypeShortCode + "')");
            sSQL.Append("GROUP BY PMSPCL50.CLAIM,PMSPCL50.CLMTSEQ,PMSPCL50.POLCOVSEQ,PMSPCL50.RESVNO)MAXTransSeqRecords ");
            sSQL.Append("INNER JOIN  ");
            sSQL.Append("(SELECT PMSPCL50.*,PMSPCL20.CLAIMTYPE,PMSPCL20.LOSSDTE FROM PMSPCL50,PMSPCL20 ");
            sSQL.Append("WHERE PMSPCL50.CLAIM = PMSPCL20.CLAIM ");
            if (sPointLossDate != string.Empty)
                sSQL.Append(" AND (PMSPCL20.LOSSDTE >= '" + sPointLossDate + "')");
            if (sClaimTypeShortCode != string.Empty)
                sSQL.Append(" AND (PMSPCL20.CLAIMTYPE='" + sClaimTypeShortCode + "')");
            sSQL.Append(" ) AllRecords ");
            sSQL.Append("ON MAXTransSeqRecords.CLAIM=AllRecords.CLAIM AND MAXTransSeqRecords.CLMTSEQ=AllRecords.CLMTSEQ  ");
            sSQL.Append("AND MAXTransSeqRecords.POLCOVSEQ=AllRecords.POLCOVSEQ AND MAXTransSeqRecords.RESVNO=AllRecords.RESVNO ");
            sSQL.Append("AND MAXTransSeqRecords.TRANSEQ=AllRecords.TRANSSEQ ");
            sSQL.Append("INNER JOIN TBCL006A ON AllRecords.RESVNO=TBCL006A.RESVNO ");
            sSQL.Append("INNER JOIN PMSPCL42 ON PMSPCL42.CLAIM=AllRecords.CLAIM AND AllRecords.CLMTSEQ=PMSPCL42.CLMTSEQ AND PMSPCL42.POLCOVSEQ = AllRecords.POLCOVSEQ ");
            sSQL.Append("INNER JOIN PMSPSA15 ON PMSPCL42.SYMBOL=PMSPSA15.SYMBOL AND PMSPCL42.POLICYNO=PMSPSA15.POLICY0NUM AND PMSPCL42.MODULE=PMSPSA15.MODULE ");
            sSQL.Append("AND PMSPCL42.MASTERCO=PMSPSA15.MASTER0CO AND PMSPCL42.LOCATION=PMSPSA15.LOCATION AND PMSPCL42.UNITNO=PMSPSA15.SARUNIT AND ");
            sSQL.Append("PMSPCL42.COVSEQ=PMSPSA15.SARSEQNO AND PMSPCL42.TRANSSEQ=PMSPSA15.SASEQNO ");
            sSQL.Append("INNER JOIN POLICY_CURRENCY ON PMSPCL42.MODULE = POLICY_CURRENCY.MODULE ");
            sSQL.Append("AND PMSPCL42.POLICYNO = POLICY_CURRENCY.POLICYNO AND PMSPCL42.LOCATION = POLICY_CURRENCY.LOCATION ");
            sSQL.Append("AND PMSPCL42.MASTERCO = POLICY_CURRENCY.MASTERCO AND PMSPCL42.SYMBOL = POLICY_CURRENCY.SYMBOL ");
            return sSQL;
        }

        private StringBuilder PointSQLForCurrencyOff(string sPointLossDate, string sClaimTypeShortCode)
        {
            StringBuilder sbSQL = new();
            sbSQL.Append("SELECT PMSPCL42.MASTERCO,TBCL006A.RESVTYPE,PMSPCL42.LOSSCAUSE, AllRecords.*,MAXTransSeqRecords.TRANSEQ MAX_TRANS_SEQ FROM ( ");
            sbSQL.Append("SELECT PMSPCL50.CLAIM,PMSPCL50.CLMTSEQ,PMSPCL50.POLCOVSEQ,PMSPCL50.RESVNO,MAX(TRANSSEQ) TRANSEQ FROM PMSPCL50,PMSPCL20 ");
            sbSQL.Append("WHERE PMSPCL50.CLAIM = PMSPCL20.CLAIM ");
            if (sPointLossDate != string.Empty)
                sbSQL.Append(" AND (PMSPCL20.LOSSDTE >= '" + sPointLossDate + "')");
            if (sClaimTypeShortCode != string.Empty)
                sbSQL.Append(" AND (PMSPCL20.CLAIMTYPE='" + sClaimTypeShortCode + "')");
            sbSQL.Append("GROUP BY PMSPCL50.CLAIM,PMSPCL50.CLMTSEQ,PMSPCL50.POLCOVSEQ,PMSPCL50.RESVNO)MAXTransSeqRecords ");
            sbSQL.Append("INNER JOIN  ");
            sbSQL.Append("(SELECT PMSPCL50.*,PMSPCL20.CLAIMTYPE,PMSPCL20.LOSSDTE FROM PMSPCL50,PMSPCL20 ");
            sbSQL.Append("WHERE PMSPCL50.CLAIM = PMSPCL20.CLAIM ");
            if (sPointLossDate != string.Empty)
                sbSQL.Append(" AND (PMSPCL20.LOSSDTE >= '" + sPointLossDate + "')");
            if (sClaimTypeShortCode != string.Empty)
                sbSQL.Append(" AND (PMSPCL20.CLAIMTYPE='" + sClaimTypeShortCode + "')");
            sbSQL.Append(" ) AllRecords ");
            sbSQL.Append("ON MAXTransSeqRecords.CLAIM=AllRecords.CLAIM AND MAXTransSeqRecords.CLMTSEQ=AllRecords.CLMTSEQ  ");
            sbSQL.Append("AND MAXTransSeqRecords.POLCOVSEQ=AllRecords.POLCOVSEQ AND MAXTransSeqRecords.RESVNO=AllRecords.RESVNO ");
            sbSQL.Append("AND MAXTransSeqRecords.TRANSEQ=AllRecords.TRANSSEQ ");
            sbSQL.Append("INNER JOIN TBCL006A ON AllRecords.RESVNO=TBCL006A.RESVNO ");
            sbSQL.Append("INNER JOIN PMSPCL42 ON PMSPCL42.CLAIM=AllRecords.CLAIM AND AllRecords.CLMTSEQ=PMSPCL42.CLMTSEQ AND PMSPCL42.POLCOVSEQ = AllRecords.POLCOVSEQ ");
            sbSQL.Append("INNER JOIN PMSPSA15 ON PMSPCL42.SYMBOL=PMSPSA15.SYMBOL AND PMSPCL42.POLICYNO=PMSPSA15.POLICY0NUM AND PMSPCL42.MODULE=PMSPSA15.MODULE ");
            sbSQL.Append("AND PMSPCL42.MASTERCO=PMSPSA15.MASTER0CO AND PMSPCL42.LOCATION=PMSPSA15.LOCATION AND PMSPCL42.UNITNO=PMSPSA15.SARUNIT AND ");
            sbSQL.Append("PMSPCL42.COVSEQ=PMSPSA15.SARSEQNO AND PMSPCL42.TRANSSEQ=PMSPSA15.SASEQNO ");
            return sbSQL;
        }

        private void PrepareDataTableAndInsertToClmBalTable(StringBuilder sbPointSQL, bool sPolicyCurrencyOn)
        {
            using DbReader objDataRdr = DbFactory.GetDbReader(sPTConnectionStr, sbPointSQL.ToString());
            int iRowId = 0;
            int iRunnigRowIDForBatch = 0;
            #region Prepare DataTable Structure
            DataTable dt = new();
            dt.Columns.Add("CLAIM_NUMBER");
            dt.Columns.Add("P_CLAIM_NUMBER");
            dt.Columns.Add("P_CLMTSEQ", typeof(int));
            dt.Columns.Add("P_POLCOVSEQ", typeof(int));
            dt.Columns.Add("P_RESVNO", typeof(int));
            dt.Columns.Add("P_PAID_TOTAL", typeof(decimal));
            dt.Columns.Add("P_CURRESV", typeof(decimal));
            dt.Columns.Add("P_OFFICE");
            dt.Columns.Add("P_TRANS_SEQ", typeof(int));
            dt.Columns.Add("P_CLAIMTYPE");
            dt.Columns.Add("P_CLAIM_STATUS");
            dt.Columns.Add("P_LOSSCODE");
            dt.Columns.Add("P_RESVTYPE");
            dt.Columns.Add("P_LOSSDATE");
            dt.Columns.Add("P_RECSTATUS");
            dt.Columns.Add("P_MASTERCO");
            dt.Columns.Add("P_CURRENCY");
            dt.Columns.Add("ROW_ID", typeof(int));
            dt.Columns.Add("DTTM_ADDED");
            #endregion

            while (objDataRdr.Read())
            {
                iRowId++;
                iRunnigRowIDForBatch++;

                #region populate data table 
                DataRow dr = dt.NewRow();
                dr["ROW_ID"] = iRowId;
                dr["CLAIM_NUMBER"] = "";
                dr["P_CLAIM_NUMBER"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("CLAIM"));
                dr["P_CLMTSEQ"] = Conversion.ConvertObjToInt(objDataRdr.GetValue("CLMTSEQ"), m_iClientId);
                dr["P_POLCOVSEQ"] = Conversion.ConvertObjToInt(objDataRdr.GetValue("POLCOVSEQ"), m_iClientId);
                dr["P_RESVNO"] = Conversion.CastToType<int>(Conversion.ConvertObjToStr(objDataRdr.GetValue("RESVNO")), out _);
                dr["P_RESVTYPE"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("RESVTYPE"));
                dr["P_LOSSCODE"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("LOSSCAUSE"));
                dr["P_CURRESV"] = Conversion.CastToType<Decimal>(Conversion.ConvertObjToStr(objDataRdr.GetValue("CURRRESV")), out _);
                dr["P_PAID_TOTAL"] = Conversion.CastToType<Decimal>(Conversion.ConvertObjToStr(objDataRdr.GetValue("TOTPAYMENT")), out _);
                dr["P_OFFICE"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("CLMOFFICE"));
                dr["P_TRANS_SEQ"] = Conversion.CastToType<int>(Conversion.ConvertObjToStr(objDataRdr.GetValue("TRANSSEQ")), out _);
                dr["P_CLAIMTYPE"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("CLAIMTYPE"));
                dr["P_CLAIM_STATUS"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("RECSTATUS"));
                dr["P_LOSSDATE"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("LOSSDTE"));
                dr["DTTM_ADDED"] = System.DateTime.Now.ToString("yyyyMMddHHmmss");
                dr["P_RECSTATUS"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("RECSTATUS"));
                dr["P_MASTERCO"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("MASTERCO"));
                if (sPolicyCurrencyOn)
                {
                    dr["P_CURRENCY"] = Conversion.ConvertObjToStr(objDataRdr.GetValue("CURRENCY"));
                }
                else
                {
                    dr["P_CURRENCY"] = DEFAULT_POINT_CURRENCY;
                }
                dt.Rows.Add(dr);
                #endregion

                //populate data table from reader in chunks and insert the data table rows in the claim balancing table in one go. This will help us in
                //getting out of memory erros when numbers of records to be pulled from point are very high. Also, inserting bulk data in one go through bulk copy classes
                //will help in improving the insertion time

                if (iRunnigRowIDForBatch == m_iBatchSize)
                {
                    if (!DbFactory.IsOracleDatabase(m_sAdminDbConnstring))
                    {
                        InsertBulkDataToClaimBalancingTable(dt);
                    }
                    else
                    {
                        InsertBulkDataToClaimBalancingTableOracle(dt);
                    }
                    dt.Clear();
                    iRunnigRowIDForBatch = 0;
                }
            }
            if (dt.Rows.Count > 0)
            {
                if (!DbFactory.IsOracleDatabase(m_sAdminDbConnstring))
                {
                    InsertBulkDataToClaimBalancingTable(dt);
                }
                else
                {
                    InsertBulkDataToClaimBalancingTableOracle(dt);
                }
                dt.Clear();
            }
        }
        //rma 36698 ends

        private StringBuilder PrpareSqlForOOB(string m_sExcludeThisMasterComp)
        {
            StringBuilder sbSQL_OOB = new();
            StringBuilder sbMasterCompNotIn = new();
            sbSQL_OOB.Append("SELECT * FROM BALANCE_RMA_POINT_OB_V ");
            if (m_sExcludeThisMasterComp != string.Empty)
            {
                string[] sArrMasterComp = m_sExcludeThisMasterComp.Split(',');
                if (sArrMasterComp != null && sArrMasterComp.Length > 0)
                {
                    for (int i = 0; i < sArrMasterComp.Length; i++)
                    {
                        if (sbMasterCompNotIn.ToString() == string.Empty)
                        {
                            sbMasterCompNotIn.Append("'" + sArrMasterComp[i] + "'");
                        }
                        else
                        {
                            sbMasterCompNotIn.Append(sbMasterCompNotIn + ",'" + sArrMasterComp[i] + "'");
                        }
                    }
                    sbSQL_OOB.Append(" WHERE P_MASTERCO NOT IN (");
                    sbSQL_OOB.Append(sbMasterCompNotIn);
                    sbSQL_OOB.Append(")");
                }
            }
            sbSQL_OOB.Append(" ORDER BY RMA_CLAIM_NUMBER,P_CLAIM_NUMBER ");

            return sbSQL_OOB;
        }
        //agaikwad start
        public void FileToDatabase(string sXMLfilePath, string sFolderPath, int m_JobId)
        {
            FileStream stream = null;
            byte[] fileData = null;
            string sZipFileName;
            string sErrorFilePath;
            string sFldPath;
            try
            {
                sFldPath = sFolderPath + "\\";
                sZipFileName = Conversion.ToDbDateTime(DateTime.Now) + ".zip";
                using var zip = new ZipFile(sFldPath + sZipFileName);
                //Add the Excel report file if any
                if (File.Exists(sXMLfilePath))
                {
                    zip.AddFile(sXMLfilePath, string.Empty);
                }
                if (sPolicySystemName == string.Empty)
                    sErrorFilePath = this.configKeys.GetValue<string>("BasePath") + "\\userdata\\Claim Balancing\\ErrorLog_ClaimBalancing.txt";
                else
                    sErrorFilePath = this.configKeys.GetValue<string>("BasePath") + "\\userdata\\Claim Balancing\\ErrorLog_" + sPolicySystemName + "_ClaimBalancing.txt";
                if (File.Exists(sErrorFilePath) && bErrorOccured)
                {
                    zip.AddFile(sErrorFilePath, string.Empty);
                }
                zip.Save(sFldPath + sZipFileName);
            }
            catch (Exception)
            {
                this.jobLogger.LogError(Globalization.GetString("Claims.Scheduler.ClaimBalancing.ZipError", this.m_iClientId, languageCode.ToString()));
                throw;
            }

            try
            {
                stream = new FileStream(sFldPath + sZipFileName, FileMode.Open, FileAccess.Read);
                fileData = new byte[stream.Length];
                stream.Read(fileData, 0, (int)stream.Length);
                stream.Close();
            }
            catch (Exception)
            {
                this.jobLogger.LogError("Error occured in reading zip file.");
                throw;
            }
            finally
            {
                stream.Close();
                stream.Dispose();
            }
            try
            {
                Console.WriteLine("0 ^*^*^ Attach file to database.");
                using (DbConnection dbConnection = DbFactory.GetDbConnection(this.connectionStringKeys.TaskManagerDataSource))
                {
                    dbConnection.Open();
                    DbCommand cmdInsert = dbConnection.CreateCommand();
                    DbParameter paramFileId = cmdInsert.CreateParameter();
                    DbParameter paramJobId = cmdInsert.CreateParameter();
                    DbParameter paramFileName = cmdInsert.CreateParameter();
                    DbParameter paramFileData = cmdInsert.CreateParameter();
                    DbParameter paramContentType = cmdInsert.CreateParameter();
                    DbParameter paramLength = cmdInsert.CreateParameter();

                    cmdInsert.CommandText = "INSERT INTO TM_JOBS_DOCUMENT " +
                        "(TM_FILE_ID, JOB_ID, FILE_NAME, FILE_DATA, CONTENT_TYPE, CONTENT_LENGTH) VALUES " +
                        "(~FileId~, ~JobId~, ~FileName~, ~FileData~, ~ContentType~, ~ContentLength~)";

                    paramFileId.Direction = ParameterDirection.Input;
                    paramFileId.Value = m_JobId;
                    paramFileId.ParameterName = "FileId";
                    paramFileId.SourceColumn = "TM_FILE_ID";
                    cmdInsert.Parameters.Add(paramFileId);

                    paramJobId.Direction = ParameterDirection.Input;
                    paramJobId.Value = m_JobId;
                    paramJobId.ParameterName = "JobId";
                    paramJobId.SourceColumn = "JOB_ID";
                    cmdInsert.Parameters.Add(paramJobId);

                    paramFileName.Direction = ParameterDirection.Input;
                    paramFileName.Value = sZipFileName;
                    paramFileName.ParameterName = "FileName";
                    paramFileName.SourceColumn = "FILE_NAME";
                    cmdInsert.Parameters.Add(paramFileName);

                    paramFileData.Direction = ParameterDirection.Input;
                    paramFileData.Value = fileData;
                    paramFileData.ParameterName = "FileData";
                    paramFileData.SourceColumn = "FILE_DATA";
                    cmdInsert.Parameters.Add(paramFileData);

                    paramContentType.Direction = ParameterDirection.Input;
                    paramContentType.Value = "";
                    paramContentType.ParameterName = "ContentType";
                    paramContentType.SourceColumn = "CONTENT_TYPE";
                    cmdInsert.Parameters.Add(paramContentType);

                    paramLength.Direction = ParameterDirection.Input;
                    paramLength.Value = fileData.Length;
                    paramLength.ParameterName = "ContentLength";
                    paramLength.SourceColumn = "CONTENT_LENGTH";
                    cmdInsert.Parameters.Add(paramLength);

                    cmdInsert.ExecuteNonQuery();

                }
                this.jobLogger.LogInformation("File attached to database successfully.");

                if (File.Exists(sFldPath + sZipFileName))
                    File.Delete(sFldPath + sZipFileName);
            }
            catch (Exception)
            {
                this.jobLogger.LogError("Error occured in saving zip file to database.");
                throw;
            }
        }

        private void GetParameters()
        {
            m_sDataSource = this.parms["datasource"];
            m_sLoginName = this.parms["loginname"];
            m_iClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);

            if (this.parms.ContainsKey("adminlogin"))
            {
                m_sAdminUserName = this.parms["adminlogin"];
            }

            if (this.parms.ContainsKey("adminpassword"))
            {
                m_sAdminPassword = this.parms["adminpassword"];
            }
            if (this.parms.ContainsKey("policysystemid"))
            {
                sPolicySystemId = this.parms["policysystemid"];
            }
            if (this.parms.ContainsKey("claimtypecode"))
            {
                m_sClaimTypeCode = this.parms["claimtypecode"];

            }
            if (this.parms.ContainsKey("jobid"))
            {
                m_iJobId = Conversion.ConvertStrToInteger(this.parms["jobid"]);

            }
            if (this.parms.ContainsKey("rowsPerSheet"))
            {
                rowsPerSheet = Conversion.ConvertStrToInteger(this.parms["rowsPerSheet"]);

            }
            if (this.parms.ContainsKey("additionalEmailId"))
            {
                sAdditionalEmailId = this.parms["additionalEmailId"];

            }
            if (this.parms.ContainsKey("showClosedClaimsInGrey"))
            {
                sShowClosedClaimsInGreyColor = this.parms["showClosedClaimsInGrey"];

            }
            if (this.parms.ContainsKey("onlyOOBSheetNoPull"))
            {
                m_sOnlyOOBSheet = this.parms["onlyOOBSheetNoPull"];

            }
            if (this.parms.ContainsKey("excludeMasterCo"))
            {
                m_sExcludeThisMasterComp = this.parms["excludeMasterCo"];

            }
        }

        private void Initalize(UserLogin p_oUserLogin)
        {
            m_sDBOUserId = p_oUserLogin.objRiskmasterDatabase.RMUserId;
            m_sDbConnstring = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
            m_objDbConnection = DbFactory.GetDbConnection(m_sDbConnstring);
            m_sDbConnstringGlobal = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
            try
            {
                m_objDbConnection.Open();
                m_objDbConnection.Close();
                this.jobLogger.LogInformation("intialize end");
            }

            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
            finally
            {
                m_objDbConnection.Close();
            }

        }

        private void SetAdminParams(string p_sAdminUserName, string p_sAdminPassword)
        {
            if (!string.IsNullOrEmpty(p_sAdminUserName) && !string.IsNullOrEmpty(p_sAdminPassword))
            {
                m_sDbConnstring = GetBaseConnectionString(m_sDbConnstring);
                m_sAdminDbConnstring = m_sDbConnstring + "UID=" + p_sAdminUserName + ";PWD=" + p_sAdminPassword + ";";

            }
            else
            {
                m_sAdminDbConnstring = m_sDbConnstring;
                m_sAdminUserName = m_sDBOUserId;
            }
        }

        private static string GetBaseConnectionString(string strConnectionString)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";
            string strMatchValue;

            //Get the Match for the string
            System.Text.RegularExpressions.Match regExMatch = Regex.Match(strConnectionString, strRegExpr, RegexOptions.IgnoreCase);
            //Get the matching value for the specified group name
            strMatchValue = regExMatch.Groups[GROUP_NAME].Value;
            return strMatchValue;
        }

        private string GetEmailByLoginName(string p_sUserName, string p_sConn)   //Ankit Start Added objAppHelper & sbErrMsg parameters
        {
            string sEmailAddr = string.Empty;
            string sSQL;
            try
            {

                sSQL = "SELECT DISTINCT EMAIL_ADDR FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_DETAILS_TABLE.USER_ID =USER_TABLE.USER_ID AND  USER_DETAILS_TABLE.LOGIN_NAME = '" + p_sUserName + "'";

                using DbReader objReader = DbFactory.GetDbReader(p_sConn, sSQL);
                if (objReader.Read())
                    sEmailAddr = objReader.GetString("EMAIL_ADDR");
            }
            catch (Exception e)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.EmailUser", this.m_iClientId, languageCode.ToString());
                sbErrMsg = sbErrMsg.Replace("*****", p_sUserName);
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(sbErrMsg);
                throw;
            }

            return sEmailAddr;
        }

        //rma 36698 starts
        private void PrepareDataForExcel(DbReader p_objRdr, string sFolderPath)
        {
            #region variable declaration
            DataTable ResultsData;
            DataTable dtSchema;
            LocalCache objcache;
            bool firstTime = true;
            var listCols = new List<DataColumn>();
            int c = 0;
            #endregion
            try
            {
                objcache = new LocalCache(m_sAdminDbConnstring, m_iClientId, configKeys, connectionStringKeys);

                #region Prepare Data Table Schema from reader
                ResultsData = new DataTable();
                dtSchema = p_objRdr.GetSchemaTable();
                #endregion

                #region Prepare Data Table from Reader and export to excel
                //free up the memory by clearing the data table once chunk of data is exported to excel
                // repopulate the data table with next set of rows and export them again in small chunks
                if (dtSchema != null)
                {
                    ResultsData.Columns.Add("Comments"); //this is a manipulated column
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        var column = new DataColumn(columnName);
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                    ResultsData.Columns.Add("DIFF_RES");//this is a manipulated column
                    ResultsData.Columns.Add("DIFF_PAY");//this is a manipulated column
                    ResultsData.Columns.Add("RowColor");//this is a manipulated column

                    //read data from reader and populate data table                   
                    while (p_objRdr.Read())
                    {
                        DataRow dataRow = ResultsData.NewRow();
                        for (int i = 0; i < listCols.Count; i++)
                        {
                            dataRow[(listCols[i])] = p_objRdr[i];
                        }
                        ResultsData.Rows.Add(dataRow);
                        c++;
                        if (c == rowsPerSheet)
                        {
                            c = 0;
                            ExportDataToExcelSheet(firstTime, sFolderPath, ResultsData, objcache);
                            ResultsData.Clear();
                            firstTime = false;
                        }
                    }

                    ExportDataToExcelSheet(firstTime, sFolderPath, ResultsData, objcache);
                    ResultsData.Clear();
                    // Call Close when done reading.
                    p_objRdr.Close();
                }
                #endregion

                #region Update Summary sheet    
                UpdateSummarySheet(objcache);
                #endregion
            }
            catch (Exception e)
            {
                sbErrMsg = "Could not export data to Excel.";
                sbErrMsg += e.Message;
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(sbErrMsg.ToString());
                throw;
            }
        }
        private void ExportDataToExcelSheet(bool bfirstTime, string sFolderPath, DataTable ResultsData, LocalCache objcache)
        {
            uint sheetId;
            try
            {

                #region  check if template file is present or not   
                CheckTemplateFilePresent(bfirstTime, sTempalteFileName, sReportFileName);
                #endregion

                using SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(sReportFileName, true);
                //Prepare "OPEN XML Excel Sheet"
                WorkbookPart workbookpart = spreadsheetDocument.WorkbookPart;
                workbookpart.Workbook ??= new Workbook();

                #region generate stylesheet
                WorkbookStylesPart stylesPart;
                if (workbookpart.WorkbookStylesPart == null)
                {
                    workbookpart.AddNewPart<WorkbookStylesPart>();
                }
                stylesPart = workbookpart.WorkbookStylesPart;
                stylesPart.Stylesheet = GenerateStyleSheet();
                stylesPart.Stylesheet.Save();
                #endregion

                #region add OOB Sheets
                WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                SheetData sheetData = new();
                worksheetPart.Worksheet = new(sheetData);

                var sheets = spreadsheetDocument.WorkbookPart.Workbook.Sheets;
                if (sheets.Elements<Sheet>().Any())
                {
                    sheetId = sheets.Elements<Sheet>().Max(s => s.SheetId.Value) + 1;////Set the new sheet id
                }
                else
                {
                    sheetId = 1;
                }

                // Append a new worksheet and associate it with the workbook.
                var sheet = new Sheet()
                {
                    Id = spreadsheetDocument.WorkbookPart.
                        GetIdOfPart(worksheetPart),
                    SheetId = sheetId,
                    Name = "OOBReport" + (sheetId - 2).ToString()
                };
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                sheets.Append(sheet);
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
                //set column width for comments, rma_claim_number and point claim number columns. rest of the columns will take default width
                SetColumnWidth(worksheetPart.Worksheet, 1, 30, false);
                SetColumnWidth(worksheetPart.Worksheet, 2, 15, false);
                SetColumnWidth(worksheetPart.Worksheet, 3, 15, false);
                #endregion

                #region  Add the header row here.
                var ExcelCell = new Cell();
                Row headerRow = AddHeaderRow(ResultsData);
                sheetData.AppendChild(headerRow);
                #endregion

                #region Prepare Excel Cell Data
                foreach (DataRow dataRow in ResultsData.Rows)
                {
                    var newExcelRow = new Row();
                    DataRow row = UpdateDataRow(dataRow, objcache); //update data table row with calculated fields                  
                    foreach (DataColumn col in ResultsData.Columns)
                    {
                        if (ExportColumnToExcel(col.ColumnName, out CellValues CellDataType))
                        {
                            ExcelCell = new Cell
                            {
                                DataType = CellDataType,
                                CellValue = new CellValue((row[col].ToString()))
                            };
                            switch (row["RowColor"].ToString())
                            {
                                case "Yellow":
                                    ExcelCell.StyleIndex = 4;
                                    break;

                                case "Red":
                                    ExcelCell.StyleIndex = 5;
                                    break;

                                case "Green":
                                    ExcelCell.StyleIndex = 6;
                                    break;
                                case "White":
                                    ExcelCell.StyleIndex = 7;
                                    break;
                                case "Grey":
                                    ExcelCell.StyleIndex = 8;
                                    break;

                                default:
                                    break;
                            }

                            newExcelRow.AppendChild(ExcelCell);
                        }
                    }
                    sheetData.AppendChild(newExcelRow);
                    iTotalRows++;
                }
                #endregion

                #region Save and close the worksheet
                workbookpart.Workbook.Save();//save the workbook
                spreadsheetDocument.Close();// Close the document.
                #endregion

                #region copy the file to history folder
                CopyFileHistoryFolder(sFolderPath);
                #endregion
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }

        private Row AddHeaderRow(DataTable ResultsData)
        {
            var headerRow = new Row();
            foreach (var column in from DataColumn column in ResultsData.Columns
                                   where CheckExportColumnToExcel(column.ColumnName)
                                   select column)
            {
                _ = new Cell();
                Cell ExcelCell = new()
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(column.ColumnName),
                    StyleIndex = 1 //bold
                };
                headerRow.AppendChild(ExcelCell);
            }

            return headerRow;
        }
        private void CopyFileHistoryFolder(string sFolderPath)
        {
            if (File.Exists(sReportFileName))
            {
                if (!Directory.Exists(string.Concat(sFolderPath, "\\History")))
                {

                    sbErrMsg = string.Concat(sFolderPath, "\\History") + " Folder not found";
                    throw new RMAppException(sbErrMsg.ToString());
                }

                File.Copy(sReportFileName, sHistoryFileName + "_" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
            }
        }
        private void CheckTemplateFilePresent(bool bfirstTime, string sTempalteFileName, string sReportFileName)
        {
            if (bfirstTime && File.Exists(sTempalteFileName))
            {
                //check if the destination report file is already present, then delete the file and copy the template file to a new report file
                if (File.Exists(sReportFileName))
                {
                    File.Delete(sReportFileName);
                }
                File.Copy(sTempalteFileName, sReportFileName);
            }
        }
        private static void SetColumnWidth(Worksheet worksheet, uint Index, DoubleValue dwidth, bool hidden = false)
        {
            DocumentFormat.OpenXml.Spreadsheet.Columns cs = worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Columns>();
            if (cs != null)
            {
                IEnumerable<DocumentFormat.OpenXml.Spreadsheet.Column> ic = cs.Elements<DocumentFormat.OpenXml.Spreadsheet.Column>().Where(r => r.Min == Index).Where(r => r.Max == Index);
                if (ic.Any())
                {
                    DocumentFormat.OpenXml.Spreadsheet.Column c = ic.First();
                    c.Width = dwidth;
                }
                else
                {
                    cs = new DocumentFormat.OpenXml.Spreadsheet.Columns();
                    DocumentFormat.OpenXml.Spreadsheet.Column c = new() { Min = Index, Max = Index, Hidden = hidden, Width = dwidth, CustomWidth = true };
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                    cs.Append(c);
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
                    worksheet.InsertAfter(cs, worksheet.GetFirstChild<SheetProperties>());
                }
            }
            else
            {
                cs = new DocumentFormat.OpenXml.Spreadsheet.Columns();
                DocumentFormat.OpenXml.Spreadsheet.Column c = new() { Min = Index, Max = Index, Hidden = hidden, Width = dwidth, CustomWidth = true };
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                cs.Append(c);
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
                worksheet.InsertAfter(cs, worksheet.GetFirstChild<SheetProperties>());
            }
        }
        private static Stylesheet GenerateStyleSheet()
        {
            return new Stylesheet(
                 new Fonts(
            new Font(                                                               // Index 0 – The default font.
                new FontSize() { Val = 11 },
                new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                new FontName() { Val = "Calibri" }),
            new Font(                                                               // Index 1 – The bold font.
                new Bold(),
                new FontSize() { Val = 11 },
                new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                new FontName() { Val = "Calibri" }),
            new Font(                                                               // Index 2 – The Italic font.
                new Italic(),
                new FontSize() { Val = 11 },
                new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                new FontName() { Val = "Calibri" }),
            new Font(                                                               // Index 2 – The Times Roman font. with 16 size
                new FontSize() { Val = 16 },
                new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                new FontName() { Val = "Times New Roman" })
        ),
                new Fills
                (
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                    new Fill(                                                          // Index 0 – The default fill.
                            new PatternFill() { PatternType = PatternValues.None }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                    new Fill(                                                           // Index 1 – The default fill of gray 125 (required)
                            new PatternFill() { PatternType = PatternValues.Gray125 }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                    new Fill(                                                           // Index 2 – The yellow fill.
                            new PatternFill(
                                                new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "FFFFFF00" } }
                                            )
                            { PatternType = PatternValues.Solid }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                     new Fill(                                                           // Index 3 – The red fill.
                            new PatternFill(
                                                new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "FF0000" } }
                                            )
                            { PatternType = PatternValues.Solid }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                     new Fill(                                                           // Index 4 – The green fill.
                            new PatternFill(
                                                new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "00EE00" } }
                                            )
                            { PatternType = PatternValues.Solid }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                      new Fill(                                                           // Index 5 – The white fill.
                            new PatternFill(
                                                new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "ffffff" } }
                                            )
                            { PatternType = PatternValues.Solid }
                            ),
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                       new Fill(                                                           // Index 6 – The grey fill.
                            new PatternFill(
                                                new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "D3D3D3" } }
                                            )
                            { PatternType = PatternValues.Solid }
                            )
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"

                ),
                new Borders(
                    new Border(                                                         // Index 0 – The default border.
                        new LeftBorder(),
                        new RightBorder(),
                        new TopBorder(),
                        new BottomBorder(),
                        new DiagonalBorder()),
                    new Border(                                                         // Index 1 – Applies a Left, Right, Top, Bottom border to a cell
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                        new LeftBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                        new RightBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                        new TopBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
                        new BottomBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"
                        new DiagonalBorder())
                ),
                new CellFormats(
                    new CellFormat() { FontId = 0, FillId = 0, BorderId = 0 },                         
                    new CellFormat() { FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true },       // Index 1 – Bold 
                    new CellFormat() { FontId = 2, FillId = 0, BorderId = 0, ApplyFont = true, ApplyBorder = true },       // Index 2 – Italic
                    new CellFormat() { FontId = 3, FillId = 0, BorderId = 0, ApplyFont = true, ApplyBorder = true },       // Index 3 – Times Roman
                    new CellFormat() { FontId = 0, FillId = 2, BorderId = 1, ApplyFill = true, ApplyBorder = true },       // Index 4 – Yellow Fill
                    new CellFormat() { FontId = 0, FillId = 3, BorderId = 1, ApplyFill = true, ApplyBorder = true },       // Index 5 – red Fill
                    new CellFormat() { FontId = 0, FillId = 4, BorderId = 1, ApplyFill = true, ApplyBorder = true },       // Index 6 – green Fill
                    new CellFormat() { FontId = 0, FillId = 5, BorderId = 1, ApplyFill = true, ApplyBorder = true },       // Index 7 – white Fill
                    new CellFormat() { FontId = 0, FillId = 6, BorderId = 1, ApplyFill = true, ApplyBorder = true },       // Index 8 – grey Fill
                    new CellFormat() { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true }     // Index 9 – Border

                )
            );
        }
        private bool ExportColumnToExcel(string sColName, out CellValues CellDataType)
        {
            bool bResult = false;
            try
            {
                CellDataType = CellValues.String;
                switch (sColName)
                {
                    case "Comments":
                    case "RMA_CLAIM_NUMBER":
                    case "P_CLAIM_NUMBER":
                    case "CLAIM_OFFICE":
                    case "P_CLAIMTYPE":
                    case "P_CLAIM STATUS":
                    case "P_LOSSDTE":
                    case "RMA_CLAIMTYPE":
                    case "RMA_CLAIM_STATUS":
                    case "RMA_PARENT_RES_TYPE":
                    case "P_LOSSCODE":
                    case "RMA_LOSS_CODE":
                    case "P_CURRENCY":
                    case "CURRENCY":
                    case "RowColor":
                    case "RMA_RC_ROW_ID":
                        CellDataType = CellValues.String;
                        bResult = true;
                        break;
                    case "P_CLMTSEQ":
                    case "P_POLCOVSEQ":
                    case "P_RESVNO":
                    case "RMA_PAID_TOTAL":
                    case "RMA_CURRESV":
                    case "RMA_PEND_PAY":
                    case "RMA_PEND_RESERVE":
                    case "RMA_HOLD_RESERVE":
                    case "P_CURRESV":
                    case "P_PAID_TOTAL":
                    case "DIFF_PAY":
                    case "DIFF_RES":
                        CellDataType = CellValues.Number;
                        bResult = true;
                        break;
                }
                return bResult;
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }
        private bool CheckExportColumnToExcel(string sColName)
        {

            bool bResult = false;
            try
            {
                switch (sColName)
                {
                    case "Comments":
                    case "RMA_CLAIM_NUMBER":
                    case "P_CLAIM_NUMBER":
                    case "CLAIM_OFFICE":
                    case "P_CLAIMTYPE":
                    case "P_CLAIM STATUS":
                    case "P_LOSSDTE":
                    case "RMA_CLAIMTYPE":
                    case "RMA_CLAIM_STATUS":
                    case "RMA_PARENT_RES_TYPE":
                    case "P_LOSSCODE":
                    case "RMA_LOSS_CODE":
                    case "P_CURRENCY":
                    case "CURRENCY":
                    case "RowColor":
                    case "RMA_RC_ROW_ID":
                        bResult = true;
                        break;
                    case "P_CLMTSEQ":
                    case "P_POLCOVSEQ":
                    case "P_RESVNO":
                    case "RMA_PAID_TOTAL":
                    case "RMA_CURRESV":
                    case "RMA_PEND_PAY":
                    case "RMA_PEND_RESERVE":
                    case "RMA_HOLD_RESERVE":
                    case "P_CURRESV":
                    case "P_PAID_TOTAL":
                    case "DIFF_PAY":
                    case "DIFF_RES":
                        bResult = true;
                        break;
                }
                return bResult;
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }
        private DataRow UpdateDataRow(DataRow row, LocalCache objcache)
        {
            try
            {
                #region variable declaration for Preparing Excel Data
                string sCommentsText = string.Empty;
                double dDiffPay = 0;
                double dDiffRes = 0;
                string sParentResType = string.Empty;
                double dPointCurResv = 0;
                double dDiffResWithCollectionInResvBal = 0;
                string sPointClaimNumber = string.Empty;
                string sRMAClaimNumber = string.Empty;
                double dRMACurResv = 0;
                bool bIsRecordNeverUploadedToPoint = false;
                string sPointClaimStatus = string.Empty;
                string sRMAClaimStatus = string.Empty;
                double dRMAPendReserve = 0;
                double dRMAHoldReserve = 0;
                double dRMAPendPay = 0;
                string sLossDate = "";
                string sRowColor = "";
                bool bRowColorDecided = false;
                double dRMAPaidTotal = 0;
                double dPointPaidTotal = 0; 
                #endregion

                dRMAPendPay = Conversion.ConvertObjToDouble(row["RMA_PEND_PAY"], m_iClientId);//sonali
                dRMAPaidTotal = Conversion.ConvertObjToDouble(row["RMA_PAID_TOTAL"], m_iClientId);
                dPointPaidTotal = Conversion.ConvertObjToDouble(row["P_PAID_TOTAL"], m_iClientId);
                dDiffPay = dRMAPaidTotal - dRMAPendPay - dPointPaidTotal;
                sParentResType = Conversion.ConvertObjToStr(row["PARENT_RES_TYPE"]);
                dDiffPay = Math.Round(dDiffPay, 2);
                dPointCurResv = Conversion.ConvertObjToDouble(row["P_CURRESV"], m_iClientId);
                dRMACurResv = Conversion.ConvertObjToDouble(row["RMA_CURRESV"], m_iClientId);
                sPointClaimStatus = Conversion.ConvertObjToStr(row["P_CLAIMSTATUS"]);
                sRMAClaimNumber = Conversion.ConvertObjToStr(row["RMA_CLAIM_NUMBER"]);
                sPointClaimNumber = Conversion.ConvertObjToStr(row["P_CLAIM_NUMBER"]);
                dRMAPendReserve = Conversion.ConvertObjToDouble(row["RMA_PEND_RESERVE"], m_iClientId);
                dRMAHoldReserve = Conversion.ConvertObjToDouble(row["RMA_HOLD_RESERVE"], m_iClientId);

                CalculatePayAndReserve(row, ref dDiffPay, ref dDiffRes, ref bIsRecordNeverUploadedToPoint, ref dDiffResWithCollectionInResvBal);

                #region get comments text
                sCommentsText = GetCommentsText(bIsRecordNeverUploadedToPoint, sParentResType, dDiffResWithCollectionInResvBal, dDiffRes, dPointCurResv, dRMACurResv);
                #endregion

                #region get row color
                bIsRecordNeverUploadedToPoint = GetRecordNeverUploadedToPoint(sPointClaimNumber, dRMAPendReserve, dRMAHoldReserve, dRMAPendPay);
                if (bIsRecordNeverUploadedToPoint)
                {
                    sRowColor = "White";
                    iTotalWhiteRows++;//white row.comment is already defined above
                }
                else
                {
                    if (sShowClosedClaimsInGreyColor.ToUpper() == "TRUE" && (string.IsNullOrEmpty(sRMAClaimNumber) && (sPointClaimStatus == "C")) || (objcache.GetShortCode(objcache.GetRelatedCodeId(objcache.GetCodeId(sRMAClaimStatus, "CLAIM_STATUS"))) == "C"))
                    {
                        sRowColor = "Grey";
                        bRowColorDecided = true;
                        iTotalGreyRows++;
                    }

                    if (!bRowColorDecided && (string.IsNullOrEmpty(sRMAClaimNumber) || string.IsNullOrEmpty(sPointClaimNumber)))
                    {
                        sRowColor = "Green";//Green, record is not mapped between rma and point
                        iTotalGreenRows++;
                    }
                    else if (!bRowColorDecided)
                    {
                        GetRowColor(dDiffPay, dDiffRes, ref bRowColorDecided, ref sRowColor, ref iTotalRedRows, ref sCommentsText);
                        //row color is not decided yet    
                    }
                }
                #endregion

                #region Get Loss Date in Proper format
                sLossDate = Conversion.GetDate(ConvertPointDateToRMA(Conversion.ConvertObjToStr(row["P_LOSSDTE"])));
                #endregion

                #region Update Data Row
                row["DIFF_PAY"] = dDiffPay;
                row["DIFF_RES"] = dDiffRes;
                row["Comments"] = sCommentsText;
                row["RowColor"] = sRowColor;
                row["P_LOSSDTE"] = sLossDate;
                #endregion

                return row;
            }
            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
        }

        private bool GetRecordNeverUploadedToPoint(string sPointClaimNumber, double dRMAPendReserve, double dRMAHoldReserve, double dRMAPendPay)
        {

            if (sPointClaimNumber == string.Empty && (dRMAPendReserve != 0 || dRMAHoldReserve != 0 || dRMAPendPay != 0))
            {
                //first check if a reserve is not uploaded to point. if point claim number is empty, we will assume that the record is not uploaded to point                                    
                return true;
            }
            return false;
        }
        private void CalculatePayAndReserve(DataRow row, ref double dDiffPay, ref double dDiffRes, ref bool bIsRecordNeverUploadedToPoint, ref double dDiffResWithCollectionInResvBal)
        {
            double dSumRes;
            double dPointCurResv;
            string sPointClaimNumber;
            double dRMACurResv;
            double dRMAPendReserve;
            double dRMAHoldReserve;
            double dRMAPendPay;
            double dRMAPaidTotal;
            double dPointPaidTotal;
            double dRMACollectionTotal = 0;
            #region calculate diff pay
            //RMA_PAID_TOTAL is paid total if collection is 0 ,RMA_PAID_TOTAL is collection total if payment is 0, RMA_PAID_TOTAL is payment - collection total if both are not 0
            dRMAPendPay = Conversion.ConvertObjToDouble(row["RMA_PEND_PAY"], m_iClientId);//sonali
            dRMAPaidTotal = Conversion.ConvertObjToDouble(row["RMA_PAID_TOTAL"], m_iClientId);
            dPointPaidTotal = Conversion.ConvertObjToDouble(row["P_PAID_TOTAL"], m_iClientId);
            dDiffPay = dRMAPaidTotal - dRMAPendPay - dPointPaidTotal;
            dDiffPay = Math.Round(dDiffPay, 2);
            #endregion

            #region calculate diff resv
            dSumRes = Conversion.ConvertObjToDouble(row["SUMRESV"], m_iClientId);
            dPointCurResv = Conversion.ConvertObjToDouble(row["P_CURRESV"], m_iClientId);
            dRMACurResv = Conversion.ConvertObjToDouble(row["RMA_CURRESV"], m_iClientId);
            sPointClaimNumber = Conversion.ConvertObjToStr(row["P_CLAIM_NUMBER"]);
            dRMAPendReserve = Conversion.ConvertObjToDouble(row["RMA_PEND_RESERVE"], m_iClientId);
            dRMAHoldReserve = Conversion.ConvertObjToDouble(row["RMA_HOLD_RESERVE"], m_iClientId);
            if (sPointClaimNumber == string.Empty && (dRMAPendReserve != 0 || dRMAHoldReserve != 0 || dRMAPendPay != 0))
            {
                //first check if a reserve is not uploaded to point. if point claim number is empty, we will assume that the record is not uploaded to point                    
                dDiffPay = 0;
                dDiffRes = 0;
                bIsRecordNeverUploadedToPoint = true;
            }
            else if (dSumRes == 0)// Reserves sums up to 0 for recovery reserves
            {// we don't process RMA_PEND_PAY to compute reserve difference of recovery reserves.
                dDiffRes = dRMACurResv - dRMAPendReserve - dRMAHoldReserve - dPointCurResv;
                dDiffRes = Math.Round(dDiffRes, 2);
                //CALCULATE diff reserve by including collection amount in reserve balance
                dDiffResWithCollectionInResvBal = dRMACurResv + dRMACollectionTotal - dRMAPendReserve - dRMAHoldReserve - dPointCurResv;
                dDiffResWithCollectionInResvBal = Math.Round(dDiffResWithCollectionInResvBal, 2);
            }
            else
            {
                dDiffRes = dRMACurResv + dRMAPendPay - dRMAPendReserve - dRMAHoldReserve - dPointCurResv;
                dDiffRes = Math.Round(dDiffRes, 2);
                //CALCULATE diff reserve by including collection amount in reserve balance
                dDiffResWithCollectionInResvBal = dRMACurResv + dRMACollectionTotal + dRMAPendPay - dRMAPendReserve - dRMAHoldReserve - dPointCurResv;
                dDiffResWithCollectionInResvBal = Math.Round(dDiffResWithCollectionInResvBal, 2);
            }
            #endregion

        }
        private string GetCommentsText(bool bIsRecordNeverUploadedToPoint, string sParentResType, double dDiffResWithCollectionInResvBal, double dDiffRes, double dPointCurResv, double dRMACurResv)
        {
            string sCommentsText;
            if (bIsRecordNeverUploadedToPoint)
                sCommentsText = "This claim has pending reserves/payments that are never uploaded to point.";
            else if (dDiffRes != 0.0 && dDiffResWithCollectionInResvBal == 0.0)
            {
                sCommentsText = "This reserve might be OOB because collections were not added up in reserve balance as the LOB setting \"Calculate Reserve Balance in Collections\" was not enabled in RMA.";
            }
            //if reserves are closed and reserve balance is zero in RMA and not in POINT or if reserve balance is zero in point and not in rma, then it might be 
            //possible that the after save scripts were not run and therefor the reserve is OOB
            else if ((sParentResType == "C" && dDiffRes != 0.0 && dPointCurResv == 0 && dRMACurResv != 0) || (sParentResType == "C" && dDiffRes != 0.0 && dPointCurResv != 0 && dRMACurResv == 0))
            {
                sCommentsText = "This reserve is OOB because the reserve is closed and the after save scripts were not run to make the reserve amounts zero.";
            }
            else
                sCommentsText = string.Empty;

            return sCommentsText;
        }
        private void GetRowColor(double dDiffPay, double dDiffRes, ref bool bRowColorDecided, ref string sRowColor, ref int iTotalRedRows, ref string sCommentsText)
        {
            sCommentsText = "";
            iTotalRedRows = 0;
            if (dDiffPay != 0.0)
            {
                bRowColorDecided = true;
                sRowColor = "Red";//if payment id OOB ,red color
                iTotalRedRows++;
            }
            else if (dDiffRes != 0.0)
            {
                //range.Interior.ColorIndex = iColorIndexYellow; //if reserves are OOB, yellow color
                bRowColorDecided = true;
                sRowColor = "Yellow";
                iTotalYellowRows++;
            }
            else
            {
                //white row, claim record exists on both rma and point but rma has some pending transactions and the record will be balanced when it will be uploaded to point
                sCommentsText = "RMA has pending reserves/payments.";
                bRowColorDecided = true;
                sRowColor = "White";
                iTotalWhiteRows++;
            }
        }
        private void UpdateSummarySheet(LocalCache objcache)
        {
            try
            {
                using SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(sReportFileName, true);
                //Prepare "OPEN XML Excel Sheet"
                WorkbookPart workbookpart = spreadSheet.WorkbookPart;
                WorksheetPart worksheetPart = GetWorksheetPartByName(spreadSheet, "Summary");
                string sDateOfClaim = "";
                string sClaimType = "";
                if (worksheetPart != null)
                {

                    #region get date of loss value
                    if (m_sDateofClaim == "0")
                        sDateOfClaim = "Not Specified";
                    else
                        sDateOfClaim = Conversion.GetDate(m_sDateofClaim);
                    #endregion

                    #region get claim type value
                    if (m_sClaimTypeCode == "0")
                        sClaimType = "Not Specified";
                    else
                    {
                        string sShortcode = string.Empty;
                        string sDesc = string.Empty;
                        objcache.GetCodeInfo(Conversion.CastToType<int>(m_sClaimTypeCode, out bool bout), ref sShortcode, ref sDesc);
                        sClaimType = sShortcode + "-" + sDesc;
                    }
                    #endregion

                    #region Update Cell Values

                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 3, m_sDataSource);//update dsn name
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 4, m_sLoginName);//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 5, sPolicySystemName);//update dsn name               
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 6, sDateOfClaim);//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 7, sClaimType);//update dsn name
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 8, m_sExcludeThisMasterComp);//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 10, iTotalRows.ToString());//update dsn name
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 11, iTotalWhiteRows.ToString());//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 12, iTotalRedRows.ToString());//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 13, iTotalYellowRows.ToString());//update Report Run By User
                    GetAndUpdateCell(worksheetPart.Worksheet, "B", 14, iTotalGreenRows.ToString());//update Report Run By User
                    if (sShowClosedClaimsInGreyColor.ToUpper() == "TRUE")
                    {
                        GetAndUpdateCell(worksheetPart.Worksheet, "B", 12, iTotalGreyRows.ToString());//update Report Run By User
                    }
                    #endregion

                    #region Save and close the worksheet
                    workbookpart.Workbook.Save();//save the workbook
                    spreadSheet.Close();// Close the document.
                    #endregion
                }
            }
            catch (Exception e)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.UpdateSheet", this.m_iClientId
                    , languageCode.ToString());
                sbErrMsg += e.Message;
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(sbErrMsg);
                throw;
            }
        }
        private void GetAndUpdateCell(Worksheet worksheet, string columnName, uint rowIndex, string sCellValue)
        {
            Cell cell = null;
            Row row = GetRow(worksheet, rowIndex);
            if (row == null)
                return;
            try
            {
                cell = row.Elements<Cell>().First(c => string.Compare(c.CellReference.Value, columnName + rowIndex, true) == 0);
                cell.DataType = CellValues.String;
                cell.CellValue = new CellValue(sCellValue);
            }
            catch (Exception)
            {
                //do nothing
            }
            if (cell == null)
            {
                cell = new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(sCellValue)
                };
                row.AppendChild(cell);
            }
        }
        private static Row GetRow(Worksheet worksheet, uint rowIndex)
        {
            return worksheet.GetFirstChild<SheetData>().Elements<Row>().First(r => r.RowIndex == rowIndex);
        }
        private static WorksheetPart GetWorksheetPartByName(SpreadsheetDocument document, string sheetName)
        {
            IEnumerable<Sheet> sheets = document.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>().Where(s => s.Name == sheetName);

            if (!sheets.Any())
            {
                // The specified worksheet does not exist.
                return null;
            }
            string relationshipId = sheets.First().Id.Value;
            WorksheetPart worksheetPart = (WorksheetPart)
                 document.WorkbookPart.GetPartById(relationshipId);
            return worksheetPart;

        }
        //rma 36698 ends

        private string GetPolicySystemClaimTypeShortCode(LocalCache objCache)
        {
            string p_sClaimTypeShortCode = "";
            if (string.IsNullOrEmpty(m_sClaimTypeCode) && m_sClaimTypeCode != "0")
            {
                PolicySystemInterface obj;
                string sException = string.Empty;
                try
                {
                    obj = new PolicySystemInterface(m_sAdminDbConnstring, m_iClientId, configKeys, connectionStringKeys);
                    sException = Globalization.GetString("Claims.Scheduler.ClaimBalancing.ClaimBalancingMapping", this.m_iClientId, languageCode.ToString());
                    int iPSCodeID = obj.GetPSMappedCodeIDFromRMXCodeId(Conversion.CastToType<int>(m_sClaimTypeCode, out bool bReturn), "CLAIM_TYPE", sException, sPolicySystemId);
                    if (iPSCodeID != 0)
                        p_sClaimTypeShortCode = objCache.GetShortCode(iPSCodeID);
                }
                catch (Exception)
                {
                    this.jobLogger.LogError(sException);

                    throw new RMAppException(sException);
                }
            }
            return p_sClaimTypeShortCode;
        }
        private void GetPointConnStr()   //Ankit Start Added objAppHelper & sbErrMsg parameters
        {
            PolicySystemInterface objManager;
            sbErrMsg = string.Empty;
            try
            {
                objManager = new PolicySystemInterface(m_sAdminDbConnstring, m_iClientId, configKeys, connectionStringKeys);
                string[] sDSNDetails = null;
                objManager.GetPolicyDSNDetails(ref sDSNDetails, Conversion.ConvertStrToInteger(sPolicySystemId));

                sPTConnectionStr = sDSNDetails[7];
                if (sPTConnectionStr == string.Empty)
                {
                    sbErrMsg = "Failed to connect to POINT. Please provide POINT connecion details through RMA Policy system setup";
                    this.jobLogger.LogInformation(sbErrMsg);
                    throw new RMAppException(sbErrMsg);
                }

            }
            catch (Exception e)
            {
                sbErrMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.PointError", this.m_iClientId, languageCode.ToString());

                sbErrMsg += e.Message;
                WriteErrorToFile(sbErrMsg, e);
                this.jobLogger.LogError(sbErrMsg);
                //Ankit End
                throw;
            }
        }

        private string GetPolicySystemName()   //Ankit Start Added objAppHelper & sbErrMsg parameters
        {
            string sbErrorMsg;
            try
            {
                sPolicySystemName = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sAdminDbConnstring, "SELECT POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + sPolicySystemId));

                if (sPolicySystemName == string.Empty)
                {
                    sbErrorMsg = "Policy system name can not be blank. Please provide valid poliy system ID.";
                    this.jobLogger.LogError(sbErrMsg);
                    throw new RMAppException(sbErrMsg);
                }
            }
            catch (Exception e)
            {
                sbErrorMsg = Globalization.GetString("Claims.Scheduler.ClaimBalancing.PolicyNotFound", this.m_iClientId, languageCode.ToString());
                sbErrorMsg += e.Message;
                WriteErrorToFile(sbErrorMsg, e);
                this.jobLogger.LogError(e, sbErrorMsg);
                //Ankit End
                throw;
            }
            return sPolicySystemName;
        }


        public void WriteErrorToFile(string sErrorMsg, Exception ex)
        {
            try
            {
                bErrorOccured = true;
                string sFldPath;
                sFldPath = this.configKeys.GetValue<string>("BasePath") + "\\userdata\\Claim Balancing\\";
                string sFileName = string.Empty;

                if (!Directory.Exists(sFldPath))
                    Directory.CreateDirectory(sFldPath);

                if (sPolicySystemName == string.Empty)
                    sFileName = "\\ErrorLog_ClaimBalancing.txt";
                else
                    sFileName = "\\ErrorLog_" + sPolicySystemName + "_ClaimBalancing.txt";
                string scompletePath = sFldPath + sFileName;
                StringBuilder lines = new();
                StackTrace st = new(ex, true);

                StackFrame frame = st.GetFrame(0);
                lines.AppendLine("Error Occured On : " + System.DateTime.Now.ToShortDateString() + " " + System.DateTime.Now.ToShortTimeString());
                lines.AppendLine("Error Log :");
                lines.AppendLine("File Name : " + frame.GetFileName());
                lines.AppendLine("Method Name : " + frame.GetMethod().Name);
                lines.AppendLine("Line Number : " + frame.GetFileLineNumber().ToString());
                lines.AppendLine("Detailed Error Message : " + sErrorMsg);
                lines.AppendLine("---------------------------------------------------------------------");
                lines.AppendLine("     ");
                File.AppendAllText(scompletePath, lines.ToString());
            }
            catch (Exception)
            {
                //do nothing
            }
        }


        private static string ConvertYearToPoint(string strPointYr)
        {
            string strTemp;
            if (string.Equals(strPointYr[..1], "2")) 
                strTemp = "1" + strPointYr.Substring(2, 2);
            else
                strTemp = "0" + strPointYr.Substring(2, 2);

            return strTemp;
        }

        private void FileNamePath()
        {
            string sException;
            sFolderPath = this.configKeys.GetValue<string>("BasePath") + "\\userdata\\Claim Balancing";
            //rma 36698 starts
            sTempalteFileName = sFolderPath + "\\ClaimBalancing_Template.xlsx";
            sReportFileName = sFolderPath + "\\" + sPolicySystemName + "_ClaimBalancing.xlsx";
            sHistoryFileName = sFolderPath + "\\History\\" + sPolicySystemName + "_ClaimBalancing";
            if (!File.Exists(sTempalteFileName))
            {
                sException = Globalization.GetString("Claims.Scheduler.ClaimBalancing.TemplateFile", this.m_iClientId, languageCode.ToString());
                throw new RMAppException(sException);
            }
        }
        private string ConvertDateToPoint(string strPointYYYYMMDD)
        {
            string sYYYY;
            string sCYY;
            string sReturnString = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(strPointYYYYMMDD))
                {
                    if (Conversion.GetDate(strPointYYYYMMDD) == string.Empty)
                        throw new RMAppException();
                    sYYYY = strPointYYYYMMDD[..4];
                    sCYY = ConvertYearToPoint(sYYYY);
                    sReturnString = sCYY + strPointYYYYMMDD[^4..];
                }
            }
            catch (Exception)
            {
                this.jobLogger.LogError("Invalid input parameter : Date of Loss. Date should be in YYYYMMDD format.");
                throw new RMAppException("Invalid input parameter : Date of Loss. Date should be in YYYYMMDD format.");
            }
            return sReturnString;
        }

        private static string ConvertPointDateToRMA(string sPointYYMMDD)
        {
            string strTemp = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(sPointYYMMDD))
                {
                    if (string.Equals(sPointYYMMDD[..1], "1"))
                        strTemp = "20" + sPointYYMMDD.Substring(1, 2);
                    else
                        strTemp = "19" + sPointYYMMDD.Substring(1, 2);

                    strTemp += sPointYYMMDD[3..];
                }
            }
            catch (Exception)
            {
                //if point loss date is not in correct format then we will return it as it is
                strTemp = sPointYYMMDD;
            }
            return strTemp;
        }

    }
}