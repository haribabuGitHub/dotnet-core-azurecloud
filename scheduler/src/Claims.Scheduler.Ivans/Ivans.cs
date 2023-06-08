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


        public Ivans(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.jobLogger = logger;
            this.connectionStringKeys = connectionStrings;
            this.configKeys = configuration;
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
            StringBuilder ActivityNoteTypeIds = new StringBuilder();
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
                
                StringBuilder sbSQL = new();
                json.AppendLine("Job Started, ");
                int iClaimId;
                List<Root> RootList = new();
                if (!string.IsNullOrEmpty(sSQLForClaims))
                {
                    using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQLForClaims.Substring(1, sSQLForClaims.Length - 7)))
                    {

                        while (objRdr.Read())
                        {
                            sbSQL.Clear();
                            iClaimId = objRdr.GetInt("CLAIM_ID");

                            sbSQL.Append("SELECT C.CLAIM_NUMBER,C.DATE_OF_CLAIM,C.DTTM_RCD_ADDED,SC.SHORT_CODE AS CLAIM_STATUS_CODE, C.CLAIM_STATUS_CODE AS CLAIM_STATUS_CODE_ID FROM CLAIM C LEFT JOIN CODES_TEXT SC ON SC.CODE_ID=C.CLAIM_STATUS_CODE WHERE C.CLAIM_ID = " + iClaimId);

                            using (DbReader objRdrNum = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, Convert.ToString(sbSQL)))
                            {
                                if (objRdrNum.Read())
                                {

                                    sClaimNumber = objRdrNum.GetString("CLAIM_NUMBER");
                                    sClaimStatusCd = GetIvansCode(GetIvansTableName("ClaimStatus"), objRdrNum.GetInt("CLAIM_STATUS_CODE_ID"));
                                    DateTime ClaimDateRptd = Conversion.ToDate(objRdrNum.GetString("DTTM_RCD_ADDED"));
                                    sClaimReportedDt = ClaimDateRptd.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                                    DateTime ClaimDate = Conversion.ToDate(objRdrNum.GetString("DATE_OF_CLAIM"));
                                    sClaimDt = ClaimDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                                }
                            }

                            if (sClaimNumber != "")
                            {
                                Root objRoot = new();
                                objRoot.ClaimNumber = sClaimNumber;
                                objRoot.ClaimStatusCd = sClaimStatusCd;
                                objRoot.ClaimReportedDt = sClaimReportedDt;                            
                                objRoot.ClaimStatusDt = GetClaimStatusDate(iClaimId);
                                objRoot.LossDt = sClaimDt;
                                json.Append("Claim Executed, ");
                                
                                if (FromDate != null && iClaimId > 0)
                                {
                                    GetClaimant(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Claimant Executed, ");
                                    
                                    GetAdjuster(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Adjuster Executed, ");
                                    
                                    GetReserveAdjustment(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Reserve Adjustment Executed, ");
                                    
                                    GetPaymentDetails(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Payment Details Executed, ");
                                    
                                    GetPolicyDetails(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Policy Details Executed, ");
                                    
                                    GetInsured(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Insured Executed, ");
                                    
                                    GetLitigationStatusDetails(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Litigation Executed, ");
                                    
                                    GetClaimAddress(oUserLogin, iClaimId, ref objRoot);
                                    json.AppendLine("Claim Address Executed, ");

                                    RootList.Add(objRoot);

                                }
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
        /// GetAllClaimsAccordingNodes
        /// </summary>
        /// <param name="ActivityIds"></param>
        /// <param name="objConfig"></param>
        /// <param name="FromDate"></param>
        /// <returns></returns>
        private static string GetAllClaimsAccordingNodes(List<Codes> ActivityIds, Dictionary<string, object> objConfig, string FromDate)
        {
            StringBuilder sSQLClaimsNodes = new();
            if (ActivityIds != null)
            {
                for (int iCounter = 0; iCounter < ActivityIds.Count; iCounter++)
                {
                    Codes? item = ActivityIds[iCounter];
                    sSQLClaimsNodes.Append(GetAllClaimIds(objConfig, item, FromDate));
                }
            }
            return sSQLClaimsNodes.ToString();
        }

        /// <summary>
        /// GetFromDate
        /// </summary>
        /// <param name="objConfig"></param>
        /// <param name="DttmLastRun"></param>
        /// <returns></returns>
        private string GetFromDate(Dictionary<string, object> objConfig, string? DttmLastRun)
        {

            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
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

                    sClaimStatusDt = ClaimStatusDt.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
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
                if (objConfig != null && objConfig.TryGetValue("ActivityIds", out object? valueActivityIds))
                {
                    
                    string? sActivityIds = JsonConvert.SerializeObject(valueActivityIds);
                    List<Codes>? ActivityIds = JsonConvert.DeserializeObject<List<Codes>>(sActivityIds);
                    sSQL.Clear();
                    
                    sSQL.Append(GetAllClaimsAccordingNodes(ActivityIds!, objConfig, FromDate));
                    
                }

                jsonForIvans = GetIvansJson(oUserLogin, sSQL.ToString(), FromDate, ref objIvansJson);
            }
            return Convert.ToString(jsonForIvans);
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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();

            try
            {
                dictParamns.Add("CLAIM_ID", iClaimId);
                sSQL.Append("SELECT CL.CLAIMANT_EID, E.EMAIL_ADDRESS, E.FIRST_NAME,E.LAST_NAME FROM CLAIMANT CL INNER JOIN ENTITY E ON E.ENTITY_ID = CL.CLAIMANT_EID  WHERE CL.CLAIM_ID = ~CLAIM_ID~ ");

                List<ClaimantParty> claimantPartiesList = new List<ClaimantParty>();


                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    while (objRdr.Read())
                    {
                        ClaimantParty claimantParties = new ClaimantParty();
                        ClaimsPartyInfo ClaimsPartyInfo = new ClaimsPartyInfo();
                        GeneralPartyInfo GeneralPartyInfo = new GeneralPartyInfo();
                        sSQL.Clear();
                        dictParamns.Clear();
                        dictParamns.Add("CLAIM_ID", iClaimId);
                        sSQL.Append("SELECT PI.PI_EID FROM CLAIM_X_POLICY CP INNER JOIN PERSON_INVOLVED PI ON PI.PARENT_ROW_ID=CP.POLICY_ID WHERE PI.PARENT_TABLE_NAME='POLICY' AND CP.CLAIM_ID = ~CLAIM_ID~ ");
                        object objRdrEid = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);
                        if (objRdrEid != null)
                        {
                            ClaimsPartyInfo.ClaimsPartyReferenceNumber = Convert.ToInt32(objRdrEid);
                        }

                        sSQL.Clear();
                        dictParamns.Clear();
                        dictParamns.Add("CLAIM_ID", iClaimId);
                        //Place code for claimantParties.claimsPartyInfo.reportedBy here after confirmation
                        sSQL.Append("SELECT DATE_REPORTED FROM EVENT E INNER JOIN CLAIM C ON E.EVENT_ID=C.EVENT_ID WHERE C.CLAIM_ID = ~CLAIM_ID~ ");
                        object objRdrDt = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                        if (objRdrDt != null)
                        {
                            ClaimsPartyInfo.ReportedDate = Convert.ToString(objRdrDt);
                        }

                        iClaimantEid = objRdr.GetInt("CLAIMANT_EID");

                        GeneralPartyInfo.Address = GetAddresses(iClaimantEid, oUserLogin);

                        Communication Communication = new Communication();
                        Communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                        Communication.PhoneInfo = GetPhoneInfo(iClaimantEid, oUserLogin);


                        Name objName = new Name();
                        objName.CommercialName = "";
                        objName.PersonalFirst = objRdr.GetString("FIRST_NAME");
                        objName.PersonalLast = objRdr.GetString("LAST_NAME");
                        objName.PersonalOther = "";
                        claimantParties.ClaimsPartyInfo = ClaimsPartyInfo;

                        GeneralPartyInfo.Communication = Communication;

                        claimantParties.GeneralPartyInfo = GeneralPartyInfo;
                        claimantParties.GeneralPartyInfo.Name = objName;
                        claimantPartiesList.Add(claimantParties);
                        objRoot.ClaimantParties = claimantPartiesList;
                    }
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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();

            try
            {
                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT ADJUSTER_EID FROM CLAIM_ADJUSTER WHERE CLAIM_ID = ~CLAIM_ID~ ");


                List<AdjusterPartyInfo> AdjusterPartiesInfoList = new List<AdjusterPartyInfo>();
                List<AdjusterParty> adjusterPartiesList = new List<AdjusterParty>();

                object objRdrr = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);
                if (objRdrr != null)
                {
                    sSQL.Clear();
                    dictParamns.Clear();

                    dictParamns.Add("CLAIM_ID", iClaimId);
                    dictParamns.Add("ADJUSTER_EID", Convert.ToInt32(objRdrr));
                    sSQL.Append("SELECT CA.ADJUSTER_EID,CA.DTTM_RCD_LAST_UPD,E.EMAIL_ADDRESS,E.FIRST_NAME,E.LAST_NAME  FROM CLAIM_ADJUSTER CA   INNER JOIN ENTITY E ON E.ENTITY_ID=CA.ADJUSTER_EID   WHERE CA.CLAIM_ID = ~CLAIM_ID~ AND CA.CURRENT_ADJ_FLAG = -1 AND  CA.ADJUSTER_EID = ~ADJUSTER_EID~ ");
                    using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                    {

                        if (objRdr.Read())
                        {
                            AdjusterParty adjusterParties = new AdjusterParty();
                            AdjusterPartyInfo AdjusterPartyInfo = new AdjusterPartyInfo();
                            int iAdjusterEid = objRdr.GetInt("ADJUSTER_EID");
                            AdjusterPartyInfo.AdjusterId = Convert.ToString(iAdjusterEid);
                            DateTime assignedDate = Conversion.ToDate(objRdr.GetString("DTTM_RCD_LAST_UPD"));
                            AdjusterPartyInfo.AssignedDt = assignedDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                            GeneralPartyInfo GeneralPartyInfo = new GeneralPartyInfo();

                            GeneralPartyInfo.Address = GetAddresses(iAdjusterEid, oUserLogin);

                            Communication Communication = new Communication();
                            Communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                            Communication.PhoneInfo = GetPhoneInfo(iAdjusterEid, oUserLogin);


                            Name objName = new Name();
                            objName.CommercialName = "";
                            objName.PersonalFirst = objRdr.GetString("FIRST_NAME");
                            objName.PersonalLast = objRdr.GetString("LAST_NAME");
                            objName.PersonalOther = "";

                            GeneralPartyInfo.Communication = Communication;

                            adjusterParties.GeneralPartyInfo = GeneralPartyInfo;
                            adjusterParties.GeneralPartyInfo.Name = objName;

                            adjusterParties.AdjusterPartyInfo = AdjusterPartyInfo;
                            AdjusterPartiesInfoList.Add(AdjusterPartyInfo);
                            adjusterPartiesList.Add(adjusterParties);


                        }
                    }
                    objRoot.AdjusterParties = adjusterPartiesList;
                }

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }
        }
        /// <summary>
        /// GetReserveAdjustment
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetReserveAdjustment(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {

                List<ReserveAdjustment> ReserveAdjustmentList = new List<ReserveAdjustment>();

                dictParamns.Add("CLAIM_ID", iClaimId);
                sSQL.Append("SELECT RESERVE_AMOUNT,DATE_ENTERED FROM RESERVE_HISTORY RH WHERE  RH.CHANGE_AMOUNT > 50000 AND RH.CLAIM_ID = ~CLAIM_ID~ ");

                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {
                    while (objRdr.Read())
                    {
                        ReserveAdjustment reserveAdjustment = new ReserveAdjustment();
                        reserveAdjustment.ReserveAdjustmentAmount = objRdr.GetDouble("RESERVE_AMOUNT");
                        string reserveadjdt = Conversion.ToDate(objRdr.GetString("DATE_ENTERED")).ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                        reserveAdjustment.ReserveAdjustmentDt = reserveadjdt;
                        ReserveAdjustmentList.Add(reserveAdjustment);
                    }
                    objRoot.ReserveAdjustments = ReserveAdjustmentList;
                }

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            string sStateCode = string.Empty;
            string sStateDesc = string.Empty;
            LocalCache objCache = new LocalCache(oUserLogin.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);
            List<Address> addressList = new();
            dictParamns.Add("ENTITY_ID", EntityID);
            sSQL.Append("Select A.CITY,A.ZIP_CODE,A.STATE_ID, A.ADDR1, A.ADDR2, A.ADDR3, A.ADDR4 from ADDRESS A inner Join ENTITY_X_ADDRESSES EA on  EA.ADDRESS_ID=A.ADDRESS_ID where EA.ENTITY_ID = ~ENTITY_ID~ ");
            using (DbReader objRdrAddress = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
            {
                if (objRdrAddress.Read())
                {
                    Address address = new Address();                   
                    address.City = objRdrAddress.GetString("CITY");
                    address.PostalCd = objRdrAddress.GetString("ZIP_CODE");

                    objCache.GetStateInfo(objRdrAddress.GetInt("STATE_ID"), ref sStateCode, ref sStateDesc);
                    address.State = sStateCode;
                    address.Street = objRdrAddress.GetString("ADDR1") + " " + objRdrAddress.GetString("ADDR2") + " " + objRdrAddress.GetString("ADDR3") + " " + objRdrAddress.GetString("ADDR4");                   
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
        private  List<Phone> GetPhoneInfo(int EntityID, UserLogin oUserLogin)
        {
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            List<Phone> PhoneInfoList = new();

            dictParamns.Add("ENTITY_ID", EntityID);
            
            sSQL.Append("SELECT PHONE_NO, CT.CODE_DESC AS PHONE_TYPE,P.PHONE_CODE from ADDRESS_X_PHONEINFO P  LEFT JOIN CODES_TEXT CT on CT.CODE_ID=P.PHONE_CODE WHERE ENTITY_ID = ~ENTITY_ID~ ");

            using (DbReader objRdrPhone = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
            {
                if (objRdrPhone.Read())
                {
                    Phone phoneInfo = new();
                    phoneInfo.CommunicationUseCd = "";                    
                    phoneInfo.PhoneTypeCd = GetIvansCode(GetIvansTableName("Phone"), objRdrPhone.GetInt("PHONE_CODE")); 
                    phoneInfo.PhoneNumber = objRdrPhone.GetString("PHONE_NO");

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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {

                LocalCache objCache = new LocalCache(oUserLogin!.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);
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
        /// GetPaymentDetails.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetPaymentDetails(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {

            int payeeAEid;
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {
                List<ClaimsPayment> claimPaymentsList = new List<ClaimsPayment>();
                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT F.TRANS_NUMBER,F.CHECK_MEMO,F.DATE_OF_CHECK,F.AMOUNT,F.TRANS_ID,FP.PAYEE_EID,E.EMAIL_ADDRESS, E.FIRST_NAME, E.LAST_NAME, SC.SHORT_CODE, FS.TRANS_TYPE_CODE  FROM  FUNDS F");
                sSQL.Append(" LEFT JOIN FUNDS_TRANS_SPLIT FS ON FS.TRANS_ID = F.TRANS_ID");
                sSQL.Append(" LEFT JOIN FUNDS_X_PAYEE FP ON  F.TRANS_ID = FP.FUNDS_TRANS_ID");
                sSQL.Append(" LEFT JOIN CODES_TEXT SC ON SC.CODE_ID = FS.TRANS_TYPE_CODE");
                sSQL.Append(" LEFT JOIN ENTITY E ON E.ENTITY_ID = FP.PAYEE_EID  WHERE F.CLAIM_ID = ~CLAIM_ID~");
                using (DbReader objRdrPayee = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {
                    while (objRdrPayee.Read())
                    {
                        ClaimsPayment claimPayments = new();
                        Payee objPayee = new();

                        claimPayments.CheckNumber = Convert.ToString(objRdrPayee.GetInt64("TRANS_NUMBER"));
                        payeeAEid = objRdrPayee.GetInt("PAYEE_EID");

                        objPayee.Address = GetAddresses(payeeAEid, oUserLogin);
                        Communication communication = new();
                        communication.EmailAddress = objRdrPayee.GetString("EMAIL_ADDRESS");
                        communication.PhoneInfo = GetPhoneInfo(payeeAEid, oUserLogin);

                        Name objName = new();
                        objName.CommercialName = "";
                        objName.PersonalFirst = objRdrPayee.GetString("FIRST_NAME");
                        objName.PersonalLast = objRdrPayee.GetString("LAST_NAME");
                        objName.PersonalOther = "";

                        objPayee.Communication = communication;
                        objPayee.Name = objName;


                        claimPayments.PaymentDesc = objRdrPayee.GetString("CHECK_MEMO");

                        DateTime DateOfCheck = Conversion.ToDate(objRdrPayee.GetString("DATE_OF_CHECK"));
                        claimPayments.PaymentDt = DateOfCheck.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                        claimPayments.PaymentTypeCd = GetIvansCode(GetIvansTableName("Payment"), objRdrPayee.GetInt("TRANS_TYPE_CODE"));


                        claimPayments.TotalPaymentAmount = objRdrPayee.GetDouble("AMOUNT");
                        claimPayments.Payee = objPayee;
                        claimPaymentsList.Add(claimPayments);
                    }
                }
                objRoot.ClaimsPayment = claimPaymentsList;
            }

            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }
        }
        /// <summary>
        /// GetPolicyDetails.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetPolicyDetails(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {
                Policy policyDetail = new Policy();

                dictParamns.Add("CLAIM_ID", iClaimId);

                policyDetail.BroadLOBCd = "P";
                sSQL.Append("SELECT  P.EFFECTIVE_DATE,P.EXPIRATION_DATE,P.POLICY_NUMBER,P.POLICY_LOB_CODE FROM POLICY P LEFT JOIN  CLAIM C  ON  C.PRIMARY_POLICY_ID= P.POLICY_ID LEFT JOIN CODES_TEXT SC ON SC.CODE_ID=P.POLICY_LOB_CODE WHERE C.CLAIM_ID = ~CLAIM_ID~");
                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    if (objRdr.Read())
                    {
                        DateTime effectiveDate = Conversion.ToDate(objRdr.GetString("EFFECTIVE_DATE"));
                        policyDetail.EffectiveDt = effectiveDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                        DateTime expirationDate = Conversion.ToDate(objRdr.GetString("EXPIRATION_DATE"));
                        policyDetail.ExpirationDt = expirationDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                        policyDetail.LobCd = GetIvansCode(GetIvansTableName("policy"), objRdr.GetInt("POLICY_LOB_CODE"));

                        policyDetail.NaicCd = "";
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
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();

            int iInsuredEid;


            try
            {


                Insured insured = new Insured();

                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT PI.INSURED_EID,E.FIRST_NAME,E.LAST_NAME,E.EMAIL_ADDRESS,AP.PHONE_NO FROM POLICY_X_INSURED PI LEFT JOIN CLAIM C ON C.PRIMARY_POLICY_ID=PI.POLICY_ID LEFT JOIN ENTITY E ON PI.INSURED_EID=E.ENTITY_ID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID=PI.INSURED_EID WHERE C.CLAIM_ID = ~CLAIM_ID~");
                using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {

                    while (objRdr.Read())
                    {
                        iInsuredEid = objRdr.GetInt("INSURED_EID");

                        insured.Address = GetAddresses(iInsuredEid, oUserLogin);
                        Communication communication = new Communication();
                        communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                        communication.PhoneInfo = GetPhoneInfo(iInsuredEid, oUserLogin);

                        Name objName = new Name();
                        objName.CommercialName = "";
                        objName.PersonalFirst = objRdr.GetString("FIRST_NAME");
                        objName.PersonalLast = objRdr.GetString("LAST_NAME");
                        objName.PersonalOther = "";

                        insured.Name = objName;
                        insured.Communication = communication;
                    }
                }

                objRoot.Insured = insured;


            }

            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }

        }

        /// <summary>
        /// GetLitigationStatusDetails.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetLitigationStatusDetails(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {


                dictParamns.Add("CLAIM_ID", iClaimId);

                sSQL.Append("SELECT L.Lit_TYPE_CODE from Claim_X_Litigation  L LEFT JOIN CODES_TEXT SC ON SC.CODE_ID=L.Lit_TYPE_CODE WHERE Claim_ID = ~CLAIM_ID~");
                object objRdr = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                if (objRdr != null)
                {
                    objRoot.LitigationStatusCd = GetIvansCode(GetIvansTableName("litigation"), Conversion.ConvertObjToInt(objRdr,this.iClientId)); 
                }

            }
            catch (Exception ex)
            {
                this.jobLogger.LogError("Exception Details {Message}", ex.Message);

            }

        }
        private void GetClaimAddress(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            string sStateCode = string.Empty;            
            string sStateDesc = string.Empty;

            try
            {

                ClaimAddress claimAddress = new ClaimAddress();
                LocalCache objCache = new LocalCache(oUserLogin.objRiskmasterDatabase.ConnectionString, this.iClientId, oUserLogin.Configuration, oUserLogin.ConnectionStrings);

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
                        claimAddress.Street = objRdrEve.GetString("ADDR1") + " " + objRdrEve.GetString("ADDR2") + " " + objRdrEve.GetString("ADDR3") + " " + objRdrEve.GetString("ADDR4");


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
