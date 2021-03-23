// <copyright file="LobParameterHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing.Printing;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Utilities.Application.Models;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    /// LobParameter Helper Class.
    /// </summary>
    public class LobParameterHelper
    {
        /// <summary>
        /// Get Deductible Reserve Mapping Details.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="objCache">LocalCache  Instance.</param>
        /// <returns>Deductible Reserve Mapping List.</returns>
        internal List<DeductibleReserveMapping> GetDedResMappingDetails(int lobCode, UserLogin objUserLogin, LocalCache objCache)
        {
            List<DeductibleReserveMapping> lstDeductibleReserveMapping = new List<DeductibleReserveMapping>();
            DeductibleReserveMapping objDeductibleReserveMapping;
            string shortCode = string.Empty;
            string description = string.Empty;
            DbReader objReader = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                string sSQL = "SELECT ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE= ~LOBCODE~";
                dictParams.Add("LOBCODE", lobCode);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams))
                {
                    string sKey = string.Empty;
                    while (objReader.Read())
                    {
                        objDeductibleReserveMapping = new DeductibleReserveMapping();
                        objDeductibleReserveMapping.MappingRowId = objReader.GetInt32("ROW_ID");
                        objDeductibleReserveMapping.ReserveTypeId = objReader.GetInt32("RESERVE_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt32("RESERVE_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.ReserveType = shortCode + " " + description;
                        objDeductibleReserveMapping.DeductibleReserveTypeId = objReader.GetInt32("DED_RESERVE_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt32("DED_RESERVE_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.DeductibleReserveType = shortCode + " " + description;
                        objDeductibleReserveMapping.ReserveSubTypeId = objReader.GetInt32("RESERVE_SUB_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt32("RESERVE_SUB_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.ReserveSubType = shortCode + " " + description;
                        objDeductibleReserveMapping.TransactionTypeId = objReader.GetInt32("DED_TRANS_TYPE_CODE");
                        objCache.GetCodeInfo(objReader.GetInt32("DED_TRANS_TYPE_CODE"), ref shortCode, ref description);
                        objDeductibleReserveMapping.TransactionType = shortCode + " " + description;
                        lstDeductibleReserveMapping.Add(objDeductibleReserveMapping);
                    }
                }

                return lstDeductibleReserveMapping;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves Deductible Reserve Mapping.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="objDeductibleReserveMapping">DeductibleReserveMapping Instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <returns>True if saved.</returns>
        internal bool SaveDedReserveMapping(int lobCode, DeductibleReserveMapping objDeductibleReserveMapping, UserLogin objUserLogin)
        {
            bool bIsAvailable = false;
            DbReader objReader = null;
            List<string> columnData = new List<string>();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT INNER JOIN CLAIM ON RESERVE_CURRENT.CLAIM_ID = CLAIM.CLAIM_ID");
                sql.Append(" INNER JOIN CODES ON RESERVE_CURRENT.RESERVE_TYPE_CODE=CODES.CODE_ID INNER JOIN CODES PARENT ON CODES.RELATED_CODE_ID= PARENT.CODE_ID");
                sql.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                sql.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR FUNDS.STOP_PAY_FLAG != 0 )");
                sql.Append(" WHERE PARENT.SHORT_CODE = 'R' AND CLAIM.LINE_OF_BUS_CODE = ~LOBCODE~ AND RESERVE_TYPE_CODE NOT IN (SELECT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE = ~LOBCODE1~ AND DED_RESERVE_TYPE_CODE = ~DedResCODE~) AND RESERVE_TYPE_CODE = ~DedResCODE1~");
                dictParams.Add("LOBCODE", lobCode);
                dictParams.Add("LOBCODE1", lobCode);
                dictParams.Add("DedResCODE", objDeductibleReserveMapping.DeductibleReserveTypeId);
                dictParams.Add("DedResCODE1", objDeductibleReserveMapping.DeductibleReserveTypeId);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        columnData.Add(Convert.ToString(objReader.GetInt32("RESERVE_TYPE_CODE")));
                    }
                }

                // Checking if Deductible reserve type is already used in making collection.
                if (columnData.Contains(Convert.ToString(objDeductibleReserveMapping.DeductibleReserveTypeId)))
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.RecoveryReserveTypeAlreadyMapped.Error", objUserLogin.ClientId));
                }
                else
                {
                    dictParams.Remove("LOBCODE1");
                    dictParams.Remove("DedResCODE1");
                    // Checking if Deductible reserve type already mapped, if yes throw error to select other option
                    string sSQL = "SELECT COUNT(DED_RESERVE_TYPE_CODE) FROM DED_RESERVE_MAPPING WHERE LOB_CODE = ~LOBCODE~ AND DED_RESERVE_TYPE_CODE= ~DedResCODE~";
                    bIsAvailable = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams), objUserLogin.ClientId) > 0 ? true : false;

                    if (bIsAvailable)
                    {
                        throw new RMAppException(Globalization.GetString("RMUtilities.DeductibleReserveAlreadyMapped.Error", objUserLogin.ClientId));
                    }
                    else
                    {
                        dictParams.Clear();
                        sSQL = "INSERT INTO DED_RESERVE_MAPPING(ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE,LOB_CODE) VALUES( ~ROW_ID~ , ~ReserveType~, ~DedReserveType~ , ~ReserveSubType~ , ~DedTransType~ , ~LobCode~)";
                        dictParams.Add("ROW_ID", Utilities.GetNextUID(objUserLogin.objRiskmasterDatabase.ConnectionString, "DED_RESERVE_MAPPING", objUserLogin.ClientId));
                        dictParams.Add("ReserveType", objDeductibleReserveMapping.ReserveTypeId);
                        dictParams.Add("DedReserveType", objDeductibleReserveMapping.DeductibleReserveTypeId);
                        dictParams.Add("ReserveSubType", objDeductibleReserveMapping.ReserveSubTypeId);
                        dictParams.Add("DedTransType", objDeductibleReserveMapping.TransactionTypeId);
                        dictParams.Add("LobCode", lobCode);
                    }

                    DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);
                }

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", objUserLogin.ClientId), p_objExp);
            }
        }

        /// <summary>
        /// Deletes Deductible reserve mapping.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="mappingRowId">mapping RowId.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <returns>true if deleted.</returns>
        internal bool DeleteDedReserveMapping(int lobCode, int mappingRowId, UserLogin objUserLogin)
        {
            DbReader objReader = null;
            List<string> columnData = new List<string>();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT ");
                sql.Append("LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID ");
                sql.Append("LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR  FUNDS.STOP_PAY_FLAG != 0) ");
                sql.Append("WHERE RESERVE_TYPE_CODE IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE ROW_ID = ~ROW_ID~ AND LOB_CODE = ~LOBCODE~) ");
                dictParams.Add("ROW_ID", mappingRowId);
                dictParams.Add("LOBCODE", lobCode);
                using (objReader = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        columnData.Add(Convert.ToString(objReader.GetInt32(0)));
                    }
                }

                if (columnData.Count > 0)
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.DeletionOfRecoveryReserveTypeAlreadyMapped.Error", objUserLogin.ClientId));
                }

                string sSQL = "DELETE FROM DED_RESERVE_MAPPING WHERE ROW_ID IN(~ROW_ID~) AND LOB_CODE= ~LOBCODE~ ";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL, dictParams);

                dictParams.Remove("ROW_ID");
                string sSQLLob = "UPDATE SYS_PARMS_LOB SET ALLOW_TO_APPLY_DED = 0  WHERE LINE_OF_BUS_CODE= ~LOBCODE~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQLLob, dictParams);

                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Delete.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Loads ReserveType 
        /// </summary>
        /// <param name="objLobParameter">LobParameter Instance.</param>
        /// <param name="objUserLogin">UserLogin  Instance.</param>
        /// <param name="configKeys">Appsetting keys.</param>
        /// <param name="connectionStringKeys">connectionString List.</param>
        internal void LoadReserveType(LOBParameter objLobParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                objLobParameter.ReserveTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.ReserveTypeCodeIds, objCache);
            }
        }

            /// <summary>
            /// Loads LobParameter Details.
            /// </summary>
            /// <param name="objLobParameter">LobParameter Instance.</param>
            /// <param name="objUserLogin">UserLogin  Instance.</param>
            /// <param name="configKeys">Appsetting keys.</param>
            /// <param name="connectionStringKeys">connectionString List.</param>
            /// <param name="authToken">Authentication Token.</param>
            /// <param name="logger">Logger.</param>
            internal void LoadLobParameter(LOBParameter objLobParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken, ILogger logger)
        {
            if (objLobParameter.DoNothingFlag == -1)
            {
                objLobParameter.ClosedClaimListOptions = 0;
            }
            else if (objLobParameter.CloseSetNegativeReserveToZero == -1)
            {
                objLobParameter.ClosedClaimListOptions = 1;
            }
            else
            {
                objLobParameter.ClosedClaimListOptions = 3;
            }

            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                objLobParameter.ReserveTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.ReserveTypeCodeIds, objCache);
                objLobParameter.MedicalReserveTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.MedicalReserveTypeCodeIds, objCache);
                objLobParameter.AutoCloseTransTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.AutoCloseTransTypeCodeListIds, objCache);
                objLobParameter.AutoAdjustTransTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.AutoAdjustTransTypeCodeListIds, objCache);
                objLobParameter.RsvCollRsvTypeCodeList = objUtilitiesHelper.SetCodeListInfo(objLobParameter.RsvCollRsvTypeCodeListIds, objCache);
                objLobParameter.PerReserveTypesBalance = objUtilitiesHelper.SetCodeListInfo(objLobParameter.PerReserveTypesBalanceIds, objCache);
                objLobParameter.PerReserveTypesIncurred = objUtilitiesHelper.SetCodeListInfo(objLobParameter.PerReserveTypesIncurredIds, objCache);
                objLobParameter.DeductibleReservesTypeList = this.GetDeductibleReserveTypeList(objLobParameter.DeductibleReservesTypeIds, objCache);
            }

            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject resoureItem = default(JObject);
            dynamic objItem;
            int index = 1;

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
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                    }

                    var response = httpClient.GetAsync("pages/575/resources?format=all");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            objLobParameter.Errors.Add(objApiMessage);
                            return;
                        }
                    }
                }
                var resourceData = resoureItem["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("autoAdjustReserve")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "autoAdjustReserve_option1":
                            objItem.value = (int)ConstantId.Zero; ;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "autoAdjustReserve_option2":
                            objItem.value = (int)ConstantId.One; 
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objLobParameter.AutoAdjustReserveOptionsList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("closeReserve")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "closeReserve_option1":
                            objItem.value = (int)ConstantId.Zero;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "closeReserve_option2":
                            objItem.value = (int)ConstantId.One;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "closeReserve_option3":
                            objItem.value = (int)ConstantId.Three;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objLobParameter.CloseReserveOptionsList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("includeYear")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "includeYear_option1":
                            objItem.value = (int)ConstantId.Zero;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "includeYear_option2":
                            objItem.value = (int)ConstantId.One;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objLobParameter.ClaimOrEventYearList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                objLobParameter.DuplicateClaimCriteriaList = this.GetDuplicateClaimCriteriaList(objLobParameter.DuplicateClaimCriteria, objLobParameter.DuplicateNoOfDays, resoureItem);
                objLobParameter.PolicyDuplicateCriteriaList = this.GetPolicyDuplicateCriteriaList(objLobParameter.PolicyDuplicateCriteria, objLobParameter.PolClaimDupNoOfDays, resoureItem);

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("printerList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "printerList_option1":
                            objItem.value = (int)ConstantId.Zero;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                try
                {
                    foreach (string printer in PrinterSettings.InstalledPrinters)
                    {
                        if (printer == objLobParameter.PrinterName)
                        {
                            objLobParameter.PrinterId = index;
                        }

                        objItem = new ExpandoObject() as IDictionary<string, object>;
                        objItem.value = index;
                        objItem.label = printer;
                        index++;
                        lstItem.Add(objItem);
                    }
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    // Log PrinterList Load Error
                }

                objLobParameter.PrinterList = lstItem;

                objLobParameter.PaperBinList = this.LoadPaperBin(objLobParameter.PrinterName);

                using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
                {
                    objLobParameter.DeductibleReserveMappingList = this.GetDedResMappingDetails(objLobParameter.LineOfBusiness, objUserLogin, objCache);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                objLobParameter.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Loads Printer PaperBin.
        /// </summary>
        /// <param name="printerName">printer Name.</param>
        /// <returns>Printer PaperBin List.</returns>
        internal List<IDictionary<string, object>> LoadPaperBin(string printerName)
        {
            List<IDictionary<string, object>> lstPaperBin = new List<IDictionary<string, object>>();
            dynamic objItem;
            PrintDocument oPrintDocument = new PrintDocument();

            if (!string.IsNullOrEmpty(printerName))
            {
                oPrintDocument.PrinterSettings.PrinterName = printerName;
                foreach (PaperSource oPaperSource in oPrintDocument.PrinterSettings.PaperSources)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = oPaperSource.RawKind;
                    objItem.label = oPaperSource.SourceName;
                    lstPaperBin.Add(objItem);
                }
            }

            return lstPaperBin;
        }

        /// <summary>
        /// PreSave Validation for LobParameter.
        /// </summary>
        /// <param name="objLobParameter">LobParameter Instance.</param>
        internal void PreSaveLobParameter(LOBParameter objLobParameter)
        {

            switch (objLobParameter.ClosedClaimListOptions)
            {
                case 0:
                    objLobParameter.DoNothingFlag = -1;
                    break;
                case 1:
                    objLobParameter.CloseSetNegativeReserveToZero = -1;
                    break;
                case 3:
                    objLobParameter.CloseSetReserveToZero = -1;
                    break;
            }
            objLobParameter.ReserveTypeCodeIds = string.Empty;
            foreach (Codes code in objLobParameter.ReserveTypeCodeList)
            {
                objLobParameter.ReserveTypeCodeIds += code.Id + " ";
            }

            objLobParameter.MedicalReserveTypeCodeIds = string.Empty;
            foreach (Codes code in objLobParameter.MedicalReserveTypeCodeList)
            {
                objLobParameter.MedicalReserveTypeCodeIds += code.Id + " ";
            }

            objLobParameter.AutoCloseTransTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.AutoCloseTransTypeCodeList)
            {
                objLobParameter.AutoCloseTransTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.AutoAdjustTransTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.AutoAdjustTransTypeCodeList)
            {
                objLobParameter.AutoAdjustTransTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.RsvCollRsvTypeCodeListIds = string.Empty;
            foreach (Codes code in objLobParameter.RsvCollRsvTypeCodeList)
            {
                objLobParameter.RsvCollRsvTypeCodeListIds += code.Id + " ";
            }

            objLobParameter.PerReserveTypesBalanceIds = string.Empty;
            foreach (Codes code in objLobParameter.PerReserveTypesBalance)
            {
                objLobParameter.PerReserveTypesBalanceIds += code.Id + " ";
            }

            objLobParameter.PerReserveTypesIncurredIds = string.Empty;
            foreach (Codes code in objLobParameter.PerReserveTypesIncurred)
            {
                objLobParameter.PerReserveTypesIncurredIds += code.Id + " ";
            }
        }

        /// <summary>
        /// Saves Duplicate ClaimCriteria.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="dupCriteriaSelected">Selected Criteria.</param>
        /// <param name="dupNoOfDays">duplicate No. Of Days.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">Appsetting keys.</param>
        /// <param name="authToken">Authentication Token.</param>
        /// <returns>Duplicate ClaimCriteria List.</returns>
        internal List<IDictionary<string, object>> SaveDuplicateClaimCriteria(int lobCode, int dupCriteriaSelected, int dupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            JObject resoureItem = new JObject();
            try
            {
                dictParams.Add("LobCode", lobCode);
                dictParams.Add("DupNoOfDays", dupNoOfDays);
                dictParams.Add("dupCriteria", dupCriteriaSelected);
                string sql = "UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS= ~DupNoOfDays~ ,DUP_PAY_CRITERIA= ~dupCriteria~ WHERE LINE_OF_BUS_CODE= ~LobCode~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);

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

                    var response = httpClient.GetAsync("resource/pages/575");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            throw new RMAppException(errorMsg);
                        }
                    }
                }

                return this.GetDuplicateClaimCriteriaList(dupCriteriaSelected, dupNoOfDays, resoureItem);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves Duplicate Policy Criteria.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="polDupCriteriaSelected">policy DupCriteria Selected.</param>
        /// <param name="polDupNoOfDays">policy Dup No. Of Days.</param>
        /// <param name="objUserLogin">UserLogin Instacnce.</param>
        /// <param name="configKeys">Appsetting keys.</param>
        /// <param name="authToken">Authentication Token.</param>
        /// <returns>Duplicate Policy Criteria List.</returns>
        internal List<IDictionary<string, object>> SaveDuplicatePolicyCriteria(int lobCode, int polDupCriteriaSelected, int polDupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            JObject resoureItem = new JObject();
            try
            {
                dictParams.Add("LobCode", lobCode);
                dictParams.Add("PolicyDupNoOfDays", polDupNoOfDays);
                dictParams.Add("PolDupCriteria", polDupCriteriaSelected);
                string sql = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS = ~PolicyDupNoOfDays~ ,POL_DUP_CLM_CRITERIA= ~PolDupCriteria~ WHERE LINE_OF_BUS_CODE= ~LobCode~";
                DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);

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

                    var response = httpClient.GetAsync("resource/pages/575");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            resoureItem = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            string errorMsg = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            throw new RMAppException(errorMsg);
                        }
                    }
                }

                return this.GetPolicyDuplicateCriteriaList(polDupCriteriaSelected, polDupNoOfDays, resoureItem);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        private List<IDictionary<string, object>> GetDuplicateClaimCriteriaList(int selectedDupCriteria, int dupNoOfDays, JObject resoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem;
            var resourceData = resoureItem["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("dupClaimCriteria")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "dupClaimCriteria_option1":
                        objItem.value = (int)ConstantId.Zero;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option2":
                        objItem.value = (int)ConstantId.One;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option3":
                        objItem.value = (int)ConstantId.Two;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option4":
                        objItem.value = (int)ConstantId.Three;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupClaimCriteria_option5":
                        objItem.value = (int)ConstantId.Four;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        }

                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }

        private List<IDictionary<string, object>> GetPolicyDuplicateCriteriaList(int selectedDupCriteria, int dupNoOfDays, JObject resoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem;

            var resourceData = resoureItem["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("polClaimDuplicateCriteria")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "polClaimDuplicateCriteria_option1":
                        objItem.value = (int)ConstantId.Zero;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        }

                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }

        private List<IDictionary<string, object>> GetDeductibleReserveTypeList(string sourceCode, LocalCache objCache)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem;
            string[] sourceCodeArray = sourceCode.Split(' ');
            foreach (string codeId in sourceCodeArray)
            {
                if (!string.IsNullOrEmpty(codeId.Trim()))
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = Conversion.ConvertStrToInteger(codeId);
                    objItem.label = objCache.GetShortCode(objItem.value) + " " + objCache.GetCodeDesc(objItem.value);
                    lstItem.Add(objItem);
                }
            }

            return lstItem;
        }
    }
}
