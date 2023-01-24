// <copyright file="SystemParameterHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.JwtAuthenticator;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models;

    /// <summary>
    /// SystemParameter Helper Class.
    /// </summary>
    internal class SystemParameterHelper
    {
        /// <summary>
        /// Loads General System Parameter ListItems.
        /// </summary>
        /// <param name="generalSystemParameter"> GeneralSystemParameter Instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        /// <param name="userLogin">Userlogin instance.</param>
        /// <param name="configKeys">Appsetting Keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <param name="authToken">Authentication Token.</param>
        /// <param name="logger">Logger Instance to log Errors.</param>
        internal void LoadGeneralSystemParameter(GeneralSystemParameter generalSystemParameter, LocalCache objCache, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            generalSystemParameter.TxtDaysnHours = (generalSystemParameter.EnhNoteTime > 0) ? generalSystemParameter.EnhNoteTime + " hours" : generalSystemParameter.EnhNoteTime + " hour";
            generalSystemParameter.IsOracleDataBase = userLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE) ? true : false;
            objHelper.SetOrghInfo(generalSystemParameter.AutoFillDpteid, objCache);
            objHelper.SetOrghInfo(generalSystemParameter.DepartmentCode, objCache);
            objHelper.SetOrghInfo(generalSystemParameter.RSDepartment, objCache);

            objHelper.SetCodeInfo(generalSystemParameter.CanvasDocumentType, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.AmaliReserveType, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.AmaliTransType, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.AmaliReserveSubType, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventTypeCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.PolicyLobCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventStatusCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimTypeCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimStatusCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.NoteTypeForMail, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.RSFnolStatusCode, objCache);

            generalSystemParameter.TMDiaryUsersList = objHelper.SetUserGroupList(generalSystemParameter.TMDiaryUserIdList, objCache, userLogin.DatabaseId, connectionStringKeys.RMXSecurity);
            generalSystemParameter.TMEmailUsersList = objHelper.SetUserGroupList(generalSystemParameter.TMUserIdList, objCache, userLogin.DatabaseId, connectionStringKeys.RMXSecurity);
            generalSystemParameter.RSDiaryUsersList = objHelper.SetUserGroupList(generalSystemParameter.RSDiaryUserIdList, objCache, userLogin.DatabaseId, connectionStringKeys.RMXSecurity);
            generalSystemParameter.PSOEventTypes = objHelper.SetCodeListInfo(generalSystemParameter.PSOEventIdList, objCache);
            generalSystemParameter.RSClaimType = objHelper.SetCodeListInfo(generalSystemParameter.RSClaimTypeIdList, objCache);

            objHelper.SetUserInfo(generalSystemParameter, generalSystemParameter.StratawareUserID, userLogin.DatabaseId, connectionStringKeys.RMXSecurity, objCache);
            objHelper.SetDocAttachmentDeafultUserInfo(generalSystemParameter, generalSystemParameter.DocAttachNotficationDefaultUser, userLogin, connectionStringKeys.RMXSecurity, objCache);
            this.LoadTandEBankAcc(generalSystemParameter, userLogin);
            this.LoadDropDownLists(generalSystemParameter, userLogin, configKeys, authToken);
        }

        /// <summary>
        /// Loadc TandEBankAcc List.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter Instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        internal void LoadTandEBankAcc(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin)
        {
            int iFlag = 0;
            string sSQL = string.Empty;
            List<IDictionary<string, object>> lstBankAccount = new List<IDictionary<string, object>>();
            dynamic objBankAccount = null;
            try
            {
                using (DbReader objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT USE_SUB_ACCOUNT FROM SYS_PARMS"))
                {
                    if (objRdr.Read())
                    {
                        iFlag = objRdr.GetInt16("USE_SUB_ACCOUNT");
                    }
                }

                if (iFlag == 0)
                {
                    sSQL = "SELECT ACCOUNT_NAME ACCOUNT,ACCOUNT_ID ID FROM ACCOUNT WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY ACCOUNT_NAME ASC";
                }
                else
                {
                    sSQL = "SELECT SUB_ACC_NAME ACCOUNT,SUB_ROW_ID ID FROM BANK_ACC_SUB WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY SUB_ACC_NAME ASC";
                }

                using (DbReader objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRdr.Read())
                    {
                        objBankAccount = new ExpandoObject() as IDictionary<string, object>;
                        objBankAccount.label = objRdr.GetString("ACCOUNT");
                        objBankAccount.value = objRdr.GetInt32("ID");
                        lstBankAccount.Add(objBankAccount);
                    }
                }

                objGeneralSystemParameter.BankAccountList = lstBankAccount;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.LoadTandEBankAcc.Err", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// PostSave method for General System Parameter.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">AppSetting Keys.</param>
        /// <param name="authToken">Authentication  Token.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        internal void PostSave(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin, IConfiguration configKeys, string authToken, ConnectionStrings connectionStringKeys)
        {
            this.UpdatePrefXML(objGeneralSystemParameter.IgnoreSSNChecking, objUserLogin);
            this.ProcessWorkflowAudience(objGeneralSystemParameter.UseWorkflow, objGeneralSystemParameter.WorkflowUrl, connectionStringKeys.SessionDataSource);

            try
            {
                new UtilitiesHelper().ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "riskmasterapi/syssettings/clear");
            }
            catch (Exception)
            {
                ApiMessage objApiMessage = new ApiMessage();
                objApiMessage.Message = Globalization.GetString("SysSettings.Delete", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString());
                objApiMessage.Type = MessageType.ERROR;
                objGeneralSystemParameter.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// This function updates the user pref xml for the value of  ignoring SSN check.
        /// </summary>
        /// <param name="ignoreSSN">Whether to ignore SSN check or not.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        private void UpdatePrefXML(bool ignoreSSN, UserLogin objUserLogin)
        {
            string sSQL = string.Empty;
            string sXml = string.Empty;
            XmlDocument objPrefXml = new XmlDocument();

            try
            {
                string sql = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + objUserLogin.objUser.UserId;
                sXml = Convert.ToString(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sql));
                if (string.IsNullOrEmpty(sXml))
                {
                    sXml = "<setting><IgnoreSSNChecking>";
                    sXml = ignoreSSN ? sXml + "1" + "</IgnoreSSNChecking></setting>" : sXml + "0" + "</IgnoreSSNChecking></setting>";

                    this.SaveUserPrefXML(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.objUser.UserId, sXml, true);
                }
                else
                {
                    objPrefXml.LoadXml(sXml);
                    XmlElement objElem = (XmlElement)objPrefXml.SelectSingleNode("//IgnoreSSNChecking");

                    if (objElem == null)
                    {
                        objElem = objPrefXml.CreateElement("IgnoreSSNChecking");
                        objPrefXml.SelectSingleNode("//setting").AppendChild(objElem);
                    }

                    objElem.InnerText = ignoreSSN ? "1" : "0";
                    this.SaveUserPrefXML(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.objUser.UserId, objPrefXml.InnerXml, false);
                }
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("EntitySSNCheck.IgnoreSSNChecking.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        private void ProcessWorkflowAudience(bool useWorkFlow, string workflowUrl, string sessionConnectionString)
        {
            if (string.IsNullOrEmpty(workflowUrl))
            {
                return;
            }

            string audienceName = "WORKFLOW";
            try
            {
                string allowedOrigin;
                try
                {
                    Uri uriAddress = new Uri(workflowUrl);
                    allowedOrigin = uriAddress.GetLeftPart(UriPartial.Authority);
                }
                catch
                {
                    allowedOrigin = workflowUrl;
                }

                this.ProcessAudience(useWorkFlow, audienceName, allowedOrigin, sessionConnectionString);
            }
            catch
            {
                throw;
            }
        }

        private bool ProcessAudience(bool useWorkFlow, string audienceName, string allowedOrigin, string connectionString)
        {
            bool success = false;
            StringBuilder sSQL = new StringBuilder();
            try
            {
                int defaultTPPartnerValue = -1;
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                sSQL.Append("SELECT COUNT(ID) FROM JWT_AUDIENCE_CONFIG WHERE NAME = ~NAME~");
                dictParams.Add("NAME", audienceName);
                int result;
                int.TryParse(Convert.ToString(DbFactory.ExecuteScalar(connectionString, Convert.ToString(sSQL), dictParams)), out result);
                sSQL.Clear();
                dictParams = new Dictionary<string, object>();

                if (result.Equals(default(int)))
                {
                    JwtAuthHelper jwtAuthHelper = new JwtAuthHelper(connectionString);

                    int intRowID = default(int);
                    bool bRowId = int.TryParse(DbFactory.ExecuteScalar(connectionString, "SELECT MAX(ID) FROM JWT_AUDIENCE_CONFIG").ToString(), out intRowID);
                    sSQL.Append("INSERT INTO JWT_AUDIENCE_CONFIG ( ID, NAME, SECRET, LIFETIME, ALLOWED_ORIGIN, ACTIVE, IS_DATA_COLLECTION, IS_TP_PARTNER)")
                    .Append(" VALUES (~ID~, ~NAME~, ~SECRET~, ~LIFETIME~, ~ALLOWED_ORIGIN~, ~ACTIVE~, ~DATACOLLECTION~, ~IS_TP_PARTNER~)");
                    dictParams.Add("ID", intRowID + 1);
                    dictParams.Add("NAME", audienceName);
                    dictParams.Add("SECRET", jwtAuthHelper.GenerateSecret(audienceName));
                    dictParams.Add("LIFETIME", -1);
                    dictParams.Add("ALLOWED_ORIGIN", allowedOrigin);
                    dictParams.Add("ACTIVE", 1);
                    dictParams.Add("DATACOLLECTION", 0);
                    dictParams.Add("IS_TP_PARTNER", defaultTPPartnerValue);
                    success = DbFactory.ExecuteNonQuery(connectionString, sSQL.ToString(), dictParams) > 0 ? true : false;
                }
                else
                {
                    string sqlQuery = $"UPDATE JWT_AUDIENCE_CONFIG SET ACTIVE ={(useWorkFlow ? 1 : 0)}, IS_TP_PARTNER= {defaultTPPartnerValue}, ALLOWED_ORIGIN = '{allowedOrigin}'  WHERE NAME= '{audienceName}'";
                    DbFactory.ExecuteScalar(connectionString, sqlQuery);
                    success = true;
                }
            }
            catch
            {
                return false;
            }

            return success;
        }

        /// <summary>
        /// Method to update user pref xml.
        /// </summary>
        /// <param name="connstring">Connection string.</param>
        /// <param name="userID">User id.</param>
        /// <param name="xml">xml string.</param>
        /// <param name="isNewRecord">Is New Record.</param>
        private void SaveUserPrefXML(string connstring, long userID, string xml, bool isNewRecord)
        {
            string updateSql = string.Empty;
            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(connstring))
                {
                    objConn.Open();
                    using (DbCommand objCommand = objConn.CreateCommand())
                    {
                        if (isNewRecord)
                        {
                            updateSql = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + userID + ", ~PXML~)";
                        }
                        else
                        {
                            updateSql = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + userID;
                        }

                        objCommand.Parameters.Clear();
                        DbParameter objParam = objCommand.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = xml;
                        objParam.ParameterName = "PXML";
                        objParam.SourceColumn = "PREF_XML";
                        objCommand.Parameters.Add(objParam);
                        objCommand.CommandText = updateSql;
                        objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Loads the drop down lists.
        /// </summary>
        /// <param name="objGeneralSystemParameter">The object general system parameter.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="authToken">The authentication token.</param>
        /// <param name="logger">The logger.</param>
        private void LoadDropDownLists(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem = null;

            try
            {
                JObject jobject = default(JObject);
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                    if (configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                    }

                    var response = httpClient.GetAsync("pages/574/resources?format=all");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            ApiMessage objApiMessage = new ApiMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            objGeneralSystemParameter.Errors.Add(objApiMessage);
                            return;
                        }
                    }
                }

                var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);

                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("incidentCollection")).ToDictionary(x => x.Key, x => x.Value);
                this.IncidentCollectionList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("orgLevel")).ToDictionary(x => x.Key, x => x.Value);
                this.OrgLevelList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("claimLob")).ToDictionary(x => x.Key, x => x.Value);
                this.ClaimLobList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("ehnNotesSortList")).ToDictionary(x => x.Key, x => x.Value);
                this.EhnNotesSortOrderList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("finHistoryEvalList")).ToDictionary(x => x.Key, x => x.Value);
                this.FinHistoryEvalList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("autoPopulateClaimList")).ToDictionary(x => x.Key, x => x.Value);
                this.AutoPopulateClaimDateRptList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("searchExternalPolicyList")).ToDictionary(x => x.Key, x => x.Value);
                this.SearchExternalPolicyList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("taskManagerEmailList")).ToDictionary(x => x.Key, x => x.Value);
                this.TaskManagerEmailList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("jurisInPolicyTrackingList")).ToDictionary(x => x.Key, x => x.Value);
                this.JurisInPolicyTrackingList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("autoAssignAdjusterList")).ToDictionary(x => x.Key, x => x.Value);
                this.AutoAssignAdjusterList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("enhancedNotesThresholdList")).ToDictionary(x => x.Key, x => x.Value);
                this.EnhancedNotesThresholdList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("fasSystemList")).ToDictionary(x => x.Key, x => x.Value);
                this.FASSystemList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("docAttachNotificationOptionList")).ToDictionary(x => x.Key, x => x.Value);
                this.DocAttachNotificationOptionList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("notifyAdjusterOptionList")).ToDictionary(x => x.Key, x => x.Value);
                this.NotifyAdjusterOptionList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("fasLocationList")).ToDictionary(x => x.Key, x => x.Value);
                this.FASFileLocationList(filteredResoureItem, ref objGeneralSystemParameter);

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("importToolFileLocationList")).ToDictionary(x => x.Key, x => x.Value);
                this.ImportToolFileLocationList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("importToolDbTypeList")).ToDictionary(x => x.Key, x => x.Value);
                this.ImportToolDbTypeList(filteredResoureItem, ref objGeneralSystemParameter);
                filteredResoureItem.Clear();
            }
            catch (Exception ex)
            {
                ApiMessage objApiMessage = new ApiMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                objGeneralSystemParameter.Errors.Add(objApiMessage);
            }
        }

        private void IncidentCollectionList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "incidentCollection:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "incidentCollection:option2":
                        objItem.value = -1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "incidentCollection:option3":
                        objItem.value = -2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.IncidentCollectionList = lstItem;
        }

        private void OrgLevelList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "orgLevel:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option2":
                        objItem.value = 1005;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option3":
                        objItem.value = 1006;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option4":
                        objItem.value = 1007;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option5":
                        objItem.value = 1008;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option6":
                        objItem.value = 1009;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option7":
                        objItem.value = 1010;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option8":
                        objItem.value = 1011;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option9":
                        objItem.value = 1012;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.OrgLevelList = lstItem;
        }

        private void ClaimLobList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject();
                switch (item.Key)
                {
                    case "claimLob:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimLob:option2":
                        objItem.value = 241;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimLob:option3":
                        objItem.value = 242;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.ClaimLobList = lstItem;
        }

        private void EhnNotesSortOrderList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "ehnNotesSortList:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "ehnNotesSortList:option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "ehnNotesSortList:option3":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "ehnNotesSortList:option4":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.EhnNotesSortOrderList = lstItem;
        }

        private void FinHistoryEvalList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "finHistoryEvalList:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "finHistoryEvalList:option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.FinHistoryEvalList = lstItem;
        }

        private void AutoPopulateClaimDateRptList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "autoPopulateClaimList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "autoPopulateClaimList:option1":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "autoPopulateClaimList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.AutoPopulateClaimDateRptList = lstItem;
        }

        private void SearchExternalPolicyList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "searchExternalPolicyList:option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "searchExternalPolicyList:option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.SearchExternalPolicyList = lstItem;
        }

        private void TaskManagerEmailList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "taskManagerEmailList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "taskManagerEmailList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "taskManagerEmailList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.TaskManagerEmailList = lstItem;
        }

        private void JurisInPolicyTrackingList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "jurisInPolicyTrackingList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "jurisInPolicyTrackingList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "jurisInPolicyTrackingList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.JurisInPolicyTrackingList = lstItem;
        }

        private void AutoAssignAdjusterList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "autoAssignAdjusterList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "autoAssignAdjusterList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "autoAssignAdjusterList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.AutoAssignAdjusterList = lstItem;
        }

        private void EnhancedNotesThresholdList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "enhancedNotesThresholdList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "enhancedNotesThresholdList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.EnhancedNotesThresholdList = lstItem;
        }

        private void FASSystemList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "fasSystemList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "fasSystemList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                }
            }

            objGeneralSystemParameter.FASSystemList = lstItem;
        }

        private void DocAttachNotificationOptionList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "docAttachNotificationOptionList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "docAttachNotificationOptionList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "docAttachNotificationOptionList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "docAttachNotificationOptionList:option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.DocAttachNotificationOptionList = lstItem;
        }

        private void FASFileLocationList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "fasLocationList:option0":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "fasLocationList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "fasLocationList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.FASFileLocationList = lstItem;
        }

        private void ImportToolFileLocationList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "importToolFileLocationList:option0":
                        objItem.value = "SHAREDPATH";
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "importToolFileLocationList:option1":
                        objItem.value = "SFTP";
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "importToolFileLocationList:option2":
                        objItem.value = "S3AWS";
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.ImportToolFileLocationList = lstItem;
        }

        private void ImportToolDbTypeList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "importToolDbTypeList:option0":
                        objItem.value = "MONGO";
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "importToolDbTypeList:option1":
                        objItem.value = "POSTGRE";
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.ImportToolDbTypeList = lstItem;
        }

        private void NotifyAdjusterOptionList(Dictionary<string, object> filteredResoureItem, ref GeneralSystemParameter objGeneralSystemParameter)
        {
            dynamic objItem = null;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "notifyAdjusterOptionList:option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "notifyAdjusterOptionList:option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objGeneralSystemParameter.NotifyAdjusterOptionList = lstItem;
        }
    }
}