namespace Claims.Scheduler.AdjusterTransfer
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Claims.Cache;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Enyim.Caching;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Claims.Scheduler.AdjusterTransfer.Service;
    using Claims.Scheduler.AdjusterTransfer.Models;
    using Claims.Scheduler.AdjusterTransfer.Interface;
    using Claims.Security.Encryption;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text.Json;
    using Newtonsoft.Json.Linq;
    using Microsoft.IdentityModel.Tokens;
    public class AdjusterTransfer
    {
        #region variable declaration
        private readonly IConfiguration configKeys;
        private readonly Dictionary<string, string> parms;
        private string m_sDataSource = string.Empty;
        private string m_sLoginName = string.Empty;
        private string m_sAdminUserName = string.Empty;
        private string m_pass = string.Empty;
        private string m_sAdminPassword = string.Empty;
        private string m_sDbConnstring = string.Empty;
        private string m_sDbConnstringGlobal = string.Empty;
        private string m_sAdminDbConnstring = string.Empty;
        private string m_sDBOUserId = string.Empty;
        private DbConnection m_objDbConnection = null;
        private DbConnection m_objSecDbConnection = null;
        private DbConnection m_objDbConnectionGlobal = null;
        private string m_curAdjClaimKey = string.Empty;
        private int m_iJobId;
        private string m_arrSelectedClaims = string.Empty;
        private string m_openDiaryFlag = string.Empty;
        private string m_closeDiaryFlag = string.Empty;
        private string m_eventDiaryFlag = string.Empty;
        private int m_iClientId = 0;
        private string m_sFutureAdjId = string.Empty;
        int languageCode = 1033;
        public readonly string Baseurl;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly ILogger jobLogger;
        #endregion
        public AdjusterTransfer(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {

            this.parms = parms;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStrings;
            this.jobLogger = logger;
            this.Baseurl= configKeys.GetValue<string>("RiskmasterAPI");
        }
        public string Execute()
        {

        #region variable declaration
        UserLogin m_objUserLogin;
            #endregion
            try
            {

        int args = (this.parms == null) ? 0 : this.parms.Count;
                if (args > 0)
                {
                    this.jobLogger.LogInformation("Adjuster Transfer Started");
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

                    OpenAdminDbConnection();
                    TransferNewAdjusters(m_objUserLogin);
                    jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.AdjusterTramsfer.ProcessCompleted", this.m_iClientId, languageCode.ToString()));
                    jobLogger.LogError("job is ended");
                    return "success";
                }
            }
            catch (Exception ex)
            {
             FormatAndDisplayExcMsg(ex.Message);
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
                    m_objSecDbConnection.Dispose();
                }

                if (m_objDbConnectionGlobal != null)
                {
                    m_objDbConnectionGlobal.Close();
                    m_objDbConnectionGlobal.Dispose();
                }

            }
            return "success";

        }
        private void OpenAdminDbConnection()
        {
            m_objDbConnection = DbFactory.GetDbConnection(m_sAdminDbConnstring);
            m_objDbConnectionGlobal = DbFactory.GetDbConnection(m_sDbConnstringGlobal);
            m_objDbConnectionGlobal.Open();
            m_objDbConnection.Open();
            m_objSecDbConnection = DbFactory.GetDbConnection(connectionStringKeys.RMXSecurity);
            m_objSecDbConnection.Open();
        }
        private void GetParameters()
        {
            m_sDataSource = this.parms["datasource"];
            m_sLoginName = this.parms["loginname"];
            m_pass = this.parms["password"];
            m_iClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);
            if (this.parms.ContainsKey("adminlogin"))
            {
                m_sAdminUserName = this.parms["adminlogin"];
            }
            if (this.parms.ContainsKey("adminpassword"))
            {
                m_sAdminPassword = this.parms["adminpassword"];
            }
            if (this.parms.ContainsKey("SelectedClaims"))
            {
                m_arrSelectedClaims = this.parms["SelectedClaims"];
            }
            if (this.parms.ContainsKey("curAdjClaimKey"))
            {
                m_curAdjClaimKey = this.parms["curAdjClaimKey"];
            }
            if (this.parms.ContainsKey("jobid"))
            {
                m_iJobId = Conversion.ConvertStrToInteger(this.parms["jobid"]);
            }
            if (this.parms.ContainsKey("FutureAdjId"))
            {
                m_sFutureAdjId = this.parms["FutureAdjId"];
            }
            if (this.parms.ContainsKey("openDiaryFlag"))
            {
                m_openDiaryFlag =this.parms["openDiaryFlag"];
            }
            if (this.parms.ContainsKey("closeDiaryFlag"))
            {
                m_closeDiaryFlag = this.parms["closeDiaryFlag"];
            }
            if (this.parms.ContainsKey("eventDiaryFlag"))
            {
                m_eventDiaryFlag = this.parms["eventDiaryFlag"];
            }
        }
        private static string GetBaseConnectionString(string strConnectionString)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";
            string strMatchValue;
            System.Text.RegularExpressions.Match regExMatch = Regex.Match(strConnectionString, strRegExpr, RegexOptions.IgnoreCase);
            strMatchValue = regExMatch.Groups[GROUP_NAME].Value;
            return strMatchValue;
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
        public void TransferNewAdjusters(UserLogin objUserLogin)
        {
            string sUser = objUserLogin.LoginName;
            
           IRiskmasterApiCall claimservice = new RiskmasterApiService();
            try
            {
                var timeout = configKeys.GetValue<string>("HTTPClientTimeOut");
                JwtAuthparamenter jwtParms = new JwtAuthparamenter();
                jwtParms.ClientId = RMCryptography.EncryptString(Conversion.ConvertObjToStr(m_iClientId));
                jwtParms.DsnName = m_sDataSource;
                jwtParms.UserName = sUser;
                jwtParms.Password = m_pass;
                jwtParms.LanguageCode = Conversion.ConvertObjToStr(languageCode);
                jwtParms.RiskmasterBaseUrl = Baseurl;
                jwtParms.TimeOut = Convert.ToDouble(string.IsNullOrEmpty(timeout) ? "55" :timeout);
                var ClaimUpdateModel = new ClaimUpdateModel
                    {
                    claimIds = m_arrSelectedClaims,
                    curAdjClaimKey = m_curAdjClaimKey,
                    futureAdjusterId = Conversion.ConvertObjToStr(m_sFutureAdjId),
                    trnsfrOpnDiaries = m_openDiaryFlag,
                    trnsfrCloseDiaries= m_closeDiaryFlag,
                    trnsfrEventDiaries=m_eventDiaryFlag,
                    IsfromTask = true
                };
               var token =JwtAuthToken.GetRMAJWT(jwtParms, jobLogger);
                string surl = "claimTools/updateclaimconfiguration";
           var objresponse=claimservice.CallRiskmasterAPI(surl,"POST",ClaimUpdateModel,token,Baseurl,m_iClientId);
                var responseinformation = JsonSerializer.Deserialize<FileAttach>(objresponse);
                FormatAndDisplayExcMsg(responseinformation.messageApi);
                AttachTmfiles(claimservice, responseinformation.fileName, token);
            }
            catch (Exception ex)
            {
                FormatAndDisplayExcMsg(ex.Message);
                throw;
            }
        }
        private void AttachTmfiles(IRiskmasterApiCall claimservice,string fileName, string token)
        {
            string url = "taskmanager/logs";
            var rmConfigurator = new RMConfigurator(this.configKeys);
            string val = "\\";
            string filePath = rmConfigurator.TempPath+val;
            List<TaskManagerLogsModel> listTaskManagerLogsModel = new List<TaskManagerLogsModel>();
        
            if (!string.IsNullOrEmpty(fileName))
            {
              
                var TaskManagerLogsModels = new TaskManagerLogsModel
                {
                    FileExtension = fileName.Split(".")[1],
                    FileContent = Convert.ToBase64String(File.ReadAllBytes(filePath + fileName)),
                    FileName = fileName.Split(".")[0],
                    JobId = m_iJobId
                };
                listTaskManagerLogsModel.Add(TaskManagerLogsModels);
            }
            claimservice.CallRiskmasterAPI(url, "POST", listTaskManagerLogsModel, token, Baseurl, m_iClientId);
        
        }
        private void FormatAndDisplayExcMsg(string smsg)

        {
            if (!string.IsNullOrEmpty(smsg))
            {
            string[] sMsgArray = smsg.Split('\n');

            int iLengthofArray = sMsgArray.Length;

            for (int i = 0; i < iLengthofArray; i++)

            {

                this.jobLogger.LogError(sMsgArray[i].Replace("'", "").Replace("-", " "));

            }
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
                FormatAndDisplayExcMsg(ex.Message);
                throw;
            }
            finally
            {
                m_objDbConnection.Close();
            }
        }
    }
}
