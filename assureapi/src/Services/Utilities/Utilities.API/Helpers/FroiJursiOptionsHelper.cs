// <copyright file="FroiJursiOptionsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing.Text;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models.FroiOptions;
    using Utilities.Application.Models.JurisOptions;

    /// <summary>
    /// FroiJursiOptionsHelper.
    /// </summary>
    public static class FroiJursiOptionsHelper
    {
        /// <summary>
        /// Load dropdown List.
        /// </summary>
        /// <param name="jurisOptionsModel">The juris Options Model.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="configKeys">he Configuration Keys.</param>
        /// <param name="authToken">The Authentication Token.</param>
        internal static void LoadDropDownListsJurisOptions(JurisOptionsModel jurisOptionsModel, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject jobject = null;
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            if (configKeys.GetValue<string>("ResourceAPIBaseUrl") != null)
            {
                var response = GetResourceRequestResponse(objUserLogin, authToken);
                if (response != null)
                {
                    GetResponseObjectJuris(jurisOptionsModel, objUserLogin, ref jobject, response);
                }

                if (jobject != null)
                {
                    var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);

                    jurisOptionsModel.OrgLevelList = objUtilitiesHelper.GetOrgLevelList(((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());

                    var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("reportDescription")).ToDictionary(x => x.Key, x => x.Value);
                    GetDescriptionList(filteredResoureItem, lstItem);
                    jurisOptionsModel.ReportDescriptionOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("claimNumber")).ToDictionary(x => x.Key, x => x.Value);
                    GetClaimNumberList(filteredResoureItem, lstItem);
                    jurisOptionsModel.ClaimNumberOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("claimAdministrator")).ToDictionary(x => x.Key, x => x.Value);
                    GetClaimAdministratorList(filteredResoureItem, lstItem);
                    jurisOptionsModel.ClaimsAdministratorOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("carrier")).ToDictionary(x => x.Key, x => x.Value);
                    GetCarrierList(filteredResoureItem, lstItem);
                    jurisOptionsModel.CarrierOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("financialReport")).ToDictionary(x => x.Key, x => x.Value);
                    GetFinancialReportingList(filteredResoureItem, lstItem);
                    jurisOptionsModel.FinancialReportingOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("attachToClaim")).ToDictionary(x => x.Key, x => x.Value);
                    GetAttachToClaimList(filteredResoureItem, lstItem);
                    jurisOptionsModel.AttachToClaimOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("sourceOfPreparer")).ToDictionary(x => x.Key, x => x.Value);
                    GetSourcePreparerList(filteredResoureItem, lstItem);
                    jurisOptionsModel.SourcePreparerOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("selectTPA")).ToDictionary(x => x.Key, x => x.Value);
                    GetSelectTPAOptionList(filteredResoureItem, lstItem);
                    jurisOptionsModel.SelectTPAOptionsList = lstItem;
                    filteredResoureItem.Clear();
                }
            }
        }

        /// <summary>
        /// Load dropdown List.
        /// </summary>
        /// <param name="froiOptionsModel">The Froi Options Model.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="configKeys">he Configuration Keys.</param>
        /// <param name="authToken">The Authentication Token.</param>
        internal static void LoadDropDownListsFroiOptions(FroiOptionsModel froiOptionsModel, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject jobject = null;
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            if (configKeys.GetValue<string>("ResourceAPIBaseUrl") != null)
            {
                var response = GetResourceRequestResponse(objUserLogin, authToken);
                if (response != null)
                {
                    GetResponseObjectFroi(froiOptionsModel, objUserLogin, ref jobject, response);
                }

                if (jobject != null)
                {
                    var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                    froiOptionsModel.OrgLevelList = objUtilitiesHelper.GetOrgLevelList(((JToken)resourceData.First()).ToObject<IDictionary<string, object>>());

                    var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("reportDescription")).ToDictionary(x => x.Key, x => x.Value);

                    GetDescriptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.ReportDescriptionOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("claimAdministrator")).ToDictionary(x => x.Key, x => x.Value);
                    GetClaimAdministratorList(filteredResoureItem, lstItem);
                    froiOptionsModel.ClaimsAdministratorOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("carrier")).ToDictionary(x => x.Key, x => x.Value);
                    GetCarrierList(filteredResoureItem, lstItem);
                    froiOptionsModel.CarrierOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("contactInformation")).ToDictionary(x => x.Key, x => x.Value);
                    GetContactInfoList(filteredResoureItem, lstItem);
                    froiOptionsModel.ContactInformationOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("titlePosition")).ToDictionary(x => x.Key, x => x.Value);
                    GetTitlePositionOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.TitlePositionOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("sourceOfPreparer")).ToDictionary(x => x.Key, x => x.Value);
                    GetSourcePreparerList(filteredResoureItem, lstItem);
                    froiOptionsModel.SourcePreparerOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("attachToClaim")).ToDictionary(x => x.Key, x => x.Value);
                    GetAttachToClaimList(filteredResoureItem, lstItem);
                    froiOptionsModel.AttachToClaimOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("printClaimNumber")).ToDictionary(x => x.Key, x => x.Value);
                    GetPrintClaimNumberOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.PrintClaimNumberOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("claimNumber")).ToDictionary(x => x.Key, x => x.Value);
                    GetClaimNumberList(filteredResoureItem, lstItem);
                    froiOptionsModel.ClaimNumberOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("printNCCI")).ToDictionary(x => x.Key, x => x.Value);
                    GetPrintNCCIOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.PrintNCCIOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("selectTPA")).ToDictionary(x => x.Key, x => x.Value);
                    GetSelectTPAOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.SelectTPAOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("workLoss")).ToDictionary(x => x.Key, x => x.Value);
                    GetWorkLossOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.WorkLossOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("jurisdictionNebraskaTennessesse")).ToDictionary(x => x.Key, x => x.Value);
                    GetJurisdictionOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.JurisdictionNebraskaOptionsList = lstItem;
                    froiOptionsModel.JurisdictionTennessesseOptionsList = lstItem;
                    lstItem = new List<IDictionary<string, object>>();
                    filteredResoureItem.Clear();

                    filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("jurisdictionVirginia")).ToDictionary(x => x.Key, x => x.Value);
                    GetJurisdictionVirginiaOptionList(filteredResoureItem, lstItem);
                    froiOptionsModel.JurisdictionVirginiaOptionsList = lstItem;
                    filteredResoureItem.Clear();
                }
            }
        }

        /// <summary>
        /// Get description data.
        /// </summary>
        /// <param name="optionList">The Options List.</param>
        /// <param name="id">The Report ID.</param>
        /// <param name="objUserLogin">Object Login.</param>
        /// <returns>Gets the Description.</returns>
        internal static string GetDescription(List<IDictionary<string, object>> optionList, int id, UserLogin objUserLogin)
        {
            string description = string.Empty;
            if (optionList != null)
            {
                description = optionList.Where(option => Conversion.ConvertObjToInt(option["value"], objUserLogin.ClientId) == id).Select(option => Conversion.ConvertObjToStr(option["label"])).FirstOrDefault();
            }

            return description;
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="jurisOptionsModel">The Juris Options Model.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObjectJuris(JurisOptionsModel jurisOptionsModel, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                jurisOptionsModel.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="froiOptionsModel">The Froi Options Model.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObjectFroi(FroiOptionsModel froiOptionsModel, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                froiOptionsModel.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Gets the Description Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetDescriptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "reportDescription_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "reportDescription_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "reportDescription_option3":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Claim Number Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetClaimNumberList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "claimNumber_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimNumber_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimNumber_option3":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Claim Adminstrator Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetClaimAdministratorList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "claimAdministrator_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimAdministrator_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimAdministrator_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimAdministrator_option4":
                        objItem.value = 4;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "claimAdministrator_option5":
                        objItem.value = 5;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Carrier Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetCarrierList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "carrier_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "carrier_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "carrier_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Financial Reporting List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetFinancialReportingList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "financialReport_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "financialReport_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Attach to Claim List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetAttachToClaimList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "attachToClaim_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "attachToClaim_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Source Preparer List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetSourcePreparerList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "sourceOfPreparer_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "sourceOfPreparer_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "sourceOfPreparer_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "sourceOfPreparer_option4":
                        objItem.value = 4;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "sourceOfPreparer_option5":
                        objItem.value = 5;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Select TPA Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetSelectTPAOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "selectTPA_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "selectTPA_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the contact Info List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetContactInfoList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "contactInformation_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "contactInformation_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "contactInformation_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Title Position Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetTitlePositionOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "titlePosition_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "titlePosition_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Print Claim Number Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetPrintClaimNumberOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "printClaimNumber_option1":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "printClaimNumber_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Force Printing NCCI Codes Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetPrintNCCIOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "printNCCI_option1":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "printNCCI_option2":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Workloss Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetWorkLossOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "workLoss_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "workLoss_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "workLoss_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Jurisdiction Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetJurisdictionOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "jurisdictionNebraskaTennessesse_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "jurisdictionNebraskaTennessesse_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "jurisdictionNebraskaTennessesse_option3":
                        objItem.value = 3;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the Jurisdiction Virginia Option List.
        /// </summary>
        /// <param name="filteredResoureItem">Filtered List.</param>
        /// <param name="lstItem"> List Item List.</param>
        private static void GetJurisdictionVirginiaOptionList(Dictionary<string, object> filteredResoureItem, List<IDictionary<string, object>> lstItem)
        {
            foreach (var item in filteredResoureItem)
            {
                dynamic objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "jurisdictionVirginia_option1":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "jurisdictionVirginia_option2":
                        objItem.value = 2;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }
        }

        private static Task<HttpResponseMessage> GetResourceRequestResponse(UserLogin objUserLogin, string authToken)
        {
            Task<HttpResponseMessage> httpResponseMessage = null;
            IConfiguration configKeys = objUserLogin.Configuration;
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty, StringComparison.InvariantCultureIgnoreCase));
                if (configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                }

                httpResponseMessage = httpClient.GetAsync("pages/740/resources?format=all");
            }

            return httpResponseMessage;
        }
    }
}
