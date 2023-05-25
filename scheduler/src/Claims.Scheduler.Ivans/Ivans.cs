namespace Claims.Scheduler.Ivans
{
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
                    sSQLForClaims = " SELECT ATTACH_RECORDID FROM WPA_DIARY_ENTRY Where ENTRY_NAME = '" + DiaryActitvity + "' AND DTTM_RCD_ADDED> " + "'" + FromDate + "'" + " GROUP BY ATTACH_RECORDID UNION ";
                }
            }
            else if (item.ShortCode.Equals("C"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM CLAIM WHERE DTTM_CLOSED>" + "'" + FromDate + "' UNION ";
            }
            else if (item.ShortCode.Equals("R"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM RESERVE_HISTORY WHERE DATE_ENTERED>" + "'" + FromDate + "'" + " AND change_amount > 5000  GROUP BY CLAIM_ID UNION ";
            }
            else if (item.ShortCode.Equals("P"))
            {
                sSQLForClaims = " SELECT CLAIM_ID FROM FUNDS WHERE DTTM_RCD_ADDED>" + "'" + FromDate + "'" + " GROUP BY CLAIM_ID UNION ";
            }
            return sSQLForClaims;

        }
        private string GetIvansJson(UserLogin oUserLogin, string? sSQLForClaims, string FromDate, ref IvansJson objIvansJson)
        {
            string sClaimNumber = string.Empty;
            StringBuilder sbSQL = new();
            StringBuilder? json = new();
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

                        sbSQL.Append("SELECT CLAIM_NUMBER FROM CLAIM WHERE CLAIM_ID = " + iClaimId);

                        using (DbReader objRdrNum = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, Convert.ToString(sbSQL)))
                        {
                            if (objRdrNum.Read())
                            {

                                sClaimNumber = objRdrNum.GetString("CLAIM_NUMBER");
                            }
                        }

                        if (sClaimNumber != "")
                        {
                            Root objRoot = new();
                            objRoot.ClaimNumber = sClaimNumber;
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

                                RootList.Add(objRoot);

                            }
                        }
                    }


                }
            }
            objIvansJson.IvansRoot = RootList;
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
        private static string GetFromDate(Dictionary<string, object> objConfig, string? DttmLastRun)
        {
            return ((objConfig.TryGetValue("FromDate", out object? value) && string.IsNullOrEmpty(DttmLastRun)) ? Convert.ToString(value) : DttmLastRun)!;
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
            int state;
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();

            try
            {
                dictParamns.Add("CLAIM_ID", iClaimId);
                sSQL.Append("SELECT CL.CLAIMANT_EID, E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM CLAIMANT CL INNER JOIN ENTITY E ON E.ENTITY_ID = CL.CLAIMANT_EID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = CL.CLAIMANT_EID INNER JOIN CLAIM C ON C.CLAIM_ID = CL.CLAIM_ID WHERE C.CLAIM_ID = ~CLAIM_ID~ ");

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

                        Address Address = new();

                        iClaimantEid = objRdr.GetInt("CLAIMANT_EID");
                        sSQL.Clear();
                        dictParamns.Clear();
                        dictParamns.Add("CLAIMANT_EID", iClaimantEid);

                        sSQL.Append("SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = ~CLAIMANT_EID~ ");

                        using (DbReader objRdrAd = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                        {
                            if (objRdrAd.Read())
                            {
                                Address.City = objRdrAd.GetString("CITY");
                                Address.PostalCd = objRdrAd.GetString("ZIP_CODE");
                                state = objRdrAd.GetInt("STATE_ID");
                                sSQL.Clear();
                                dictParamns.Clear();
                                dictParamns.Add("STATE_ROW_ID", state);
                                sSQL.Append("SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = ~STATE_ROW_ID~ ");
                                object objRdrState = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);

                                if (objRdrState != null)
                                {
                                    Address.StateProvCd = Convert.ToString(objRdrState);
                                }

                                Address.Addr1 = objRdrAd.GetString("ADDR1");
                                Address.Addr2 = objRdrAd.GetString("ADDR2");
                                Address.Addr3 = objRdrAd.GetString("ADDR3");
                                Address.Addr4 = objRdrAd.GetString("ADDR4");
                            }
                        }
                        Communication Communication = new Communication();
                        Communication.Email = objRdr.GetString("EMAIL_ADDRESS");
                        List<Phone> PhoneInfo = new List<Phone>();
                        Phone phoneInfo = new Phone();

                        phoneInfo.CommunicationUseCd = "";
                        phoneInfo.PhoneType = "PHONE_NO";
                        phoneInfo.PhoneNumber = objRdr.GetString("PHONE_NO");
                        PhoneInfo.Add(phoneInfo);

                        Name objName = new Name();
                        objName.CommercialName = "";
                        objName.PersonalFirst = objRdr.GetString("FIRST_NAME");
                        objName.PersonalLast = objRdr.GetString("LAST_NAME");
                        objName.PersonalOther = "";
                        claimantParties.ClaimsPartyInfo = ClaimsPartyInfo;
                        GeneralPartyInfo.Address = Address;
                        GeneralPartyInfo.Communication = Communication;

                        claimantParties.GeneralPartyInfo = GeneralPartyInfo;
                        claimantParties.GeneralPartyInfo.Commercialname = objRdr.GetString("FIRST_NAME");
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

            int state;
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
                    sSQL.Append("SELECT CA.ADJUSTER_EID,CA.DTTM_RCD_LAST_UPD,E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4,E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM CLAIM_ADJUSTER CA INNER JOIN CLAIM C ON C.CLAIM_ID=CA.CLAIM_ID INNER JOIN ENTITY E ON E.ENTITY_ID=CA.ADJUSTER_EID LEFT JOIN ENTITY_X_ADDRESSES EA ON EA.ENTITY_ID = E.ENTITY_ID INNER JOIN ADDRESS A ON A.ADDRESS_ID = EA.ADDRESS_ID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = EA.ENTITY_ID WHERE C.CLAIM_ID = ~CLAIM_ID~ AND CA.CURRENT_ADJ_FLAG = -1 AND  CA.ADJUSTER_EID = ~ADJUSTER_EID~ ");
                    using (DbReader objRdr = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                    {

                        if (objRdr.Read())
                        {
                            AdjusterParty adjusterParties = new AdjusterParty();
                            AdjusterPartyInfo AdjusterPartyInfo = new AdjusterPartyInfo();
                            AdjusterPartyInfo.AdjusterId = Convert.ToString(objRdr.GetInt("ADJUSTER_EID"));
                            DateTime assignedDate = Conversion.ToDate(objRdr.GetString("DTTM_RCD_LAST_UPD"));
                            AdjusterPartyInfo.AssignedDt = assignedDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                            GeneralPartyInfo GeneralPartyInfo = new GeneralPartyInfo();
                            Address Address = new Address();
                            Address.City = objRdr.GetString("CITY");
                            Address.PostalCd = objRdr.GetString("ZIP_CODE");
                            state = objRdr.GetInt("STATE_ID");
                            sSQL.Clear();
                            dictParamns.Clear();
                            dictParamns.Add("STATE_ROW_ID", state);
                            sSQL.Append("SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = ~STATE_ROW_ID~ ");
                            object objRdrState = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);
                            if (objRdrState != null)
                            {
                                Address.StateProvCd = objRdrState.ToString();

                            }

                            Address.Addr1 = objRdr.GetString("ADDR1");
                            Address.Addr2 = objRdr.GetString("ADDR2");
                            Address.Addr3 = objRdr.GetString("ADDR3");
                            Address.Addr4 = objRdr.GetString("ADDR4");

                            Communication Communication = new Communication();
                            Communication.Email = objRdr.GetString("EMAIL_ADDRESS");
                            List<Phone> PhoneInfoList = new List<Phone>();
                            Phone phoneInfo = new Phone();
                            phoneInfo.CommunicationUseCd = "";
                            phoneInfo.PhoneType = "Phone";
                            phoneInfo.PhoneNumber = objRdr.GetString("PHONE_NO");
                            PhoneInfoList.Add(phoneInfo);
                            Communication.Phone = PhoneInfoList;

                            Name objName = new Name();
                            objName.CommercialName = "";
                            objName.PersonalFirst = objRdr.GetString("FIRST_NAME");
                            objName.PersonalLast = objRdr.GetString("LAST_NAME");
                            objName.PersonalOther = "";


                            GeneralPartyInfo.Address = Address;
                            GeneralPartyInfo.Communication = Communication;

                            adjusterParties.GeneralPartyInfo = GeneralPartyInfo;
                            adjusterParties.GeneralPartyInfo.Commercialname = objRdr.GetString("FIRST_NAME");
                            adjusterParties.GeneralPartyInfo.Name = objName;
                            AdjusterPartyInfo.Communication = Communication;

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
                sSQL.Append("SELECT RESERVE_AMOUNT,DATE_ENTERED FROM RESERVE_HISTORY RH WHERE RH.CLAIM_ID = ~CLAIM_ID~ ");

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
        /// GetPaymentDetails
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClaimId"></param>
        /// <param name="objRoot"></param>
        private void GetPaymentDetails(UserLogin oUserLogin, int iClaimId, ref Root objRoot)
        {

            int payeeAEid;
            int state;
            int iTransId;
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, int> dictParamns = new Dictionary<string, int>();
            try
            {
                List<ClaimsPayment> claimPaymentsList = new List<ClaimsPayment>();

                dictParamns.Add("CLAIM_ID", iClaimId);
                sSQL.Append("SELECT F.TRANS_NUMBER,F.CHECK_MEMO,F.DATE_OF_CHECK,F.AMOUNT,F.TRANS_ID,FP.PAYEE_EID,E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM  CLAIMANT CT INNER JOIN CLAIM C ON C.CLAIM_ID= CT.CLAIM_ID INNER JOIN  FUNDS_X_PAYEE FP ON FP.PAYEE_EID=CT.CLAIMANT_EID INNER JOIN FUNDS F  ON F.CLAIM_ID=C.CLAIM_ID and F.TRANS_ID=fp.FUNDS_TRANS_ID INNER JOIN ENTITY E ON E.ENTITY_ID = CT.CLAIMANT_EID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = CT.CLAIMANT_EID WHERE C.CLAIM_ID = ~CLAIM_ID~ ");
                using (DbReader objRdrPayee = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                {
                    while (objRdrPayee.Read())
                    {
                        ClaimsPayment claimPayments = new();
                        Payee objPayee = new();

                        claimPayments.CheckNumber = Convert.ToString(objRdrPayee.GetInt64("TRANS_NUMBER"));
                        payeeAEid = objRdrPayee.GetInt("PAYEE_EID");

                        sSQL.Clear();
                        dictParamns.Clear();
                        dictParamns.Add("ENTITY_ID", payeeAEid);
                        sSQL.Append("SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = ~ENTITY_ID~ ");
                        using (DbReader objRdrAddress = DbFactory.ExecuteReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns))
                        {
                            if (objRdrAddress.Read())
                            {
                                Address address = new Address();
                                address.City = objRdrAddress.GetString("CITY");
                                address.PostalCd = objRdrAddress.GetString("ZIP_CODE");
                                state = objRdrAddress.GetInt("STATE_ID");
                                sSQL.Clear();
                                dictParamns.Clear();
                                dictParamns.Add("STATE_ROW_ID", state);

                                sSQL.Append("SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = ~STATE_ROW_ID~ ");
                                object objRdrState = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);
                                if (objRdrState != null)
                                {
                                    address.StateProvCd = objRdrState.ToString();
                                }

                                address.Addr1 = objRdrAddress.GetString("ADDR1");
                                address.Addr2 = objRdrAddress.GetString("ADDR2");
                                address.Addr3 = objRdrAddress.GetString("ADDR3");
                                address.Addr4 = objRdrAddress.GetString("ADDR4");
                                objPayee.Address = address;
                            }
                        }

                        Communication communication = new();
                        communication.Email = objRdrPayee.GetString("EMAIL_ADDRESS");
                        List<Phone> PhoneInfoList = new();
                        Phone phoneInfo = new();

                        phoneInfo.CommunicationUseCd = "";
                        phoneInfo.PhoneType = "Phone";
                        phoneInfo.PhoneNumber = objRdrPayee.GetString("PHONE_NO");
                        PhoneInfoList.Add(phoneInfo);
                        communication.Phone = PhoneInfoList;

                        Name objName = new();
                        objName.CommercialName = "";
                        objName.PersonalFirst = objRdrPayee.GetString("FIRST_NAME");
                        objName.PersonalLast = objRdrPayee.GetString("LAST_NAME");
                        objName.PersonalOther = "";

                        objPayee.Communication = communication;
                        objPayee.Name = objName;
                        objPayee.CommercialName = objRdrPayee.GetString("FIRST_NAME");

                        claimPayments.PaymentDesc = objRdrPayee.GetString("CHECK_MEMO");

                        DateTime DateOfCheck = Conversion.ToDate(objRdrPayee.GetString("DATE_OF_CHECK"));
                        claimPayments.PaymentDt = DateOfCheck.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                        sSQL.Clear();
                        dictParamns.Clear();
                        dictParamns.Add("CLAIM_ID", iClaimId);
                        iTransId = objRdrPayee.GetInt("TRANS_ID");

                        dictParamns.Add("TRANS_ID", iTransId);

                        sSQL.Append("SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID IN (SELECT FT.TRANS_TYPE_CODE FROM FUNDS_TRANS_SPLIT FT INNER JOIN FUNDS F ON FT.TRANS_ID = F.TRANS_ID WHERE F.CLAIM_ID = ~CLAIM_ID~ AND  FT.TRANS_ID = ~TRANS_ID~ )");
                        object objRdrId = DbFactory.ExecuteScalar(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString(), dictParamns);
                        if (objRdrId != null)
                        {
                            claimPayments.PaymentTypeCd = Convert.ToString(objRdrId);
                        }

                        claimPayments.TotalPaymentAmount = objRdrPayee.GetDouble("AMOUNT");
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
        #endregion IvansJsonMethods
    }
}
