namespace Claims.Scheduler.Ivans
{
    using Claims.Cache;
    using Claims.Common;    
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;    
    using System.ComponentModel;
    using System.Text;

    public class Ivans
    {
        
        private readonly Dictionary<string, string> parms;
        private readonly ILogger jobLogger;
        private readonly IConfiguration configKeys;
        private string m_sDataSource = string.Empty;
        private string m_sLoginName = string.Empty;
        private int iClientId = default;
        private int iOptionSetId = default;
        private int iJobid = default;
        private readonly ConnectionStrings connectionStringKeys;
        UserLogin? oUserLogin;

        private string GlobalString(string resourceKey) => $" {Globalization.GetString(resourceKey, iClientId, oUserLogin?.objUser.NlsCode.ToString())} ";

        public Ivans(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.jobLogger = logger;
            this.connectionStringKeys = connectionStrings;
            this.configKeys = configuration;
            jobLogger.LogInformation("Temp Log {Message}", "Job Execution Started");

        }

        /// <summary>
        /// Get Parameters.
        /// </summary>
        private void GetParameters()
        {
            m_sDataSource = this.parms["dsn"];
            m_sLoginName = this.parms["username"];
            iOptionSetId = Conversion.ConvertStrToInteger(this.parms["optionsetid"]);
            iClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);
            iJobid = Conversion.ConvertStrToInteger(this.parms["jobid"]);

        }
        /// <summary>
        /// Main Method to envoke.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        public string Execute()
        {
            jobLogger.LogInformation("Temp Log {Message}", "Under Execution Method");
            int argCount = (this.parms == null) ? 0 : this.parms.Count;
            int languageCode;
            string Response;
            if (argCount > 0)
            {
                GetParameters();
                oUserLogin = new UserLogin(m_sLoginName, m_sDataSource, iClientId, configKeys, connectionStringKeys);
                languageCode = oUserLogin.objUser.NlsCode;
                if (oUserLogin.DatabaseId <= 0)
                {
                    throw new RMAppException(Globalization.GetString("Claims.Scheduler.Ivans.AuthenticationFailure", iClientId, languageCode.ToString()));
                }
            }
            jobLogger.LogInformation("Temp Log {Message}", "Settings Found ");
            if (oUserLogin != null)
            {

                IvansJson objIvansJson = new();
                string JsonResponse = IvansMain(oUserLogin, iOptionSetId, connectionStringKeys.TaskManagerDataSource, ref objIvansJson);
                if (JsonResponse == null || JsonResponse == "")
                {
                    Response = "no record found";
                }
                else
                {
                    String Result = JsonConvert.SerializeObject(objIvansJson);
                    jobLogger.LogInformation("Ivans Json {Json}", Convert.ToString(Result));
                    Response = "success";
                }

            }
            else
            {
                Response = "failed";
            }
            return Response;
        }
        /// <summary>
        /// GetConfigJson
        /// </summary>
        /// <param name="sSQL"></param>
        /// <param name="sConfigJson"></param>
        /// <param name="TaskManagerDataSource"></param>
        /// <param name="iOptionSetId"></param>
        /// <returns></returns>
        public static string GetConfigJson(StringBuilder sSQL, string? sConfigJson, string TaskManagerDataSource, int iOptionSetId)
        {
            sSQL.Append("SELECT  CONFIG_JSON FROM TM_OPTIONSET WHERE OPTIONSET_ID = " + iOptionSetId);
            using (DbReader objRdr = DbFactory.GetDbReader(TaskManagerDataSource, sSQL.ToString()))
            {
                if (objRdr.Read())
                {
                    sConfigJson = objRdr.GetString("CONFIG_JSON");

                }
            }
            return sConfigJson!;
        }
        /// <summary>
        /// GetActivityNoteType
        /// </summary>
        /// <param name="NoteTypeIds"></param>
        /// <returns></returns>
        public static string GetActivityNoteType(List<Codes>? NoteTypeIds)
        {
            StringBuilder ActivityNoteTypeIds = new();
            if (NoteTypeIds != null)
            {
                for (int i = 0; i < NoteTypeIds.Count; i++)
                {
                    Codes? note = NoteTypeIds[i];
                    if (ActivityNoteTypeIds.Length > 0)
                    {
                        ActivityNoteTypeIds.Append("," + Convert.ToString(note.Id));
                    }
                    else
                    {
                        ActivityNoteTypeIds.Append(Convert.ToString(note.Id));
                    }

                }
            }
            return ActivityNoteTypeIds.ToString();
        }
        /// <summary>
        /// GetAllClaimIds
        /// </summary>
        /// <param name="objConfig"></param>
        /// <param name="item"></param>
        /// <param name="FromDate"></param>
        /// <returns></returns>
        public static string GetAllClaimIds(Dictionary<string, object> objConfig, Codes item, string FromDate)
        {
            string sSQLForClaims = string.Empty;
            string? DiaryActitvity;
            string ActivityNoteType = string.Empty;
            if (item.ShortCode.Equals("N"))
            {

                if (objConfig.TryGetValue("NoteTypeIds", out object? value))
                {
                    string? sNoteTypeIds = JsonConvert.SerializeObject(value);
                    List<Codes>? NoteTypeIds = JsonConvert.DeserializeObject<List<Codes>>(sNoteTypeIds);
                    if (NoteTypeIds != null)
                    {
                        ActivityNoteType = GetActivityNoteType(NoteTypeIds);
                    }
                    sSQLForClaims = " SELECT CLAIM_ID FROM CLAIM_PRG_NOTE WHERE NOTE_TYPE_CODE IN (" + ActivityNoteType + ") AND DTTM_RCD_ADDED>" + "'" + FromDate + "'" + " GROUP BY CLAIM_ID UNION ";
                }

            }
            else if (item.ShortCode.Equals("D"))
            {
                if (objConfig.TryGetValue("DiaryName", out object? value))
                {
                    DiaryActitvity = Convert.ToString(value);
                    sSQLForClaims = " SELECT ATTACH_RECORDID AS CLAIM_ID FROM WPA_DIARY_ENTRY Where ENTRY_NAME = '" + DiaryActitvity + "' AND DTTM_RCD_ADDED> " + "'" + FromDate + "'" + " GROUP BY ATTACH_RECORDID UNION ";
                }
            }
            else if (item.ShortCode.Equals("C"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM CLAIM WHERE DTTM_CLOSED>" + "'" + FromDate + "' UNION ";
            }
            else if (item.ShortCode.Equals("R"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM RESERVE_HISTORY WHERE DTTM_RCD_LAST_UPD>" + "'" + FromDate + "'" + " AND change_amount > 50000  GROUP BY CLAIM_ID UNION ";
            }
            else if (item.ShortCode.Equals("P"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM FUNDS WHERE DTTM_RCD_ADDED>" + "'" + FromDate + "'" + " GROUP BY CLAIM_ID UNION ";
            }
            return sSQLForClaims;

        }
        /// <summary>
        /// for format date as perJson
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string? GetDateOnly(string? date)
        {

            string sDate = !string.IsNullOrEmpty(date) ? Convert.ToDateTime(date).ToString("yyyy-MM-dd") : "";
            return sDate;
        }
        /// <summary>
        /// ClaimActivityCd
        /// </summary>
        public enum ClaimActivityCd
        {
            [Description("adjustParties")]
            ADJ,
            [Description("claimPayments")]
            PMT,
            [Description("reserveAdjustment")]
            RES,
            [Description("claimantParties")]
            CLI,
            [Description("claimantParties")]
            CLS,
            [Description("claimantParties")]
            CLN
        }
        /// <summary>
        /// ClaimsPartyRoleCd
        /// </summary>
        public enum ClaimsPartyRoleCd
        {
            [Description("claimant")]
            CLM,
            [Description("reportedBy")]
            ReptBy,

        }
        /// <summary>
        /// GetIvansJson
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="sSQLForClaims"></param>
        /// <param name="FromDate"></param>
        /// <param name="objIvansJson"></param>
        /// <returns></returns>
        private string GetIvansJson(UserLogin oUserLogin, string? sSQLForClaims, string FromDate, ref IvansJson objIvansJson)
        {
            StringBuilder? json = new();
            try
            {
                string sClaimNumber = string.Empty;
                string sClaimStatusCd = string.Empty;
                string sClaimReportedDt = string.Empty;
                string sClaimDt = string.Empty;
                string sEventDesc = string.Empty;

                StringBuilder sbSQL = new();
                json.AppendLine("Job Started, ");
                int iClaimId;
                List<Root> RootList = new();
                if (!string.IsNullOrEmpty(sSQLForClaims))
                {

                    Dictionary<string, int> dictParamns = new();
                    Dictionary<string, string> dictParamnsClaims = new()
                {
                    { "DTTM_RCD_ADDED", FromDate }
                };
                    jobLogger.LogInformation("Temp Log before Execution for all claims {sSQL}{Fromdate}", sSQLForClaims, FromDate);
                    using DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQLForClaims, dictParamnsClaims);
                     
                    while (objRdr.Read())
                    {
                        sbSQL.Clear();
                        dictParamns.Clear();
                        iClaimId = objRdr.GetInt("CLAIM_ID");
                        dictParamns.Add("CLAIM_ID", iClaimId);

                        sbSQL.Append("SELECT C.CLAIM_NUMBER,C.DATE_OF_CLAIM,C.DTTM_RCD_ADDED,SC.SHORT_CODE AS CLAIM_STATUS_CODE, C.CLAIM_STATUS_CODE AS CLAIM_STATUS_CODE_ID, E.EVENT_DESCRIPTION  FROM CLAIM C INNER JOIN EVENT E on E.EVENT_ID = C.EVENT_ID LEFT JOIN CODES_TEXT SC ON SC.CODE_ID = C.CLAIM_STATUS_CODE WHERE C.CLAIM_ID = ~CLAIM_ID~ ");
                        jobLogger.LogInformation("Temp Log claim id found {ssql}{claimid}", sbSQL, iClaimId);
                        using (DbReader objRdrNum = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sbSQL.ToString(), dictParamns))
                        {
                            if (objRdrNum.Read())
                            {
                                jobLogger.LogInformation("Temp Log claim details found {claimNumber}", sClaimNumber);
                                sClaimNumber = objRdrNum.GetString("CLAIM_NUMBER");
                                sClaimStatusCd = GetIvansCode(GetIvansTableName("ClaimStatus"), objRdrNum.GetInt("CLAIM_STATUS_CODE_ID"));
                                DateTime ClaimDateRptd = Conversion.ToDate(objRdrNum.GetString("DTTM_RCD_ADDED"));
                                sClaimReportedDt = ClaimDateRptd.ToString("yyyy-MM-dd");
                                DateTime ClaimDate = Conversion.ToDate(objRdrNum.GetString("DATE_OF_CLAIM"));
                                sClaimDt = ClaimDate.ToString("yyyy-MM-dd");
                                sEventDesc = objRdrNum.GetString("EVENT_DESCRIPTION");
                            }
                        }

                        if (sClaimNumber != "")
                        {
                            Root objRoot = new()
                            {
                                ClaimNumber = sClaimNumber,
                                ClaimsActivityCd = ClaimActivityCd.CLI.ToString(),
                                ClaimStatusCd = sClaimStatusCd,
                                ClaimReportedDt = GetDateOnly(sClaimReportedDt),
                                ClaimsStatusDt = GetClaimStatusDate(iClaimId),
                                IncidentDescription = sEventDesc
                            };
                            objRoot.ClaimsStatusDt = GetDateOnly(objRoot.ClaimsStatusDt);
                            objRoot.LossDt = sClaimDt;
                            json.Append("Claim Executed, ");

                            if (FromDate != null && iClaimId > 0)
                            {
                                GetClaimant(oUserLogin, iClaimId, ref objRoot);
                                json.AppendLine("Claimant Executed, ");

                                    jobLogger.LogInformation("Temp Log {message}", json.ToString());
                                GetAdjuster(oUserLogin, iClaimId, ref objRoot);
                                json.AppendLine("Adjuster Executed, ");
                                    jobLogger.LogInformation("Temp Log {message}", json.ToString());


                                GetPolicyDetails(oUserLogin, iClaimId, ref objRoot);
                                json.AppendLine("Policy Details Executed, ");

                                    jobLogger.LogInformation("Temp Log {message}", json.ToString());
                                GetInsured(oUserLogin, iClaimId, ref objRoot);
                                json.AppendLine("Insured Executed, ");

                                    jobLogger.LogInformation("Temp Log {message}", json.ToString());
                                GetClaimAddress(oUserLogin, iClaimId, ref objRoot);
                                json.AppendLine("Claim Address Executed, ");
                                    jobLogger.LogInformation("Temp Log {message}", json.ToString());

                                PostDataToIvans(objRoot);

                                RootList.Add(objRoot);

                                }
                            }
                        }
                     
                }
                objIvansJson.IvansRoot = RootList;

            }
            catch (Exception ex)
            {

                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }

            return Convert.ToString(json)!;
        }



        /// <summary>
        /// PostDataToIvan
        /// </summary>
        /// <param name="objRoot"></param>
        /// <returns></returns>
        private void PostDataToIvans(Root objRoot)
        {

            try
            {
                jobLogger.LogInformation("Temp Log {message}", "Data Posting Started");

                string json = JsonConvert.SerializeObject(objRoot);

                HttpClient client = new();
                HttpContent contentPost = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage? response;

                string URL = GetIvansMSSettings("IMICROSERVICE_URL");
                if (string.IsNullOrEmpty(URL))
                {

                    string? Message = GlobalString("Claims.Scheduler.Ivans.MSUrlNotFound");
                    this.jobLogger.LogError("{Title}", Message);                    

                }
                else
                {
                    jobLogger.LogInformation("Temp Log {message}", "Data Posting Started with url");
                    response = client.PostAsync(URL, contentPost).Result;
                    if (response != null)
                    {
                        jobLogger.LogInformation("Temp Log {message}", "Response received");
                        ProcessResponse(response, objRoot);
                    }
                    else 
                    {
                        string? Message = GlobalString("Claims.Scheduler.Ivans.BlankResponse");
                        this.jobLogger.LogError("{Title}", Message );
                    }


                }
            }
            catch (Exception ex)
            {
                string? Message = GlobalString("Claims.Scheduler.Ivans.ExceptionDetails");
                this.jobLogger.LogError("{Title}{ExceptionDetails}", Message, ex.Message);                
                throw;
            }
        }
        /// <summary>
        /// Process Response
        /// </summary>
        /// <param name="response"></param>
        private void ProcessResponse(HttpResponseMessage? response, Root objRoot) 
        {
            try
            {
                if (response!.IsSuccessStatusCode)
                {
                    jobLogger.LogInformation("Temp Log {message}", "Successfull response ");
                    Task<string> ResponseMessage = response.Content.ReadAsStringAsync();
                    dynamic ?res = JsonConvert.DeserializeObject(value: ResponseMessage.Result) ;
                    string TranscationID = string.Empty;
                    if (res != null)
                    {
                        jobLogger.LogInformation("Temp Log {message}", "TransID Found ");
                        TranscationID = (string)res.SelectToken("$._embedded.ivansAPSResult.transactionId");

                    }
                    string? Message = GlobalString("Claims.Scheduler.Ivans.SentSuccessful");
                    this.jobLogger.LogError("{Title}{Description}{TranscationID}", Message, objRoot.ClaimNumber, TranscationID);


                }
                else
                {
                    string? Message = GlobalString("Claims.Scheduler.Ivans.FailedToSend");
                    this.jobLogger.LogError("{Title}{Description}", Message, objRoot.ClaimNumber);
                    if (response != null && response.Content != null)
                    {
                        Task<string> errorMessage = response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrEmpty(Convert.ToString(errorMessage)) && !string.IsNullOrEmpty(errorMessage.Result))
                        {
                            dynamic ?error = JsonConvert.DeserializeObject(value: errorMessage.Result);
                            Message = GlobalString("Claims.Scheduler.Ivans.ValidationDetails");
                            this.jobLogger.LogError("{Title}{Description}", Message, $"{"-"} {Convert.ToString(error?.errors)}");
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                string? Message = GlobalString("Claims.Scheduler.Ivans.ExceptionDetails");
                this.jobLogger.LogError("{Title}{Description}", Message, ex.Message);
                throw; 
            }
           

        }

        /// <summary>
        /// GetIvansMSSettings
        /// </summary>
        /// <param name="sParameterName"></param>
        /// <returns></returns>
        private string GetIvansMSSettings(string sParameterName)
        {
            string sRes = string.Empty;
            try
            {
                StringBuilder sSQL = new();
                Dictionary<string, string> dictParamns = new()
                {
                    { "PARM_NAME", sParameterName }
                };

                sSQL.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = ~PARM_NAME~ ");

                object objRdr = DbFactory.ExecuteScalar(oUserLogin!.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                if (objRdr != null)
                {
                    sRes = Conversion.ConvertObjToStr(objRdr);
                }

            }
            catch (Exception ex)
            {

                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }
            return sRes!;

        }

        /// <summary>
        /// GetFromDate
        /// </summary>
        /// <param name="objConfig"></param>
        /// <param name="DttmLastRun"></param>
        /// <returns></returns>
        private string GetFromDate(Dictionary<string, object> objConfig, string? DttmLastRun)
        {

            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            try
            {
                dictParamns.Add("OPTIONSET_ID", iOptionSetId);
                dictParamns.Add("JOB_ID", iJobid);
                if (!DbFactory.IsOracleDatabase(oUserLogin!.objRiskmasterDatabase.ConnectionString))
                {
                    sSQL.Append("SELECT TOP 1 END_DTTM from TM_JOBS_HIST WHERE OPTIONSET_ID = ~OPTIONSET_ID~ ORDER BY END_DTTM DESC");
                }
                else
                {
                    sSQL.Append("SELECT  END_DTTM FROM TM_JOBS_HIST WHERE OPTIONSET_ID = ~OPTIONSET_ID~ AND ROWNUM = 1 ORDER BY END_DTTM DESC");
                }
                object objRdr = DbFactory.ExecuteScalar(connectionStringKeys.TaskManagerDataSource, sSQL.ToString(), dictParamns);

                if (objRdr != null)
                {
                    DttmLastRun = Conversion.ConvertObjToStr(objRdr);
                }


            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }
            return ((objConfig.TryGetValue("FromDate", out object? value) && string.IsNullOrEmpty(DttmLastRun)) ? Convert.ToString(value) : DttmLastRun)!;
        }

        /// <summary>
        /// GetClaimStatusDate.
        /// </summary>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        private string GetClaimStatusDate(int iClaimId)
        {
            string sClaimStatusDate = string.Empty;
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            string sClaimStatusDt = string.Empty;
            try
            {
                dictParamns.Add("CLAIM_ID", iClaimId);

                if (!DbFactory.IsOracleDatabase(oUserLogin!.objRiskmasterDatabase.ConnectionString))
                {
                    sSQL.Append("SELECT TOP 1 DATE_STATUS_CHGD FROM CLAIM_STATUS_HIST WHERE CLAIM_ID = ~CLAIM_ID~ ORDER BY DTTM_RCD_ADDED DESC");
                }
                else
                {
                    sSQL.Append("SELECT  DATE_STATUS_CHGD FROM CLAIM_STATUS_HIST WHERE CLAIM_ID = ~CLAIM_ID~ AND ROWNUM = 1 ORDER BY DTTM_RCD_ADDED DESC");
                }
                object objRdr = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                if (objRdr != null)
                {
                    sClaimStatusDate = Conversion.ConvertObjToStr(objRdr);
                }
                if (!string.IsNullOrEmpty(sClaimStatusDate))
                {
                    DateTime ClaimStatusDt = Conversion.ToDate(sClaimStatusDate);

                    sClaimStatusDt = ClaimStatusDt.ToString("yyyy-MM-dd");
                }


            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }

            return sClaimStatusDt;
        }

        /// <summary>
        /// Preparing Json for Ivans.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="iOptionSetId"></param>
        /// <param name="TaskManagerDataSource"></param>
        /// <param name="jobLogger"></param>
        /// <returns></returns>
        private string IvansMain(UserLogin oUserLogin, int iOptionSetId, string TaskManagerDataSource, ref IvansJson objIvansJson)
        {
            string? sConfigJson = string.Empty;
            string? FromDate = string.Empty;
            string? jsonForIvans = string.Empty;
            string? DttmLastRun = string.Empty;
            StringBuilder sSQL = new();
            Dictionary<string, object>? objConfig = new();

            sConfigJson = GetConfigJson(sSQL, sConfigJson, TaskManagerDataSource, iOptionSetId);

            if (!string.IsNullOrEmpty(sConfigJson))
            {
                objConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(sConfigJson);
            }
            if (objConfig != null)
            {
                FromDate = GetFromDate(objConfig, DttmLastRun);

            }
            if (FromDate != null)
            {
                jobLogger.LogInformation("Temp Log From Date {FromDate}",  FromDate);
                sSQL = GetClaimsFromActivityLogsetup();
                jobLogger.LogInformation("Temp Log sSQL for all claims {sSQL}", sSQL);
                jsonForIvans = GetIvansJson(oUserLogin, sSQL.ToString(), FromDate, ref objIvansJson);
            }
            return Convert.ToString(jsonForIvans);
        }

        private static StringBuilder GetClaimsFromActivityLogsetup()
        {
            StringBuilder sSql = new();
            sSql.Append("SELECT CLAIM_ID ");
            sSql.Append("FROM CLAIM_ACTIVITY_LOG WHERE ACTIVITY_TYPE_CODE IN ");
            sSql.Append("( ");
            sSql.Append("SELECT ACTIVITY_TYPE_CODE FROM CLAIM_ACT_LOG_DEF where Ready_For_Extract = -1 ");           
            sSql.Append(')');
            sSql.Append("AND DTTM_RCD_ADDED > '~DTTM_RCD_ADDED~' GROUP BY CLAIM_ID");

            return sSql;
        }

        #region IvansJsonMethods
        /// <summary>
        /// GetClaimant.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        private void GetClaimant(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            int iClaimantEid;
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();

            try
            {
                dictParamns.Add("CLAIM_ID", iClaimId);
                sSQL.Append("SELECT CL.CLAIMANT_EID, E.EMAIL_ADDRESS, E.FIRST_NAME,E.LAST_NAME, CL.CLAIMANT_TYPE_CODE FROM CLAIMANT CL INNER JOIN ENTITY E ON E.ENTITY_ID = CL.CLAIMANT_EID  WHERE CL.CLAIM_ID = ~CLAIM_ID~ ");

                List<ClaimantParty> claimantPartiesList = new();


                using DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                while (objRdr.Read())
                {
                    ClaimantParty claimantParties = new();
                    ClaimsPartyInfo ClaimsPartyInfo = new();
                    GeneralPartyInfo GeneralPartyInfo = new();
                    sSQL.Clear();
                    dictParamns.Clear();



                    iClaimantEid = objRdr.GetInt("CLAIMANT_EID");
                    ClaimsPartyInfo.ClaimsPartyReferenceNumber = Convert.ToString(iClaimantEid);
                    ClaimsPartyInfo.ClaimsPartyRoleCd = ClaimsPartyRoleCd.CLM.ToString();

                    GeneralPartyInfo.Address = GetAddresses(iClaimantEid, oUserLogin).FirstOrDefault();

                    Communication Communication = new()
                    {
                        EmailAddress = objRdr.GetString("EMAIL_ADDRESS"),
                        PhoneInfo = GetPhoneInfo(iClaimantEid, oUserLogin)
                    };


                    Name objName = new()
                    {
                        PersonalFirst = objRdr.GetString("FIRST_NAME"),
                        PersonalLast = objRdr.GetString("LAST_NAME"),
                        PersonalOther = ""
                    };
                    objName.CommercialName = $"{objName.PersonalFirst} {objName.PersonalLast}";

                    claimantParties.ClaimsPartyInfo = ClaimsPartyInfo;

                    GeneralPartyInfo.Communication = Communication;

                    claimantParties.GeneralPartyInfo = GeneralPartyInfo;
                    claimantParties.GeneralPartyInfo.CommercialName = objName.CommercialName;
                    claimantPartiesList.Add(claimantParties);
                    objRoot.ClaimantParties = claimantPartiesList;
                }
            }

            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }

        }

        /// <summary>
        /// GetAdjuster
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        /// <returns></returns>
        private void GetAdjuster(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();

            try
            {


                List<AdjusterPartyInfo> AdjusterPartiesInfoList = new();
                List<AdjusterParty> adjusterPartiesList = new();


                sSQL.Clear();
                dictParamns.Clear();

                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT CA.ADJUSTER_EID,CA.DTTM_RCD_LAST_UPD,E.EMAIL_ADDRESS,E.FIRST_NAME,E.LAST_NAME  FROM CLAIM_ADJUSTER CA   INNER JOIN ENTITY E ON E.ENTITY_ID=CA.ADJUSTER_EID   WHERE CA.CLAIM_ID = ~CLAIM_ID~ ");
                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    while (objRdr.Read())
                    {
                        AdjusterParty adjusterParties = new();
                        AdjusterPartyInfo AdjusterPartyInfo = new();
                        int iAdjusterEid = objRdr.GetInt("ADJUSTER_EID");
                        AdjusterPartyInfo.AdjusterId = Convert.ToString(iAdjusterEid);

                        GeneralPartyInfo GeneralPartyInfo = new()
                        {
                            Address = GetAddresses(iAdjusterEid, oUserLogin).FirstOrDefault()
                        };

                        Communication Communication = new()
                        {
                            EmailAddress = objRdr.GetString("EMAIL_ADDRESS"),
                            PhoneInfo = GetPhoneInfo(iAdjusterEid, oUserLogin)
                        };


                        Name objName = new()
                        {
                            PersonalFirst = objRdr.GetString("FIRST_NAME"),
                            PersonalLast = objRdr.GetString("LAST_NAME"),
                            PersonalOther = ""
                        };
                        objName.CommercialName = $"{objName.PersonalFirst} {objName.PersonalLast}";

                        GeneralPartyInfo.Communication = Communication;

                        adjusterParties.GeneralPartyInfo = GeneralPartyInfo;
                        adjusterParties.GeneralPartyInfo.CommercialName = objName.CommercialName;

                        adjusterParties.AdjusterPartyInfo = AdjusterPartyInfo;
                        AdjusterPartiesInfoList.Add(AdjusterPartyInfo);
                        adjusterPartiesList.Add(adjusterParties);


                    }
                }
                objRoot.AdjusterParties = adjusterPartiesList;


            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// GetAddresses.
        /// </summary>
        /// <param name="EntityID"></param>
        /// <param name="oUserLogin"></param>
        /// <param name="objPayee"></param>
        private List<Address> GetAddresses(int EntityID, UserLogin oUserLogin)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            string sStateCode = string.Empty;
            string sStateDesc = string.Empty;
            LocalCache objCache = new(oUserLogin.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);
            List<Address> addressList = new();
            dictParamns.Add("ENTITY_ID", EntityID);
            sSQL.Append("Select A.CITY,A.ZIP_CODE,A.STATE_ID, A.ADDR1, A.ADDR2, A.ADDR3, A.ADDR4, A.COUNTRY_CODE from ADDRESS A inner Join ENTITY_X_ADDRESSES EA on  EA.ADDRESS_ID=A.ADDRESS_ID WHERE EA.PRIMARY_ADD_FLAG = -1 AND EA.ENTITY_ID = ~ENTITY_ID~ ");
            using (DbReader objRdrAddress = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
            {
                if (objRdrAddress.Read())
                {
                    Address address = new()
                    {
                        City = objRdrAddress.GetString("CITY"),
                        PostalCd = objRdrAddress.GetString("ZIP_CODE")
                    };

                    objCache.GetStateInfo(objRdrAddress.GetInt("STATE_ID"), ref sStateCode, ref sStateDesc);
                    address.State = sStateCode;
                    address.Addr1 = objRdrAddress.GetString("ADDR1") + " " + objRdrAddress.GetString("ADDR2") + " " + objRdrAddress.GetString("ADDR3") + " " + objRdrAddress.GetString("ADDR4");
                    address.Country = objCache.GetShortCode(objRdrAddress.GetInt("COUNTRY_CODE"));
                    addressList.Add(address);
                }
            }
            return addressList;
        }
        /// <summary>
        /// GetPhoneInfo.
        /// </summary>
        /// <param name="EntityID"></param>
        /// <param name="oUserLogin"></param>
        /// <returns></returns>
        private List<Phone> GetPhoneInfo(int EntityID, UserLogin oUserLogin)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            List<Phone> PhoneInfoList = new();

            dictParamns.Add("ENTITY_ID", EntityID);

            sSQL.Append("SELECT PHONE_NO, CT.CODE_DESC AS PHONE_TYPE,P.PHONE_CODE from ADDRESS_X_PHONEINFO P  LEFT JOIN CODES_TEXT CT on CT.CODE_ID=P.PHONE_CODE WHERE ENTITY_ID = ~ENTITY_ID~ ");

            using (DbReader objRdrPhone = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
            {
                if (objRdrPhone.Read())
                {
                    Phone phoneInfo = new()
                    {
                        PhoneType = GetIvansCode(GetIvansTableName("Phone"), objRdrPhone.GetInt("PHONE_CODE")),
                        PhoneNumber = objRdrPhone.GetString("PHONE_NO")
                    };

                    PhoneInfoList.Add(phoneInfo);
                }
            }
            return PhoneInfoList;
        }
        /// <summary>
        /// GetIvansTableName.
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        private string GetIvansTableName(string TableName)
        {
            try
            {
                string sSysTableName = TableName.ToLower() switch
                {
                    "phone" => "IVANS_PHONE_TYPE_CODE",
                    "claimactivity" => "IVANS_CLAIM_ACTIVITY_TYPE_CODE",
                    "payment" => "IVANS_PAYMENT_TYPE_CODE",
                    "claimstatus" => "IVANS_CLAIM_STATUS_TYPE_CODE",
                    "litigation" => "IVANS_LITIGATION_STATUS_TYPE_CODE",
                    "policy" => "IVANS_POLICY_CODE",
                    "entity" => "IVANS_ENTITY_TYPE_CODE",
                    "policylob" => "IVANS_POL_LOB_CODE",
                    "policynaiccd" => "IVANS_POL_NAIC_CODE",
                    "claimspartyrolecd" => "IVANS_CLM_PARTY_ROLE",
                    _ => "IVANS_CLAIM_ACTIVITY_TYPE_CODE",
                };
                return sSysTableName;

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }

        }

        private string GetIvansCode(string TableName, int RMCodeId)
        {
            string sIvansCode = string.Empty;
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            try
            {

                LocalCache objCache = new(oUserLogin!.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);
                dictParamns.Add("RMX_TABLE_ID", objCache.GetTableId(TableName));
                dictParamns.Add("RMX_CODE_ID", RMCodeId);

                sSQL.Append("SELECT TPI_CODE_ID from TPI_CODE_MAPPING WHERE RMX_TABLE_ID= ~RMX_TABLE_ID~ AND RMX_CODE_ID = ~RMX_CODE_ID~");
                object objRdr = DbFactory.ExecuteScalar(oUserLogin!.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                if (objRdr != null)
                {
                    sIvansCode = objCache.GetShortCode(Conversion.ConvertObjToInt(objRdr, this.iClientId));
                }

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }
            return sIvansCode;

        }

        /// <summary>
        /// GetPolicyDetails.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetPolicyDetails(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            try
            {
                Policy policyDetail = new();

                dictParamns.Add("CLAIM_ID", iClaimId);

                policyDetail.BroadLOBCd = "P";
                sSQL.Append("SELECT  P.EFFECTIVE_DATE,P.EXPIRATION_DATE,P.POLICY_NUMBER,P.POLICY_LOB_CODE FROM POLICY P LEFT JOIN  CLAIM C  ON  C.PRIMARY_POLICY_ID= P.POLICY_ID LEFT JOIN CODES_TEXT SC ON SC.CODE_ID=P.POLICY_LOB_CODE WHERE C.CLAIM_ID = ~CLAIM_ID~");
                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    if (objRdr.Read())
                    {
                        DateTime effectiveDate = Conversion.ToDate(objRdr.GetString("EFFECTIVE_DATE"));
                        policyDetail.EffectiveDt = effectiveDate.ToString("yyyy-MM-dd");
                        DateTime expirationDate = Conversion.ToDate(objRdr.GetString("EXPIRATION_DATE"));
                        policyDetail.ExpirationDt = expirationDate.ToString("yyyy-MM-dd");
                        policyDetail.LobCd = GetIvansCode(GetIvansTableName("policylob"), objRdr.GetInt("POLICY_LOB_CODE"));

                        policyDetail.NaicCd = GetIvansCode(GetIvansTableName("policylob"), objRdr.GetInt("POLICY_LOB_CODE"));
                        policyDetail.PolicyNumber = objRdr.GetString("POLICY_NUMBER");

                    }
                }
                objRoot.Policy = policyDetail;

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }

        }
        /// <summary>
        /// GetInsured.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetInsured(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();

            int iInsuredEid;


            try
            {


                Insured insured = new();

                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT PI.INSURED_EID,E.FIRST_NAME,E.LAST_NAME,E.EMAIL_ADDRESS,AP.PHONE_NO FROM POLICY_X_INSURED PI LEFT JOIN CLAIM C ON C.PRIMARY_POLICY_ID=PI.POLICY_ID LEFT JOIN ENTITY E ON PI.INSURED_EID=E.ENTITY_ID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID=PI.INSURED_EID WHERE C.CLAIM_ID = ~CLAIM_ID~");
                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    while (objRdr.Read())
                    {
                        iInsuredEid = objRdr.GetInt("INSURED_EID");

                        insured.Address = GetAddresses(iInsuredEid, oUserLogin).FirstOrDefault();

                        Name objName = new()
                        {
                            PersonalFirst = objRdr.GetString("FIRST_NAME"),
                            PersonalLast = objRdr.GetString("LAST_NAME"),
                            PersonalOther = ""
                        };
                        objName.CommercialName = $"{objName.PersonalFirst} {objName.PersonalLast}";

                        insured.CommercialName = objName.CommercialName;

                    }
                }

                objRoot.Insured = insured;


            }

            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }

        }


        private void GetClaimAddress(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new();
            Dictionary<string, int> dictParamns = new();
            string sStateCode = string.Empty;
            string sStateDesc = string.Empty;

            try
            {

                ClaimAddress claimAddress = new();
                LocalCache objCache = new(oUserLogin.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);

                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT E.CITY, E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM EVENT E INNER JOIN CLAIM C ON E.EVENT_ID=C.EVENT_ID WHERE C.CLAIM_ID = ~CLAIM_ID~ ");
                using (DbReader objRdrEve = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {
                    if (objRdrEve.Read())
                    {

                        claimAddress.City = objRdrEve.GetString("CITY");
                        claimAddress.PostalCd = objRdrEve.GetString("ZIP_CODE");
                        objCache.GetStateInfo(objRdrEve.GetInt("STATE_ID"), ref sStateCode, ref sStateDesc);
                        claimAddress.State = sStateCode;
                        claimAddress.Addr1 = $"{objRdrEve.GetString("ADDR1")} {objRdrEve.GetString("ADDR2")} {objRdrEve.GetString("ADDR3")} {objRdrEve.GetString("ADDR4")}";
                        int CountryCode = objCache.GetCountryCodeForState(objRdrEve.GetInt("STATE_ID"));
                        claimAddress.Country = objCache.GetShortCode(CountryCode);


                    }
                }
                objRoot.ClaimAddress = claimAddress;


            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
            }

        }

        #endregion IvansJsonMethods
    }
}
