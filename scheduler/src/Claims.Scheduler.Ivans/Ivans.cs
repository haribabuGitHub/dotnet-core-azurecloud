using Claims.ImportTools;
namespace Claims.Scheduler.Ivans
{
    using Amazon.DynamoDBv2;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.DataProtection.KeyManagement;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.IdentityModel.Tokens;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Renci.SshNet.Security;
    using SharpCompress.Common;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using static Claims.Scheduler.Ivans.IvansJson;

    public class Ivans
    {
        private readonly Dictionary<string, string> parms;
        private readonly Microsoft.Extensions.Logging.ILogger jobLogger;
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
            string Response = "failed";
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
                string JsonResponse = IvansMain(oUserLogin, iClientId, iOptionSetId, connectionStringKeys.TaskManagerDataSource, this.jobLogger);
                if (JsonResponse == null || JsonResponse == "")
                {
                    Response = "failed";
                }

            }
            else
            {
                Response = "failed";
            }
            return Response;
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
        public static string IvansMain(UserLogin oUserLogin, int iClientId, int iOptionSetId, string TaskManagerDataSource, Microsoft.Extensions.Logging.ILogger jobLogger)
        {

            string sClaimNumber = string.Empty;
            int iClaimId = 0;
            string? sConfigJson = string.Empty;
            string? FromDate = string.Empty;
            StringBuilder ActivityNoteType = new StringBuilder();
            string DiaryActitvity = string.Empty;
            string? DttmLastRun = string.Empty;
            StringBuilder json = new StringBuilder();
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, object>? objConfig;


            sSQL.Append("SELECT  CONFIG_JSON FROM TM_OPTIONSET WHERE OPTIONSET_ID = " + iOptionSetId);
            using (DbReader objRdr = DbFactory.GetDbReader(TaskManagerDataSource, Convert.ToString(sSQL)))
            {
                if (objRdr.Read())
                {
                    sConfigJson = objRdr.GetString("CONFIG_JSON");

                }
            }
            if (!string.IsNullOrEmpty(sConfigJson))
            {
                objConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(sConfigJson);
                if (objConfig != null && objConfig.ContainsKey("FromDate") && string.IsNullOrEmpty(DttmLastRun))
                {
                    FromDate = Convert.ToString(objConfig["FromDate"]);
                }
                else
                {
                    FromDate = DttmLastRun;
                }
                if (objConfig != null && objConfig.ContainsKey("ActivityIds"))
                {

                    string sActivityIds = JsonConvert.SerializeObject(objConfig["ActivityIds"]);
                    List<Codes>? ActivityIds = JsonConvert.DeserializeObject<List<Codes>>(sActivityIds);

                    sSQL.Clear();
                    if (ActivityIds != null)
                    {
                        for (int i1 = 0; i1 < ActivityIds.Count; i1++)
                        {
                            Codes? item = ActivityIds[i1];
                            if (item.ShortCode.Equals("N"))
                            {

                                if (objConfig.ContainsKey("NoteTypeIds"))
                                {
                                    string sNoteTypeIds = JsonConvert.SerializeObject(objConfig["NoteTypeIds"]);
                                    List<Codes>? NoteTypeIds = JsonConvert.DeserializeObject<List<Codes>>(sNoteTypeIds);
                                    if (NoteTypeIds != null)
                                        for (int i = 0; i < NoteTypeIds.Count; i++)
                                        {
                                            Codes? note = NoteTypeIds[i];

                                            ActivityNoteType.Append(Convert.ToString(note.Id));

                                        }
                                    sSQL.Append(" SELECT CLAIM_ID FROM CLAIM_PRG_NOTE WHERE NOTE_TYPE_CODE IN (" + Convert.ToString(ActivityNoteType) + ") AND DTTM_RCD_ADDED>" + "'" + FromDate + "'" + " GROUP BY CLAIM_ID UNION ");
                                }

                            }
                            else if (item.ShortCode.Equals("D"))
                            {
                                sSQL.Append(" SELECT ATTACH_RECORDID FROM WPA_DIARY_ENTRY Where ENTRY_NAME = '" + DiaryActitvity + "' AND DTTM_RCD_ADDED> " + "'" + FromDate + "'" + " GROUP BY ATTACH_RECORDID UNION ");
                            }
                            else if (item.ShortCode.Equals("C"))
                            {
                                sSQL.Append(" SELECT CLAIM_ID FROM CLAIM WHERE DTTM_CLOSED>" + "'" + FromDate + "' UNION ");
                            }
                            else if (item.ShortCode.Equals("R"))
                            {
                                sSQL.Append(" SELECT CLAIM_ID FROM RESERVE_HISTORY WHERE DATE_ENTERED>" + "'" + FromDate + "'" + " AND change_amount > 5000  GROUP BY CLAIM_ID UNION ");
                            }
                            else if (item.ShortCode.Equals("P"))
                            {
                                sSQL.Append(" SELECT CLAIM_ID FROM FUNDS WHERE DTTM_RCD_ADDED>" + "'" + FromDate + "'" + " GROUP BY CLAIM_ID UNION ");
                            }
                        }
                    }
                }

                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL.ToString().Substring(1, sSQL.Length - 7)))
                {

                    while (objRdr.Read())
                    {

                        iClaimId = objRdr.GetInt("CLAIM_ID");
                        sSQL.Clear();
                        sSQL.Append("SELECT CLAIM_NUMBER FROM CLAIM WHERE CLAIM_ID = " + iClaimId);

                        using (DbReader objRdrNum = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, Convert.ToString(sSQL)))
                        {
                            if (objRdrNum.Read())
                            {

                                sClaimNumber = objRdrNum.GetString("CLAIM_NUMBER");
                            }
                        }

                        ClaimNumberClass claimnumber = new();
                        claimnumber.ClaimNumber = sClaimNumber;

                        json.Append(JsonConvert.SerializeObject(claimnumber).Substring(1, JsonConvert.SerializeObject(claimnumber).Length - 2));
                        json.Append(",");

                        if (FromDate != null && iClaimId > 0)
                        {
                            json.AppendLine(GetClaimant(oUserLogin, iClientId, FromDate, iClaimId));
                            json.Append(",");
                        }
                        Console.WriteLine(json);
                    }


                }
                jobLogger.LogInformation(Convert.ToString(json));


            }
            return Convert.ToString(json);
        }

        #region IvansJsonMethods

        /// <summary>
        /// GetAdjuster.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetAdjuster(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            int state = 0;
            try
            {
                sSQL = "SELECT ADJUSTER_EID FROM CLAIM_ADJUSTER WHERE CLAIM_ID = " + iClaimId;

                AdjusterParty adjusterParty = new AdjusterParty();
                adjusterParty.AdjusterParties = new List<AdjusterParties>();
                state = 0;
                using (DbReader objRdrr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {

                    if (objRdrr.Read())
                    {
                        sSQL = "SELECT CA.ADJUSTER_EID,CA.DTTM_RCD_LAST_UPD,E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4,E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM CLAIM_ADJUSTER CA INNER JOIN CLAIM C ON C.CLAIM_ID=CA.CLAIM_ID INNER JOIN ENTITY E ON E.ENTITY_ID=CA.ADJUSTER_EID LEFT JOIN ENTITY_X_ADDRESSES EA ON EA.ENTITY_ID = E.ENTITY_ID INNER JOIN ADDRESS A ON A.ADDRESS_ID = EA.ADDRESS_ID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = EA.ENTITY_ID WHERE C.CLAIM_ID = " + iClaimId + " AND CA.CURRENT_ADJ_FLAG = -1 AND " + " CA.ADJUSTER_EID = " + objRdrr.GetInt("ADJUSTER_EID");
                        using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdr.Read())
                            {
                                AdjusterParties adjusterParties = new AdjusterParties();
                                adjusterParties.AdjusterPartyInfo = new AdjusterPartyInfo();
                                adjusterParties.AdjusterPartyInfo.AdjusterId = objRdr.GetInt("ADJUSTER_EID");
                                DateTime assignedDate = Conversion.ToDate(objRdr.GetString("DTTM_RCD_LAST_UPD"));
                                adjusterParties.AdjusterPartyInfo.AssignedDt = assignedDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                                adjusterParties.GeneralPartyInfo = new GeneralPartyInfo();
                                adjusterParties.GeneralPartyInfo.Address = new Address();
                                adjusterParties.GeneralPartyInfo.Address.City = objRdr.GetString("CITY");
                                adjusterParties.GeneralPartyInfo.Address.PostalCd = objRdr.GetString("ZIP_CODE");
                                state = objRdr.GetInt("STATE_ID");
                                sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                                using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {

                                    if (objRdrState.Read())
                                    {
                                        adjusterParties.GeneralPartyInfo.Address.State = objRdrState.GetString("STATE_ID");
                                    }
                                }

                                adjusterParties.GeneralPartyInfo.Address.Street = new Street();
                                adjusterParties.GeneralPartyInfo.Address.Street.Addr1 = objRdr.GetString("ADDR1");
                                adjusterParties.GeneralPartyInfo.Address.Street.Addr2 = objRdr.GetString("ADDR2");
                                adjusterParties.GeneralPartyInfo.Address.Street.Addr3 = objRdr.GetString("ADDR3");
                                adjusterParties.GeneralPartyInfo.Address.Street.Addr4 = objRdr.GetString("ADDR4");

                                adjusterParties.Communication = new Communication();
                                adjusterParties.Communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                                adjusterParties.Communication.PhoneInfo = new List<PhoneInfo>();
                                PhoneInfo phoneInfo = new PhoneInfo();
                                phoneInfo.CommunicationUseCd = "";
                                phoneInfo.PhoneTypeCd = "Phone";
                                phoneInfo.PhoneNumber = objRdr.GetString("PHONE_NO");

                                adjusterParties.Communication.PhoneInfo.Add(phoneInfo);

                                adjusterParties.Name = new Name();
                                adjusterParties.Name.CommercialName = "";
                                adjusterParties.Name.PersonalFirst = objRdr.GetString("FIRST_NAME");
                                adjusterParties.Name.PersonalLast = objRdr.GetString("LAST_NAME");
                                adjusterParties.Name.PersonalOther = "";
                                adjusterParty.AdjusterParties.Add(adjusterParties);

                            }
                        }
                    }

                }
                json = JsonConvert.SerializeObject(adjusterParty);
                Console.WriteLine(json);
            }


            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);
            }
            return json.Substring(1, json.Length - 2);

        }
        
        /// <summary>
        /// GetClaimAddress.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetClaimAddress(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            int state = 0;
            try
            {
                json = string.Empty;
                state = 0;
                ClaimAddres claimAddres = new ClaimAddres();
                claimAddres.ClaimAddress = new ClaimAddress();

                sSQL = "SELECT E.CITY, E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM EVENT E INNER JOIN CLAIM C ON E.EVENT_ID=C.EVENT_ID WHERE C.CLAIM_ID = " + iClaimId;
                using (DbReader objRdrEve = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    if (objRdrEve.Read())
                    {

                        claimAddres.ClaimAddress.City = objRdrEve.GetString("CITY");
                        claimAddres.ClaimAddress.PostalCd = objRdrEve.GetString("ZIP_CODE");

                        state = objRdrEve.GetInt("STATE_ID");
                        sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                        using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrState.Read())
                            {
                                claimAddres.ClaimAddress.State = objRdrState.GetString("STATE_ID");
                            }
                        }
                        claimAddres.ClaimAddress.Street = new Street();
                        claimAddres.ClaimAddress.Street.Addr1 = objRdrEve.GetString("ADDR1");
                        claimAddres.ClaimAddress.Street.Addr2 = objRdrEve.GetString("ADDR2");
                        claimAddres.ClaimAddress.Street.Addr3 = objRdrEve.GetString("ADDR3");
                        claimAddres.ClaimAddress.Street.Addr4 = objRdrEve.GetString("ADDR4");

                    }
                }
                json = JsonConvert.SerializeObject(claimAddres);
                Console.WriteLine(json);

            }
            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);
            }
            return json.Substring(1, json.Length - 2);
        }
        
        /// <summary>
        /// GetPayee.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetPayee(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            int payeeAEid = 0;
            int state = 0;
            try
            {
                json = string.Empty;

                ClaimPaymentsList claimPaymentsList = new ClaimPaymentsList();
                claimPaymentsList.ClaimPayments = new List<ClaimPayments>();



                sSQL = "SELECT F.TRANS_NUMBER,F.CHECK_MEMO,F.DATE_OF_CHECK,F.AMOUNT,F.TRANS_ID,FP.PAYEE_EID,E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM  CLAIMANT CT INNER JOIN CLAIM C ON C.CLAIM_ID= CT.CLAIM_ID INNER JOIN  FUNDS_X_PAYEE FP ON FP.PAYEE_EID=CT.CLAIMANT_EID INNER JOIN FUNDS F  ON F.CLAIM_ID=C.CLAIM_ID and F.TRANS_ID=fp.FUNDS_TRANS_ID INNER JOIN ENTITY E ON E.ENTITY_ID = CT.CLAIMANT_EID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = CT.CLAIMANT_EID WHERE C.CLAIM_ID = " + iClaimId;
                state = 0;
                using (DbReader objRdrPayee = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    payeeAEid = 0;
                    while (objRdrPayee.Read())
                    {

                        ClaimPayments claimPayments = new ClaimPayments();

                        claimPayments.CheckNumber = objRdrPayee.GetInt64("TRANS_NUMBER");

                        claimPayments.Payee = new Payee();

                        payeeAEid = objRdrPayee.GetInt("PAYEE_EID");
                        sSQL = "SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = " + payeeAEid;
                        using (DbReader objRdrAddress = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrAddress.Read())
                            {

                                claimPayments.Payee.Address = new Address();
                                claimPayments.Payee.Address.City = objRdrAddress.GetString("CITY");
                                claimPayments.Payee.Address.PostalCd = objRdrAddress.GetString("ZIP_CODE");
                                state = objRdrAddress.GetInt("STATE_ID");
                                sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                                using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {

                                    if (objRdrState.Read())
                                    {
                                        claimPayments.Payee.Address.State = objRdrState.GetString("STATE_ID");
                                    }
                                }
                                claimPayments.Payee.Address.Street = new Street();
                                claimPayments.Payee.Address.Street.Addr1 = objRdrAddress.GetString("ADDR1");
                                claimPayments.Payee.Address.Street.Addr2 = objRdrAddress.GetString("ADDR2");
                                claimPayments.Payee.Address.Street.Addr3 = objRdrAddress.GetString("ADDR3");
                                claimPayments.Payee.Address.Street.Addr4 = objRdrAddress.GetString("ADDR4");
                            }
                        }
                        claimPayments.Payee.Communication = new Communication();
                        claimPayments.Payee.Communication.EmailAddress = objRdrPayee.GetString("EMAIL_ADDRESS");
                        claimPayments.Payee.Communication.PhoneInfo = new List<PhoneInfo>();
                        PhoneInfo phoneInfo = new PhoneInfo();
                        phoneInfo.CommunicationUseCd = "";
                        phoneInfo.PhoneTypeCd = "Phone";
                        phoneInfo.PhoneNumber = objRdrPayee.GetString("PHONE_NO");
                        claimPayments.Payee.Communication.PhoneInfo.Add(phoneInfo);

                        claimPayments.Payee.Name = new Name();
                        claimPayments.Payee.Name.CommercialName = "";
                        claimPayments.Payee.Name.PersonalFirst = objRdrPayee.GetString("FIRST_NAME");
                        claimPayments.Payee.Name.PersonalLast = objRdrPayee.GetString("LAST_NAME");
                        claimPayments.Payee.Name.PersonalOther = "";

                        claimPayments.PaymentDesc = objRdrPayee.GetString("CHECK_MEMO");

                        DateTime DateOfCheck = Conversion.ToDate(objRdrPayee.GetString("DATE_OF_CHECK"));
                        claimPayments.PaymentDt = DateOfCheck.ToString("yyyy-MM-ddThh:mm:ss.fffZ");


                        sSQL = "SELECT SHORT_CODE FROM CODES_V WHERE CODE_ID IN (SELECT FT.TRANS_TYPE_CODE FROM FUNDS_TRANS_SPLIT FT INNER JOIN FUNDS F ON FT.TRANS_ID = F.TRANS_ID WHERE F.CLAIM_ID = " + iClaimId + " AND " + " FT.TRANS_ID = " + objRdrPayee.GetInt("TRANS_ID") + ")";
                        using (DbReader objRdrId = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {
                            if (objRdrId.Read())
                            {
                                claimPayments.PaymentTypeCd = objRdrId.GetString("SHORT_CODE");
                            }
                        }
                        claimPayments.TotalPaymentAmount = objRdrPayee.GetDouble("AMOUNT");

                        claimPaymentsList.ClaimPayments.Add(claimPayments);


                    }
                }
                json = JsonConvert.SerializeObject(claimPaymentsList);
                Console.WriteLine(json);
            }

            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);

            }
            return json.Substring(1, json.Length - 2);
        }
       
        /// <summary>
        /// GetClaimant.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetClaimant(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            int iClaimantEid = 0;
            int state = 0;

            try
            {

                json = string.Empty;

                sSQL = "SELECT CL.CLAIMANT_EID, E.EMAIL_ADDRESS, AP.PHONE_NO,E.FIRST_NAME,E.LAST_NAME FROM CLAIMANT CL INNER JOIN ENTITY E ON E.ENTITY_ID = CL.CLAIMANT_EID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID = CL.CLAIMANT_EID INNER JOIN CLAIM C ON C.CLAIM_ID = CL.CLAIM_ID WHERE C.CLAIM_ID =" + iClaimId;
                state = 0;
                ClaimantPartiesList claimantPartieslist = new ClaimantPartiesList();
                claimantPartieslist.ClaimantParties = new List<ClaimantParties>();


                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {

                    while (objRdr.Read())
                    {
                        ClaimantParties claimantParties = new ClaimantParties();
                        claimantParties.ClaimsPartyInfo = new ClaimsPartyInfo();
                        sSQL = "SELECT PI.PI_EID FROM CLAIM_X_POLICY CP INNER JOIN PERSON_INVOLVED PI ON PI.PARENT_ROW_ID=CP.POLICY_ID WHERE PI.PARENT_TABLE_NAME='POLICY' AND CP.CLAIM_ID = " + iClaimId;
                        using (DbReader objRdrEid = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            while (objRdrEid.Read())
                            {
                                claimantParties.ClaimsPartyInfo.ClaimsPartyReferenceNumber = objRdrEid.GetInt("PI_EID");
                            }
                        }


                        //Place code for claimantParties.claimsPartyInfo.reportedBy here after confirmation
                        sSQL = "SELECT DATE_REPORTED FROM EVENT E INNER JOIN CLAIM C ON E.EVENT_ID=C.EVENT_ID WHERE C.CLAIM_ID = " + iClaimId;
                        using (DbReader objRdrDt = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrDt.Read())
                            {
                                claimantParties.ClaimsPartyInfo.ReportedDate = objRdrDt.GetString("DATE_REPORTED");
                            }
                        }
                        claimantParties.GeneralPartyInfo = new GeneralPartyInfo();
                        claimantParties.GeneralPartyInfo.Address = new Address();

                        iClaimantEid = objRdr.GetInt("CLAIMANT_EID");

                        sSQL = "SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = " + iClaimantEid;

                        using (DbReader objRdrAd = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrAd.Read())
                            {
                                claimantParties.GeneralPartyInfo.Address.City = objRdrAd.GetString("CITY");
                                claimantParties.GeneralPartyInfo.Address.PostalCd = objRdrAd.GetString("ZIP_CODE");
                                state = objRdrAd.GetInt("STATE_ID");
                                sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                                using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {
                                    if (objRdrState.Read())
                                    {
                                        claimantParties.GeneralPartyInfo.Address.State = objRdrState.GetString("STATE_ID");
                                    }
                                }
                                claimantParties.GeneralPartyInfo.Address.Street = new Street();
                                claimantParties.GeneralPartyInfo.Address.Street.Addr1 = objRdrAd.GetString("ADDR1");
                                claimantParties.GeneralPartyInfo.Address.Street.Addr2 = objRdrAd.GetString("ADDR2");
                                claimantParties.GeneralPartyInfo.Address.Street.Addr3 = objRdrAd.GetString("ADDR3");
                                claimantParties.GeneralPartyInfo.Address.Street.Addr4 = objRdrAd.GetString("ADDR4");
                            }
                        }
                        claimantParties.Communication = new Communication();
                        claimantParties.Communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                        claimantParties.Communication.PhoneInfo = new List<PhoneInfo>();
                        PhoneInfo phoneInfo = new PhoneInfo();

                        phoneInfo.CommunicationUseCd = "";
                        phoneInfo.PhoneTypeCd = "PHONE_NO";
                        phoneInfo.PhoneNumber = objRdr.GetString("PHONE_NO");
                        claimantParties.Communication.PhoneInfo.Add(phoneInfo);

                        claimantParties.Name = new Name();
                        claimantParties.Name.CommercialName = "";
                        claimantParties.Name.PersonalFirst = objRdr.GetString("FIRST_NAME");
                        claimantParties.Name.PersonalLast = objRdr.GetString("LAST_NAME");
                        claimantParties.Name.PersonalOther = "";
                        claimantPartieslist.ClaimantParties.Add(claimantParties);
                    }
                }
                json = JsonConvert.SerializeObject(claimantPartieslist);
                Console.WriteLine(json);

            }

            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);

            }
            return json.Substring(1, json.Length - 2);
        }
        
        /// <summary>
        /// GetInsured.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetInsured(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;

            //// string CheckNumber = string.Empty;
            string json = string.Empty;
            int iInsuredEid = 0;
            int state = 0;

            try
            {
                json = string.Empty;
                Insured insured = new Insured();
                sSQL = string.Empty;
                state = 0;
                sSQL = "SELECT PI.INSURED_EID,E.FIRST_NAME,E.LAST_NAME,E.EMAIL_ADDRESS,AP.PHONE_NO FROM POLICY_X_INSURED PI INNER JOIN ENTITY E ON PI.INSURED_EID=E.ENTITY_ID LEFT JOIN ADDRESS_X_PHONEINFO AP ON AP.ENTITY_ID=PI.INSURED_EID INNER JOIN CLAIM C ON C.PRIMARY_POLICY_ID=PI.POLICY_ID WHERE C.CLAIM_ID = " + iClaimId;
                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {

                    while (objRdr.Read())
                    {
                        iInsuredEid = objRdr.GetInt("INSURED_EID");
                        insured.Address = new Address();
                        sSQL = "SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = " + iInsuredEid;
                        using (DbReader objRdrAdd = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrAdd.Read())
                            {
                                insured.Address.City = objRdrAdd.GetString("CITY");
                                insured.Address.PostalCd = objRdrAdd.GetString("ZIP_CODE");
                                state = objRdrAdd.GetInt("STATE_ID");
                                sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                                using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {

                                    if (objRdrState.Read())
                                    {
                                        insured.Address.State = objRdrState.GetString("STATE_ID");
                                    }
                                }
                                insured.Address.Street = new Street();
                                insured.Address.Street.Addr1 = objRdrAdd.GetString("ADDR1");
                                insured.Address.Street.Addr2 = objRdrAdd.GetString("ADDR2");
                                insured.Address.Street.Addr3 = objRdrAdd.GetString("ADDR3");
                                insured.Address.Street.Addr4 = objRdrAdd.GetString("ADDR4");

                            }
                        }
                        insured.Communication = new Communication();
                        insured.Communication.EmailAddress = objRdr.GetString("EMAIL_ADDRESS");
                        insured.Communication.PhoneInfo = new List<PhoneInfo>();
                        PhoneInfo phoneInfo = new PhoneInfo();
                        phoneInfo.CommunicationUseCd = "";
                        phoneInfo.PhoneNumber = objRdr.GetString("PHONE_NO");
                        phoneInfo.PhoneTypeCd = "Phone";
                        insured.Communication.PhoneInfo.Add(phoneInfo);
                        insured.Name = new Name();
                        insured.Name.CommercialName = "";
                        insured.Name.PersonalFirst = objRdr.GetString("FIRST_NAME");
                        insured.Name.PersonalLast = objRdr.GetString("LAST_NAME");
                        insured.Name.PersonalOther = "";
                    }
                }

                json = JsonConvert.SerializeObject(insured);
                Console.WriteLine(json);

            }

            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);

            }
            return json.Substring(1, json.Length - 2);
        }
        
        /// <summary>
        /// GetPolicy.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetPolicy(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            try
            {
                json = string.Empty;
                PolicyDetail policyDetail = new PolicyDetail();
                policyDetail.Policy = new Policy();
                policyDetail.Policy.BroadLOBCd = "P";
                sSQL = "SELECT DISTINCT P.EFFECTIVE_DATE,P.EXPIRATION_DATE,P.POLICY_NUMBER,P.POLICY_LOB_CODE FROM CLAIM C INNER JOIN POLICY P ON  C.PRIMARY_POLICY_ID= P.POLICY_ID WHERE C.CLAIM_ID = " + iClaimId;
                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {

                    if (objRdr.Read())
                    {
                        DateTime effectiveDate = Conversion.ToDate(objRdr.GetString("EFFECTIVE_DATE"));
                        policyDetail.Policy.EffectiveDt = effectiveDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                        DateTime expirationDate = Conversion.ToDate(objRdr.GetString("EXPIRATION_DATE"));
                        policyDetail.Policy.ExpirationDt = expirationDate.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                        sSQL = "SELECT SHORT_CODE FROM CODES_V WHERE CODE_ID = " + objRdr.GetInt("POLICY_LOB_CODE");
                        using (DbReader objRdr1 = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {
                            if (objRdr1.Read())
                            {
                                policyDetail.Policy.LobCd = objRdr1.GetString("SHORT_CODE");
                            }
                        }

                        policyDetail.Policy.NaicCd = "";
                        policyDetail.Policy.PolicyNumber = objRdr.GetString("POLICY_NUMBER");

                    }
                }
                json = JsonConvert.SerializeObject(policyDetail);
                Console.WriteLine(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);

            }
            return json.Substring(1, json.Length - 2);
        }
        /// <summary>
        /// GetReserveAdjustment.
        /// </summary>
        /// <param name="oUserLogin"></param>
        /// <param name="iClientId"></param>
        /// <param name="FromDate"></param>
        /// <param name="iClaimId"></param>
        /// <returns></returns>
        public static string GetReserveAdjustment(UserLogin oUserLogin, int iClientId, string FromDate, int iClaimId)
        {
            string sSQL = string.Empty;
            string json = string.Empty;
            try
            {
                ReserveAdj reserveAdj = new ReserveAdj();
                reserveAdj.ReserveAdjustment = new List<ReserveAdjustment>();


                sSQL = "SELECT RESERVE_AMOUNT,DATE_ENTERED FROM RESERVE_HISTORY RH INNER JOIN CLAIM C ON C.CLAIM_ID=RH.CLAIM_ID WHERE C.CLAIM_ID = " + iClaimId;
                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRdr.Read())
                    {

                        ReserveAdjustment reserveAdjustment = new ReserveAdjustment();
                        reserveAdjustment.ReserveAdjustmentAmount = objRdr.GetDouble("RESERVE_AMOUNT");
                        DateTime reserveadjdt = Conversion.ToDate(objRdr.GetString("DATE_ENTERED"));
                        reserveAdjustment.ReserveAdjustmentDt = reserveadjdt.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                        reserveAdj.ReserveAdjustment.Add(reserveAdjustment);


                    }
                }
                json = JsonConvert.SerializeObject(reserveAdj);
                Console.WriteLine(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("1001 ^ *^*^ {0} ", ex.Message + " " + ex.InnerException);

            }
            return json.Substring(1, json.Length - 2);
        }
        #endregion IvansJsonMethods
    }


}
