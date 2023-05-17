using Claims.ImportTools;
namespace Claims.Scheduler.Ivans
{
    using Amazon.DynamoDBv2;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Jil;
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
    using static Claims.Scheduler.Ivans.Address;
    using static Claims.Scheduler.Ivans.ClaimantParty;
    using static Claims.Scheduler.Ivans.ClaimsInjury;
    using static Claims.Scheduler.Ivans.ClaimsPartyInfo;
    using static Claims.Scheduler.Ivans.Communication;
    using static Claims.Scheduler.Ivans.GeneralPartyInfo;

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
                    Response = "no record found";
                }
                else 
                {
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
            return sConfigJson;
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
                    if (ActivityNoteTypeIds.Length>0) {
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
            string DiaryActitvity = string.Empty;
            string ActivityNoteType = string.Empty;
            if (item.ShortCode.Equals("N"))
            {

                if (objConfig.ContainsKey("NoteTypeIds"))
                {
                    string sNoteTypeIds = JsonConvert.SerializeObject(objConfig["NoteTypeIds"]);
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
                if (objConfig.ContainsKey("DiaryName"))
                {
                    DiaryActitvity = Convert.ToString(objConfig["DiaryName"]);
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
        private  string GetIvansJson(UserLogin oUserLogin, string? sSQLForClaims, string FromDate, int iClientId)
        {
            string sClaimNumber = string.Empty;
            StringBuilder sbSQL = new StringBuilder();
            StringBuilder? json = new StringBuilder();
            int iClaimId = 0;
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

                    Root objRoot = new();
                    objRoot.ClaimNumber = sClaimNumber;

                    json.Append(JsonConvert.SerializeObject(objRoot.ClaimNumber).Substring(1, JsonConvert.SerializeObject(objRoot.ClaimNumber).Length - 2));
                    json.Append(",");

                    if (FromDate != null && iClaimId > 0)
                    {
                        json.AppendLine(GetClaimant(oUserLogin, iClaimId));
                        json.Append(",");
                    }
                }


            }
            return Convert.ToString(json);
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
        private  string IvansMain(UserLogin oUserLogin, int iClientId, int iOptionSetId, string TaskManagerDataSource, Microsoft.Extensions.Logging.ILogger jobLogger)
        {
            string? sConfigJson = string.Empty;
            string? FromDate = string.Empty;
            string? jsonForIvans = string.Empty;
            string? DttmLastRun = string.Empty;
            StringBuilder sSQL = new StringBuilder();
            Dictionary<string, object>? objConfig;

            sConfigJson = GetConfigJson(sSQL, sConfigJson, TaskManagerDataSource, iOptionSetId);


            if (!string.IsNullOrEmpty(sConfigJson))
            {
                objConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(sConfigJson);

                FromDate = (objConfig != null && objConfig.ContainsKey("FromDate") && string.IsNullOrEmpty(DttmLastRun)) ? Convert.ToString(objConfig["FromDate"]) : DttmLastRun;

                if (objConfig != null && objConfig.ContainsKey("ActivityIds"))
                {
                    string sActivityIds = JsonConvert.SerializeObject(objConfig["ActivityIds"]);
                    List<Codes>? ActivityIds = JsonConvert.DeserializeObject<List<Codes>>(sActivityIds);
                    sSQL.Clear();

                    if (ActivityIds != null && FromDate !=null)
                    {
                        for (int i1 = 0; i1 < ActivityIds.Count; i1++)
                        {
                            Codes? item = ActivityIds[i1];
                            sSQL.Append(GetAllClaimIds(objConfig, item, FromDate));
                        }
                    }
                }
                if (FromDate != null)
                {
                    jsonForIvans = GetIvansJson(oUserLogin, sSQL.ToString(), FromDate, iClientId);
                }
                jobLogger.LogInformation(Convert.ToString(jsonForIvans));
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
        private  string GetClaimant(UserLogin oUserLogin, int iClaimId)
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
                
                List<ClaimantParty> claimantPartiesList = new List<ClaimantParty>();


                using (DbReader objRdr = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {

                    while (objRdr.Read())
                    {
                        ClaimantParty claimantParties = new ClaimantParty();
                        ClaimsPartyInfo ClaimsPartyInfo = new ClaimsPartyInfo();
                        sSQL = "SELECT PI.PI_EID FROM CLAIM_X_POLICY CP INNER JOIN PERSON_INVOLVED PI ON PI.PARENT_ROW_ID=CP.POLICY_ID WHERE PI.PARENT_TABLE_NAME='POLICY' AND CP.CLAIM_ID = " + iClaimId;
                        using (DbReader objRdrEid = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            while (objRdrEid.Read())
                            {
                                ClaimsPartyInfo.ClaimsPartyReferenceNumber = objRdrEid.GetInt("PI_EID");
                            }
                        }


                        //Place code for claimantParties.claimsPartyInfo.reportedBy here after confirmation
                        sSQL = "SELECT DATE_REPORTED FROM EVENT E INNER JOIN CLAIM C ON E.EVENT_ID=C.EVENT_ID WHERE C.CLAIM_ID = " + iClaimId;
                        using (DbReader objRdrDt = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrDt.Read())
                            {
                                ClaimsPartyInfo.ReportedDate = objRdrDt.GetString("DATE_REPORTED");
                            }
                        }
                        
                        Address Address = new Address();

                        iClaimantEid = objRdr.GetInt("CLAIMANT_EID");

                        sSQL = "SELECT E.CITY,E.ZIP_CODE,E.STATE_ID, E.ADDR1, E.ADDR2, E.ADDR3, E.ADDR4 FROM ENTITY E WHERE E.ENTITY_ID = " + iClaimantEid;

                        using (DbReader objRdrAd = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                        {

                            if (objRdrAd.Read())
                            {
                                Address.City = objRdrAd.GetString("CITY");
                                Address.PostalCd = objRdrAd.GetString("ZIP_CODE");
                                state = objRdrAd.GetInt("STATE_ID");
                                sSQL = "SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID = " + state;
                                using (DbReader objRdrState = DbFactory.GetDbReader(oUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {
                                    if (objRdrState.Read())
                                    {
                                        Address.StateProvCd = objRdrState.GetString("STATE_ID");
                                    }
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
                        claimantPartiesList.Add(claimantParties);
                    }
                }
                json = JsonConvert.SerializeObject(claimantPartiesList);
               

            }

            catch (Exception ex)
            {
                this.jobLogger.LogError(ex.Message);
                throw;
            }
            return json.Substring(1, json.Length - 2);
        }

        
        #endregion IvansJsonMethods
    }


}
