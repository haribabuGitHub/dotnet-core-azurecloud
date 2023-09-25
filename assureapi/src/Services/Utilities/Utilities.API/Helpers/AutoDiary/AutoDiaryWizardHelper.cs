// <copyright file="AutoDiaryWizardHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.AutoDiary
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models.AutoDiary;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoDiaryWizardHelper.
    /// </summary>
    public static class AutoDiaryWizardHelper
    {
        /// <summary>
        /// Get DiarySteps.
        /// </summary>
        /// <param name="objUserLogin">The userlogin object.</param>
        /// <param name="clientId">The clientId.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="autoDiaryWizardAdaptor">The autoDiaryWizardAdaptor.</param>
        /// <param name="autoDiaryId">The autoDiaryId.</param>
        /// <returns>Get autodiary steps.</returns>
        internal static DiaryWizard GetDiarySteps(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAutoDiaryWizardAdaptor autoDiaryWizardAdaptor, string autoDiaryId, IWebHostEnvironment hosting)
        {
            DiaryWizard querySearchListResponse = new DiaryWizard();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = AutoDiaryTemplateHelper.GetAutoDiaryFilterTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("DiaryWizard/DefId").InnerText = autoDiaryId;

            autoDiaryWizardAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, hosting);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                if (xmlDocumentOut.SelectSingleNode("DiaryWizard/DiaryTemplate").Attributes["selectedid"].Value == string.Empty)
                {
                    xmlDocumentOut.SelectSingleNode("DiaryWizard/DiaryTemplate").Attributes["selectedid"].Value = "0";
                }

                querySearchListResponse = xmlDocumentOut.OuterXml.DeserializeXML<DiaryWizard>();
            }

            // work activity
            XmlDocument xmldiaryDocumentOut = new XmlDocument();
            string diaryWorkActivityString = AutoDiaryTemplateHelper.GetAutodiaryWorkActivitiesTemplate();
            XmlDocument xmldiaryTemplate = new XmlDocument();
            xmldiaryTemplate.LoadXml(diaryWorkActivityString);
            xmldiaryTemplate.SelectSingleNode("AutoDiaryWorkActivites/DiaryId").InnerText = autoDiaryId;

            autoDiaryWizardAdaptor.GetAutoDiaryWorkActivities(xmldiaryTemplate, ref xmldiaryDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmldiaryDocumentOut.OuterXml))
            {
                querySearchListResponse.AutoDiaryWorkActivityList = xmldiaryDocumentOut.OuterXml.DeserializeXML<WorkActivities>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Load dropdown List.
        /// </summary>
        /// <param name="autoDiaryWizard">The autoDiaryWizard Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="configKeys">he Configuration Keys.</param>
        /// <param name="authToken">The Authentication Token.</param>
        internal static void LoadDropDownLists(DiaryWizard autoDiaryWizard, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem = null;

            JObject jobject = null;
            using (var httpClient = new HttpClient())
                {
                    ResourceData(objUserLogin, configKeys, authToken, httpClient);
                    var response = httpClient.GetAsync("pages/122/resources?format=all");
                    GetResponseObject(autoDiaryWizard, objUserLogin, ref jobject, response);
                }

            var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);

            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("priority")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "priority_option1":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "priority_option2":
                            objItem.value = 2;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "priority_option3":
                            objItem.value = 3;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

            autoDiaryWizard.PriorityLevelList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("escalateDiary")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "escalateDiary_option0":
                            objItem.value = 0;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "escalateDiary_option1":
                            objItem.value = 2;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "escalateDiary_option2":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "escalateDiary_option3":
                            objItem.value = 3;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "escalateDiary_option4":
                            objItem.value = 4;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

            autoDiaryWizard.EscalateHighestlevelList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("diaryNotify")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "diaryNotify_option1":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "diaryNotify_option2":
                            objItem.value = 0;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

            autoDiaryWizard.NotifySecurityMgmtUserList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("duration")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "duration_option1":
                            objItem.value = 0;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "duration_option2":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

            autoDiaryWizard.MinsHrslList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            filteredResoureItem.Clear();

            filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("interval")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "interval_option1":
                            objItem.value = 0;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "interval_option2":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

            autoDiaryWizard.IntervalList = lstItem;
            filteredResoureItem.Clear();
        }

        /// <summary>
        /// Save the AutoDiary.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="autoDiaryWizardAdaptor">The autoDiaryWizard Adaptor.</param>
        /// <param name="autoDiaryInput">The autoDiary Input.</param>
        /// <returns>Save AutoDiary.</returns>
        internal static AutoDiaryInput AutoDiarySave(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAutoDiaryWizardAdaptor autoDiaryWizardAdaptor, AutoDiaryInput autoDiaryInput)
        {
            AutoDiaryInput autoDiaryResponse = new AutoDiaryInput();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = AutoDiaryTemplateHelper.GetAutoDiaryFilterTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            AutoDiaryTemplateHelper.FillStepsData(ref xmlTemplate, autoDiaryInput);
            autoDiaryWizardAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return autoDiaryResponse;
        }

        /// <summary>
        /// Load the Diary Filters.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="autoDiaryFilterWizardAdaptor">The autoDiaryFilterWizard Adaptor.</param>
        /// <param name="level">The level Input.</param>
        /// <returns>load DiaryFilters.</returns>
        internal static WpaAutoDiaryFilterSetup LoadDiaryFilters(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAutoDiaryFilterWizardAdaptor autoDiaryFilterWizardAdaptor, Level level)
        {
            WpaAutoDiaryFilterSetup autoDiaryResponse = new WpaAutoDiaryFilterSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = AutoDiaryTemplateHelper.GetAddEditAutoDiaryFilterTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            AutoDiaryTemplateHelper.FillFilterData(ref xmlTemplate, level);
            autoDiaryFilterWizardAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                autoDiaryResponse = xmlDocumentOut.OuterXml.DeserializeXML<WpaAutoDiaryFilterSetup>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return autoDiaryResponse;
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="autoDiaryWizard">The autoDiaryWizard Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObject(DiaryWizard autoDiaryWizard, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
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
                autoDiaryWizard.Errors.Add(objApiMessage);
            }
        }

        private static void ResourceData(UserLogin objUserLogin, IConfiguration configKeys, string authToken, HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("ResourceAPIBaseUrl"));
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
            if (configKeys.GetValue<bool>("CloudDeployed"))
            {
                httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
            }
        }
    }
}