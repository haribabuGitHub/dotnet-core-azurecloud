// <copyright file="SystemParameterHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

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
        internal void LoadGeneralSystemParameter(GeneralSystemParameter generalSystemParameter, LocalCache objCache, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            generalSystemParameter.TxtDaysnHours = (generalSystemParameter.EnhNoteTime > 0) ? generalSystemParameter.EnhNoteTime + " hours" : generalSystemParameter.EnhNoteTime + " hour";

            objHelper.SetOrghInfo(generalSystemParameter.AutoFillDpteid, objCache);
            objHelper.SetOrghInfo(generalSystemParameter.DepartmentCode, objCache);
            objHelper.SetOrghInfo(generalSystemParameter.DepartmentCode360, objCache);

            objHelper.SetCodeInfo(generalSystemParameter.CanvasDocumentType, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventTypeCode360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventStatusCode360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.PolicyLobCodeGC360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimTypeCodeGC360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.PolicyLobCodeVA360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimTypeCodeVA360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimStatusCode360, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventTypeCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.PolicyLobCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.EventStatusCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimTypeCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.ClaimStatusCode, objCache);
            objHelper.SetCodeInfo(generalSystemParameter.NoteTypeForMail, objCache);

            generalSystemParameter.TMEmailUsersList = objHelper.SetUserGroupList(generalSystemParameter.TMUserIdList, objCache, userLogin.DatabaseId, connectionStringKeys.RMXSecurity);
            generalSystemParameter.PSOEventTypes = objHelper.SetCodeListInfo(generalSystemParameter.PSOEventIdList, objCache);

            objHelper.SetUserInfo(generalSystemParameter, generalSystemParameter.StratawareUserID, userLogin.DatabaseId, connectionStringKeys.RMXSecurity, objCache);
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
            DbReader objRdr = null;
            List<IDictionary<string, object>> lstBankAccount = new List<IDictionary<string, object>>();
            dynamic objBankAccount = null;
            try
            {
                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT USE_SUB_ACCOUNT FROM SYS_PARMS"))
                {
                    if (objRdr.Read())
                    {
                        iFlag = objRdr.GetInt16("USE_SUB_ACCOUNT");
                    }
                }

                if (iFlag == 0)
                {
                    sSQL = "SELECT ACCOUNT_NAME,ACCOUNT_ID FROM ACCOUNT WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY ACCOUNT_NAME ASC";
                }
                else
                {
                    sSQL = "SELECT SUB_ACC_NAME,SUB_ROW_ID FROM BANK_ACC_SUB WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY SUB_ACC_NAME ASC";
                }

                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objRdr.Read())
                    {
                        objBankAccount = new ExpandoObject() as IDictionary<string, object>;
                        objBankAccount.name = objRdr.GetString("ACCOUNT_NAME");
                        objBankAccount.value = objRdr.GetInt32("ACCOUNT_ID");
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
        /// Load TPA Code Mappings.
        /// </summary>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>TPA Code Mappings.</returns>
        internal List<TPACodeMapping> LoadTPACodeMappings(UserLogin userLogin)
        {
            List<TPACodeMapping> lstTPACodeMappping = new List<TPACodeMapping>();
            TPACodeMapping objTPACodeMapping;
            try
            {
                string sSQL = "SELECT TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM FROM TPA_SYSTEM_NAME";
                using (DbReader objDbReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        objTPACodeMapping = new TPACodeMapping();
                        objTPACodeMapping.TPAId = objDbReader.GetInt32("TPA_ROW_ID");
                        objTPACodeMapping.TPASystemName = Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM_NAME"));
                        objTPACodeMapping.TPAName = Conversion.ConvertObjToStr(objDbReader.GetValue("TPA_SYSTEM"));
                        lstTPACodeMappping.Add(objTPACodeMapping);
                    }
                }

                return lstTPACodeMappping;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.GetTPAMapping.Error", userLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Add New TPA CodeMapping.
        /// </summary>
        /// <param name="tpaCodeMapping">tpaCodeMapping instance.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <param name="configKeys">appsetting keys.</param>
        /// <param name="connectionStringKeys">connectionString list.</param>
        /// <returns>TPA CodeMapping.</returns>
        internal TPACodeMapping AddNewMapping(TPACodeMapping tpaCodeMapping, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            int iTPACount = 0;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                string sSQLTPA = "SELECT COUNT(*) FROM TPA_SYSTEM_NAME WHERE TPA_SYSTEM_NAME = ~TPASystemName~";
                dictParams.Add("TPASystemName", tpaCodeMapping.TPASystemName);
                iTPACount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQLTPA, dictParams), userLogin.ClientId);

                if (iTPACount > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("TPACodeMapping.SaveTPA.Duplicate", userLogin.ClientId, userLogin.objUser.NlsCode.ToString());
                    objApiMessage.Type = MessageType.ERROR;
                    tpaCodeMapping.Errors.Add(objApiMessage);
                    return tpaCodeMapping;
                }
                else
                {
                    int iTPAId = Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "TPA_SYSTEM_NAME", userLogin.ClientId);
                    this.InsertTPAMapTablesIntoGlossary(userLogin, tpaCodeMapping.TPASystemName, iTPAId, configKeys, connectionStringKeys);
                    dictParams.Clear();
                    string sSQL = "INSERT INTO TPA_SYSTEM_NAME(TPA_ROW_ID,TPA_SYSTEM_NAME,TPA_SYSTEM)" +
                           "VALUES(~TPAId~,~TPASystemName~,~TPAName~)";
                    dictParams.Add("TPAId", iTPAId);
                    dictParams.Add("TPASystemName", tpaCodeMapping.TPASystemName);
                    dictParams.Add("TPAName", tpaCodeMapping.TPAName);
                    DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                    tpaCodeMapping.TPAId = iTPAId;
                    return tpaCodeMapping;
                }
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.SaveTPA.Error", userLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Delete TPA Code Mapping.
        /// </summary>
        /// <param name="tpaMappingId">tpaMapping Id.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>True if deleted.</returns>
        internal bool DeleteMapping(int tpaMappingId, UserLogin userLogin)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                dictParams.Add("TPAMAPPINGId", tpaMappingId);
                string sSQL = "SELECT TPI_TABLE_ID FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID = ~TPAMAPPINGId~";

                using (DbReader objReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    if (objReader.Read())
                    {
                        dictParams.Clear();
                        dictParams.Add("tpaTableId", objReader.GetInt("TPI_TABLE_ID"));
                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM GLOSSARY WHERE TABLE_ID = ~tpaTableId~", dictParams);
                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM GLOSSARY_TEXT WHERE TABLE_ID = ~tpaTableId~", dictParams);
                    }
                }

                dictParams.Clear();
                dictParams.Add("TPAMAPPINGId", tpaMappingId);
                sSQL = "DELETE FROM TPI_MAP_TABLES WHERE TPI_SYSTEM_ID = ~TPAMAPPINGId~";
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);

                sSQL = "DELETE FROM TPA_SYSTEM_NAME WHERE TPA_ROW_ID = ~TPAMAPPINGId~";
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TPACodeMapping.DeleteTPA.Error", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Load ClaimDeletion Users.
        /// </summary>
        /// <param name="userLogin">userLogin instance.</param>
        /// <param name="securityConStr">security Connection String.</param>
        /// <returns>ClaimDeletion Users.</returns>
        internal ClaimDeletion LoadClaimDeletionUsers(UserLogin userLogin, string securityConStr)
        {
            string sql = string.Empty;
            DbReader objReader = null;
            ClaimDeletion objClaimDeletion = new ClaimDeletion();
            dynamic objItem = null;
            Hashtable objHashForms = null;
            Hashtable objHashUsers = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            Dictionary<string, object> dictElement;

            try
            {
                objHashForms = new Hashtable();
                objHashUsers = new Hashtable();
                sql = "SELECT * FROM USER_GROUPS ORDER BY GROUP_NAME";
                objClaimDeletion.AvailableUserGroups = new List<IDictionary<string, object>>();
                objClaimDeletion.SelectedUserList = new List<Dictionary<string, object>>();

                using (objReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sql))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            objItem.value = objReader.GetInt32("GROUP_ID");
                            objItem.label = "*" + objReader.GetString("GROUP_NAME");
                            objClaimDeletion.AvailableUserGroups.Add(objItem);

                            objHashUsers.Add("g" + objReader["GROUP_ID"].ToString(), objReader["GROUP_NAME"].ToString());
                        }
                    }
                }

                dictParams.Add("DSNId", userLogin.DatabaseId);
                sql = "SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME, USER_DETAILS_TABLE.LOGIN_NAME FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID=USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID= ~DSNId~ ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME";

                using (objReader = DbFactory.ExecuteReader(securityConStr, sql, dictParams))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            objItem.value = objReader.GetInt32("USER_ID");
                            objItem.label = (objReader.GetString("FIRST_NAME") + " "
                               + objReader.GetString("LAST_NAME")).Trim() + " (" + objReader.GetString("LOGIN_NAME") + ")";
                            objClaimDeletion.AvailableUserGroups.Add(objItem);

                            objHashUsers.Add("u" + objReader["USER_ID"].ToString(), objItem.label);
                        }
                    }
                }

                sql = "SELECT * FROM CLAIMS_DEL_USERS WHERE CLAIMS_DEL_USERS.DATA_SOURCE_ID = ~DSNId~";
                using (objReader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            objItem = new ExpandoObject() as IDictionary<string, object>;
                            dictElement = new Dictionary<string, object>();
                            dictElement.Add("value", objReader.GetInt32("MEMBER_ID"));

                            if (objReader.GetBoolean("ISGROUP"))
                            {
                                dictElement.Add("usertype", "G");
                                if (objHashUsers.ContainsKey("g" + objReader["MEMBER_ID"].ToString()))
                                {
                                    dictElement.Add("title", objHashUsers["g" + objReader["MEMBER_ID"].ToString()].ToString());
                                }
                                else
                                {
                                    dictElement.Add("title", string.Empty);
                                }

                                if (string.IsNullOrEmpty(objClaimDeletion.SelectedUsers))
                                {
                                    objClaimDeletion.SelectedUsers = "g" + dictElement["value"];
                                }
                                else
                                {
                                    objClaimDeletion.SelectedUsers += "|" + "g" + dictElement["value"];
                                }
                            }
                            else
                            {
                                dictElement.Add("usertype", "U");
                                if (objHashUsers.ContainsKey("u" + objReader["MEMBER_ID"].ToString()))
                                {
                                    dictElement.Add("title", objHashUsers["u" + objReader["MEMBER_ID"].ToString()].ToString());
                                }
                                else
                                {
                                    dictElement.Add("title", string.Empty);
                                }

                                if (string.IsNullOrEmpty(objClaimDeletion.SelectedUsers))
                                {
                                    objClaimDeletion.SelectedUsers = "u" + dictElement["value"];
                                }
                                else
                                {
                                    objClaimDeletion.SelectedUsers += "|" + "u" + dictElement["value"];
                                }
                            }

                            objClaimDeletion.SelectedUserList.Add(dictElement);
                        }
                    }
                }

                return objClaimDeletion;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimDeletionTool.Get.Error"), p_objEx);
            }
            finally
            {
                if (objHashForms != null)
                {
                    objHashForms.Clear();
                }

                if (objHashUsers != null)
                {
                    objHashUsers.Clear();
                }
            }
        }

        /// <summary>
        /// Save ClaimDeletion User.
        /// </summary>
        /// <param name="claimDeletion">claimDeletion user instance.</param>
        /// <param name="userLogin">userLogin instance.</param>
        /// <returns>True if deleted.</returns>
        internal bool SaveUser(ClaimDeletion claimDeletion, UserLogin userLogin)
        {
            string sql = string.Empty;
            string[] arrUsers;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                dictParams.Add("DSNID", userLogin.DatabaseId);
                sql = "DELETE FROM CLAIMS_DEL_USERS WHERE  DATA_SOURCE_ID = ~DSNID~";
                DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);

                if (!string.IsNullOrEmpty(claimDeletion.SelectedUsers))
                {
                    arrUsers = claimDeletion.SelectedUsers.Split('|');
                    if (arrUsers.Length > 0)
                    {
                        for (int i = 0; i < arrUsers.Length; i++)
                        {
                            if (arrUsers[i].ToString().Trim() != string.Empty)
                            {
                                dictParams.Clear();
                                dictParams.Add("MEMBERID", arrUsers[i].ToString().Substring(1));
                                dictParams.Add("DSNID", userLogin.DatabaseId);
                                if (arrUsers[i].ToString().Substring(0, 1) == "g")
                                {
                                    dictParams.Add("ISGROUP", 1);
                                }
                                else
                                {
                                    dictParams.Add("ISGROUP", 0);
                                }

                                sql = "INSERT INTO CLAIMS_DEL_USERS(MEMBER_ID, DATA_SOURCE_ID,ISGROUP) VALUES(~MEMBERID~, ~DSNID~, ~ISGROUP~)";
                                DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);
                            }
                        }
                    }
                }

                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ClaimDeletionTool.Save.Error"), p_objEx);
            }
        }

        private bool InsertTPAMapTablesIntoGlossary(UserLogin userLogin, string p_SystemTableName, int iTPAid, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            DbReader objReader = null;
            int iCount = 0;
            int iPSTableId = 0;
            string sPSTableName = string.Empty;
            string sSQL = string.Empty;
            string sSQLInsert = string.Empty;
            int iRMXTableId = 0;
            int iRowId = 0;
            string sRMXTableName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            try
            {
                using (LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys))
                {
                    sSQL = "SELECT TPARISK_TABLE_NAME,TPARISK_ROW_ID FROM TPA_RISMASTER_TABLES";

                    using (objReader = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            dictParams.Clear();
                            sRMXTableName = objReader.GetString("TPARISK_TABLE_NAME");
                            iRowId = objReader.GetInt32("TPARISK_ROW_ID");
                            sPSTableName = p_SystemTableName + "_" + sRMXTableName;
                            iRMXTableId = objCache.GetTableId(sRMXTableName);
                            sSQL = "SELECT COUNT(TABLE_ID) FROM GLOSSARY WHERE SYSTEM_TABLE_NAME= ~TableName~";
                            dictParams.Add("TableName", sPSTableName);
                            iCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams), userLogin.ClientId);

                            if (iCount == 0)
                            {
                                sSQL = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
                                using (DbReader objReaderGlos = DbFactory.GetDbReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                                {
                                    if (objReaderGlos.Read())
                                    {
                                        iPSTableId = objReaderGlos.GetInt("NEXT_UNIQUE_ID");
                                        objReaderGlos.Close();
                                        dictParams.Clear();
                                        dictParams.Add("TABLEID", iPSTableId + 1);
                                        DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, "UPDATE GLOSSARY SET NEXT_UNIQUE_ID=~TABLEID~ WHERE SYSTEM_TABLE_NAME='GLOSSARY'", dictParams);
                                    }
                                }

                                // insert values into glossary table
                                dictParams.Clear();
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TableName", sPSTableName);
                                sSQLInsert = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) VALUES( ~TableId~ ,~TableName~,3,1,0,0,0,0,0)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                // insert values into GLOSSARY_TEXT table
                                dictParams.Clear();
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TableName", sPSTableName);
                                dictParams.Add("DateAdded", DateTime.Now.ToString("yyyyMMddHHmmss"));
                                dictParams.Add("DateUpdated", DateTime.Now.ToString("yyyyMMddHHmmss"));
                                dictParams.Add("AddedUser", userLogin.objUser.Name);
                                dictParams.Add("UpdatedUser", userLogin.objUser.Name);
                                sSQLInsert = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE ,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(~TableId~,~TableName~,1033,~DateAdded~,~DateUpdated~,~AddedUser~,~UpdatedUser~)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                // update glosary timestamp
                                string sTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm00");
                                dictParams.Clear();
                                dictParams.Add("TimeStamp", sTimeStamp);
                                dictParams.Add("TableName", sPSTableName);
                                sSQLInsert = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = ~TimeStamp~  WHERE SYSTEM_TABLE_NAME = ~TableName~";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);

                                dictParams.Clear();
                                dictParams.Add("RMXTableId", iRMXTableId);
                                dictParams.Add("TableId", iPSTableId);
                                dictParams.Add("TPAid", iTPAid);
                                sSQLInsert = "INSERT INTO TPI_MAP_TABLES(RMX_TABLE_ID,TPI_TABLE_ID,TPI_SYSTEM_ID) VALUES (~RMXTableId~,~TableId~,~TPAid~)";
                                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sSQLInsert, dictParams);
                            }
                        }
                    }
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                Log.Write(p_objRMExp.Message + " Stack Trace: " + p_objRMExp.StackTrace, Log.LOG_CATEGORY_DEFAULT, userLogin.ClientId);
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SetUpTPASystem.InsertTPAMapTablesIntoGlossary.Error", userLogin.ClientId), p_objExp);
            }
        }

        private void LoadDropDownLists(GeneralSystemParameter objGeneralSystemParameter, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            Dictionary<string, string> filteredResoureItem = new Dictionary<string, string>();
            dynamic objItem = null;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                    if (configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", objUserLogin.ClientId.ToString());
                    }

                    var response = httpClient.GetAsync("resource/pages/574");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            objGeneralSystemParameter.Errors.Add(objApiMessage);
                            return;
                        }
                    }
                }

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("incidentCollection")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "incidentCollection:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option2":
                            objItem.value = -1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "incidentCollection:option3":
                            objItem.value = -2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.IncidentCollectionList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("orgLevel")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "orgLevel:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option2":
                            objItem.value = 1005;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option3":
                            objItem.value = 1006;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option4":
                            objItem.value = 1007;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option5":
                            objItem.value = 1008;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option6":
                            objItem.value = 1009;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option7":
                            objItem.value = 1010;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option8":
                            objItem.value = 1011;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "orgLevel:option9":
                            objItem.value = 1012;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.OrgLevelList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("claimLob")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "claimLob:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option2":
                            objItem.value = 241;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "claimLob:option3":
                            objItem.value = 242;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.ClaimLobList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("ehnNotesSortList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "ehnNotesSortList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option3":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "ehnNotesSortList:option4":
                            objItem.value = 3;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.EhnNotesSortOrderList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("finHistoryEvalList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "finHistoryEvalList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "finHistoryEvalList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.FinHistoryEvalList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("autoPopulateClaimList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "autoPopulateClaimList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option1":
                            objItem.value = 3;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoPopulateClaimList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.AutoPopulateClaimDateRptList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("searchExternalPolicyList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "searchExternalPolicyList:option1":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "searchExternalPolicyList:option2":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.SearchExternalPolicyList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("taskManagerEmailList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "taskManagerEmailList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "taskManagerEmailList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.TaskManagerEmailList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("jurisInPolicyTrackingList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "jurisInPolicyTrackingList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "jurisInPolicyTrackingList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.JurisInPolicyTrackingList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("autoAssignAdjusterList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "autoAssignAdjusterList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "autoAssignAdjusterList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.AutoAssignAdjusterList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("fasSystemList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "fasSystemList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasSystemList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                    }
                }

                objGeneralSystemParameter.FASSystemList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = resoureItem.Where(x => x.Key.Contains("fasLocationList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "fasLocationList:option0":
                            objItem.value = 0;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasLocationList:option1":
                            objItem.value = 1;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        case "fasLocationList:option2":
                            objItem.value = 2;
                            objItem.label = item.Value;
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objGeneralSystemParameter.FASFileLocationList = lstItem;
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                objGeneralSystemParameter.Errors.Add(objApiMessage);
            }
        }
    }
}