// <copyright file="PaymentParameterHelper.cs" company="PlaceholderCompany">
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
    using System.Xml.Linq;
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

    /// <summary>
    /// Helper class for Payment Parameter Setup.
    /// </summary>
    internal class PaymentParameterHelper
    {
        /// <summary>
        /// Loads Payment Parameter Properties.
        /// </summary>
        /// <param name="objPaymentParameter">Payment Parameter instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">AppSetting Configuration.</param>
        /// <param name="connectionStringKeys">ConnectionString List.</param>
        /// <param name="authToken">Authen.</param>
        /// <param name="logger">Logger.</param>
        internal void LoadPaymentParameter(PaymentParameter objPaymentParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken, ILogger logger)
        {
            objPaymentParameter.SelectedLob = Convert.ToInt32(objPaymentParameter.LobList.FirstOrDefault()["value"]);
            objPaymentParameter.SelectedPolicyLob = Convert.ToInt32(objPaymentParameter.PolicyLobList.FirstOrDefault()?["value"]);
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                objPaymentParameter.TransactionTypeCodesList = objUtilitiesHelper.SetCodeListInfo(objPaymentParameter.TransactionTypeCodeIds, objCache);
                objPaymentParameter.DistributionTypeList = this.GetDistributionTypeList(objPaymentParameter.DistributionTypeId, objCache);
            }

            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject jobject = default(JObject);
            IDictionary<string, object> objItem;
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

                    var response = httpClient.GetAsync("pages/576/resources?format=all");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            objPaymentParameter.Errors.Add(objApiMessage);
                            return;
                        }
                    }
                }

                var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                objPaymentParameter.OrgBillReviewFeeList = objUtilitiesHelper.LoadOrgHierarchy(objUserLogin.objRiskmasterDatabase.ConnectionString);
                objPaymentParameter.OrgLevelList = objUtilitiesHelper.GetOrgLevelList(((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());
                
                objPaymentParameter.EftCheckDateList= objUtilitiesHelper.GetChkEftDateList(((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());
               
                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("printCheck")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "printCheck_option1":
                            objItem.Add("value", (int)ConstantId.Zero);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "printCheck_option2":
                            objItem.Add("value", (int)ConstantId.One);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "printCheck_option3":
                            objItem.Add("value", (int)ConstantId.Two);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "printCheck_option4":
                            objItem.Add("value", (int)ConstantId.Three);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "printCheck_option5":
                            objItem.Add("value", (int)ConstantId.Four);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "printCheck_option6":
                            objItem.Add("value", (int)ConstantId.Five);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                    }
                }

                objPaymentParameter.PrintCheckToFileList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("timeFrame")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "timeFrame_option1":
                            objItem.Add("value", (int)ConstantId.Zero);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "timeFrame_option2":
                            objItem.Add("value", (int)ConstantId.One);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objPaymentParameter.TimeFrameList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("financialKeyFilter")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "financialKeyFilter_option1":
                            objItem.Add("value", (int)ConstantId.Zero);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "financialKeyFilter_option2":
                            objItem.Add("value", (int)ConstantId.MinusOne);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objPaymentParameter.FinancialKeyFilterList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("scheduleDay")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "scheduleDay_option1":
                            objItem.Add("value", (int)ConstantId.Zero);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "scheduleDay_option2":
                            objItem.Add("value", (int)ConstantId.One);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "scheduleDay_option3":
                            objItem.Add("value", (int)ConstantId.Two);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "scheduleDay_option4":
                            objItem.Add("value", (int)ConstantId.Three);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                objPaymentParameter.SchedulecheckList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("printerList")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "printerList_option1":
                            objItem.Add("value", (int)ConstantId.Zero);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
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
                        if (printer == objPaymentParameter.PrinterName)
                        {
                            objPaymentParameter.PrinterId = index;
                        }

                        objItem = new Dictionary<string, object>
                    {
                        { "value", index },
                        { "label", printer },
                    };
                        index++;
                        lstItem.Add(objItem);
                    }
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    // Log PrinterList Load Error
                }

                objPaymentParameter.PrinterList = lstItem;
                objPaymentParameter.PrinterPaperBinList = this.LoadPaperBin(objPaymentParameter.PrinterName);
                objPaymentParameter.DupCriteriaList = this.GetDuplicatePaymentCriteriaList(objPaymentParameter.DupCriteria, objPaymentParameter.DuplicateNoOfDays, ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());
                this.GetPaymentNotificationList(objUserLogin, ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>(), ref objPaymentParameter);
                objPaymentParameter.OrderBankAccountList = this.GetOrderBankAcctList(((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());
                objPaymentParameter.FinancialKeyList = this.ParseFinancialKeys(objPaymentParameter.FinancialKeyList);
                objPaymentParameter.PaymentNotificationList = this.GetPaymentNotification(objPaymentParameter.PaymentNotificationList);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                objPaymentParameter.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// PreSave method for PaymentParameter setup.
        /// </summary>
        /// <param name="objPaymentParameter">Payment Parameter instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        internal void PreSavePaymentParameter(PaymentParameter objPaymentParameter, UserLogin objUserLogin)
        {
            objPaymentParameter.TransactionTypeCodeIds = string.Empty;
            foreach (Codes code in objPaymentParameter.TransactionTypeCodesList)
            {
                objPaymentParameter.TransactionTypeCodeIds += code.Id + " ";
            }

            objPaymentParameter.DistributionTypeId = string.Empty;
            foreach (IDictionary<string, object> code in objPaymentParameter.DistributionTypeList)
            {
                objPaymentParameter.DistributionTypeId += code.FirstOrDefault().Key + " ";
            }
        }

        /// <summary>
        /// Get Message Template for Deletion financil Key.
        /// </summary>
        /// <param name="keyId">schedue Id.</param>
        /// <returns>XElement.</returns>
        internal XElement GetMessageTemplateForDeletion(int keyId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>772f8091-0f7e-4360-9477-c2ebdd98baae</Authorization>");
            sXml = sXml.Append("<Call><Function>");
            sXml = sXml.Append("FinancialKeyAdaptor.Delete");
            sXml = sXml.Append("</Function></Call><Document><Document><FunctionToCall/>");
            sXml = sXml.Append("<DeletionId>");
            sXml = sXml.Append(keyId);
            sXml = sXml.Append("</DeletionId>");
            sXml = sXml.Append("</Document></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Get Message Template for Saving financil Key.
        /// </summary>
        /// <param name="objFinancialKeySetup">Financial Key Setup Model.</param>
        /// <returns>XElement.</returns>
        internal string GetMessageTemplateForSave(FinancialKeySetup objFinancialKeySetup)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml = sXml.Append("<Call><Function>FinancialKeyAdaptor.SaveFinancialKey</Function></Call><Document><SaveFinancialKey><FinancialKey>");
            sXml = sXml.Append("<UseClaimant>");
            sXml = sXml.Append(objFinancialKeySetup.UseClaimaint);
            sXml = sXml.Append("</UseClaimant>");
            sXml = sXml.Append("<UseRsvType>");
            sXml = sXml.Append(objFinancialKeySetup.UseReserveType);
            sXml = sXml.Append("</UseRsvType>");
            sXml = sXml.Append("<UseRsvSubType>");
            sXml = sXml.Append(objFinancialKeySetup.UseSubreserveType);
            sXml = sXml.Append("</UseRsvSubType>");
            sXml = sXml.Append("<UseCoverage>");
            sXml = sXml.Append(objFinancialKeySetup.UsePolicyCoverage);
            sXml = sXml.Append("</UseCoverage>");
            sXml = sXml.Append("<UseLossType>");
            sXml = sXml.Append(objFinancialKeySetup.UseLossType);
            sXml = sXml.Append("</UseLossType>");
            sXml = sXml.Append("</FinancialKey>");
            sXml = sXml.Append("<PolicyLOB>");
            sXml = sXml.Append(objFinancialKeySetup.PolicyLob);
            sXml = sXml.Append("</PolicyLOB>");
            sXml = sXml.Append("<ClaimType>");
            sXml = sXml.Append(objFinancialKeySetup.ClaimType);
            sXml = sXml.Append("</ClaimType>");
            sXml = sXml.Append("<UsePolicyLOBFilter>");
            sXml = sXml.Append(objFinancialKeySetup.UsePolicyLOBFilter);
            sXml = sXml.Append("</UsePolicyLOBFilter>");
            sXml = sXml.Append("<PolicySystemId>");
            sXml = sXml.Append(objFinancialKeySetup.PolicySystemId);
            sXml = sXml.Append("</PolicySystemId>");

            sXml = sXml.Append("<SelectedLOB>");
            sXml = sXml.Append(objFinancialKeySetup.Lob);
            sXml = sXml.Append("</SelectedLOB>");
            sXml = sXml.Append("<RowId>");
            sXml = sXml.Append(objFinancialKeySetup.RowId);
            sXml = sXml.Append("</RowId>");
            sXml = sXml.Append(" </SaveFinancialKey></Document></Message>");
            return sXml.ToString();
        }

        /// <summary>
        /// Get Message Template for Financial Key Data.
        /// </summary>
        /// <param name="lobId">Lob id.</param>
        /// <returns>XElement.</returns>
        internal string GetFinancialDataMessageTemplate(int lobId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            sXml = sXml.Append("<Call><Function>FinancialKeyAdaptor.GetData</Function></Call><Document><GetData><GetPolicyLOBs></GetPolicyLOBs>");
            sXml = sXml.Append("<SelectedLOB>" + lobId + "</SelectedLOB>");
            sXml = sXml.Append("<GetClaimTypes></GetClaimTypes><UsePolicyLOBFilter></UsePolicyLOBFilter><DefaultKeyDefined></DefaultKeyDefined><UsePSI></UsePSI></GetData></Document></Message>");

            return sXml.ToString();
        }

        /// <summary>
        /// Parse Financial Key Data.
        /// </summary>
        /// <param name="financialKeys">Financial key list.</param>
        /// <returns>Financial keys.</returns>
        internal List<Dictionary<string, object>> ParseFinancialKeys(List<Dictionary<string, object>> financialKeys)
        {
            List<string> controlNames = new List<string>() { "useClaimaint", "useReserveType", "useSubreserveType", "usePolicyCoverage", "useLossType" };
            financialKeys.ForEach(item =>
            {
                controlNames.ForEach(key =>
                {
                    if (item.ContainsKey(key))
                    {
                        bool.TryParse(Convert.ToString(item[key]), out bool outResult);
                        item[key] = outResult;
                    }
                });
            });
            return financialKeys;
        }

        /// <summary>
        /// Get Payment Notification Data.
        /// </summary>
        /// <param name="paymentNotifications">Payment Notification list.</param>
        /// <returns>Payment notification list.</returns>
        internal List<Dictionary<string, object>> GetPaymentNotification(List<Dictionary<string, object>> paymentNotifications)
        {
            paymentNotifications.ForEach(item =>
            {
                var user = new { id = item["userId"], name = item["userName"], type = "User" };
                item["user"] = user;
            });
            return paymentNotifications;
        }

        private void GetPaymentNotificationList(UserLogin objUserLogin, IDictionary<string, object> resoureItem, ref PaymentParameter objPaymentParameter)
        {
            string temp = string.Empty;
            Dictionary<int, string> dictNotifyPeriod = new Dictionary<int, string>();
            Dictionary<int, string> dictDateCriteria = new Dictionary<int, string>();
            this.GetPaymentResourceItems(dictNotifyPeriod, dictDateCriteria, resoureItem, ref objPaymentParameter);

            objPaymentParameter.PaymentNotificationList.ForEach(dict =>
            {
                if (dictNotifyPeriod.TryGetValue(Conversion.ConvertObjToInt(dict["notifyPeriodId"], objUserLogin.ClientId) % 10, out temp))
                {
                    dict["notifyPeriod"] = temp;
                }

                if (dictDateCriteria.TryGetValue(Conversion.ConvertObjToInt(dict["criteriaDateId"], objUserLogin.ClientId) / 10 * 10, out temp))
                {
                    dict["criteriaDate"] = temp;
                }
            });
        }

        private void GetPaymentResourceItems(Dictionary<int, string> dictNotifyPeriod, Dictionary<int, string> dictDateCriteria, IDictionary<string, object> resoureItem, ref PaymentParameter objPaymentParameter)
        {
            var filteredResoureItem = resoureItem.Where(x => x.Key.Contains("notifyPeriod")).ToDictionary(x => x.Key, x => x.Value);
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem = null;
            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "notifyPeriod_option1":
                        objItem.Add("value", (int)ConstantId.Zero);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.Zero, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "notifyPeriod_option2":
                        objItem.Add("value", (int)ConstantId.One);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.One, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "notifyPeriod_option3":
                        objItem.Add("value", (int)ConstantId.Two);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.Two, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "notifyPeriod_option4":
                        objItem.Add("value", (int)ConstantId.Three);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.Three, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "notifyPeriod_option5":
                        objItem.Add("value", (int)ConstantId.Four);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.Four, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "notifyPeriod_option6":
                        objItem.Add("value", (int)ConstantId.Five);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictNotifyPeriod.Add((int)ConstantId.Five, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    default:
                        break;
                }
            }

            objPaymentParameter.NotifyPeriodList = lstItem;
            filteredResoureItem.Clear();
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem = resoureItem.Where(x => x.Key.Contains("dateCriteria")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "dateCriteria_option1":
                        objItem.Add("value", (int)ConstantId.Ten);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictDateCriteria.Add((int)ConstantId.Ten, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "dateCriteria_option2":
                        objItem.Add("value", (int)ConstantId.Twenty);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictDateCriteria.Add((int)ConstantId.Twenty, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    case "dateCriteria_option3":
                        objItem.Add("value", (int)ConstantId.Thirty);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        dictDateCriteria.Add((int)ConstantId.Thirty, ((JContainer)((JObject)item.Value).First).First.ToString());
                        break;
                    default:
                        break;
                }

                objPaymentParameter.DateCriteriaList = lstItem;
            }
        }

        private List<IDictionary<string, object>> LoadPaperBin(string printerName)
        {
            List<IDictionary<string, object>> lstPaperBin = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;
            PrintDocument oPrintDocument = new PrintDocument();

            if (!string.IsNullOrEmpty(printerName))
            {
                oPrintDocument.PrinterSettings.PrinterName = printerName;
                foreach (PaperSource oPaperSource in oPrintDocument.PrinterSettings.PaperSources)
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", oPaperSource.RawKind },
                        { "label", oPaperSource.SourceName },
                    };
                    lstPaperBin.Add(objItem);
                }
            }

            return lstPaperBin;
        }

        private List<IDictionary<string, object>> GetDuplicatePaymentCriteriaList(int selectedDupCriteria, int dupNoOfDays, IDictionary<string, object> resoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;

            var filteredResoureItem = resoureItem.Where(x => x.Key.Contains("dupPaymentCriteria")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "dupPaymentCriteria_option1":
                        objItem.Add("value", (int)ConstantId.Zero);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option2":
                        objItem.Add("value", (int)ConstantId.One);
                        if (selectedDupCriteria == (int)ConstantId.One)
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString()));
                        }
                        else
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option3":
                        objItem.Add("value", (int)ConstantId.Two);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option4":
                        objItem.Add("value", (int)ConstantId.Three);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option5":
                        objItem.Add("value", (int)ConstantId.Four);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option6":
                        objItem.Add("value", (int)ConstantId.Five);
                        if (selectedDupCriteria == (int)ConstantId.Five)
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString()));
                        }
                        else
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option7":
                        objItem.Add("value", (int)ConstantId.Six);
                        if (selectedDupCriteria == (int)ConstantId.Six)
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString()));
                        }
                        else
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option8":
                        objItem.Add("value", (int)ConstantId.Seven);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option9":
                        objItem.Add("value", (int)ConstantId.Eight);
                        if (selectedDupCriteria == (int)ConstantId.Eight)
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString()));
                        }
                        else
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option10":
                        objItem.Add("value", (int)ConstantId.Nine);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option11":
                        objItem.Add("value", (int)ConstantId.Ten);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option12":
                        objItem.Add("value", (int)ConstantId.Eleven);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option13":
                        objItem.Add("value", (int)ConstantId.Twelve);
                        if (selectedDupCriteria == (int)ConstantId.Twelve)
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString().Replace("X", dupNoOfDays.ToString()));
                        }
                        else
                        {
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option14":
                        objItem.Add("value", (int)ConstantId.Thirteen);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option15":
                        objItem.Add("value", (int)ConstantId.Fourteen);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option16":
                        objItem.Add("value", (int)ConstantId.Fifteen);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }

        private List<IDictionary<string, object>> GetDistributionTypeList(string sourceCode, LocalCache objCache)
        {
            Dictionary<string, object> distributionType;
            string[] sourceCodeArray = sourceCode.Split(' ');
            List<IDictionary<string, object>> lstCodes = new List<IDictionary<string, object>>();
            foreach (string codeId in sourceCodeArray)
            {
                if (!string.IsNullOrEmpty(codeId.Trim()))
                {
                    distributionType = new Dictionary<string, object>();
                    distributionType.Add("value", Conversion.ConvertStrToInteger(codeId));
                    distributionType.Add("label", objCache.GetCodeDesc(Conversion.ConvertStrToInteger(codeId)));
                    lstCodes.Add(distributionType);
                }
            }

            return lstCodes;
        }

        private List<IDictionary<string, object>> GetOrderBankAcctList(IDictionary<string, object> resoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            var filteredResoureItem = resoureItem.Where(x => x.Key.Contains("orderBankAcct")).ToDictionary(x => x.Key, x => x.Value);
            Dictionary<string, object> objItem = null;
            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "orderBankAcct:option1":
                        objItem.Add("value", (int)ConstantId.Zero);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "orderBankAcct:option2":
                        objItem.Add("value", (int)ConstantId.One);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "orderBankAcct:option3":
                        objItem.Add("value", (int)ConstantId.Two);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "orderBankAcct:option4":
                        objItem.Add("value", (int)ConstantId.Three);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }
    }
}
