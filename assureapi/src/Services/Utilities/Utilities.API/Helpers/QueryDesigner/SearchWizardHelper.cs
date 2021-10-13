// <copyright file="SearchWizardHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.QueryDesigner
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
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.QueryDesigner;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Document = Utilities.Application.Models.QueryDesigner.Document;

    /// <summary>
    /// SearchWizardHelper.
    /// </summary>
    public static class SearchWizardHelper
    {
        private static readonly string SearchPageId = "255";

        /// <summary>
        /// Get QuerySearch Step 1.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="searchWizardAdaptor">The SearchWizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="viewId">The ViewId.</param>
        /// <returns>Get the QuerySearch Step 1.</returns>
        internal static Document GetQuerySearchStep1(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor, string languageCode, string viewId)
        {
            Document querySearchListResponse = new Document();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlDocumentOut1 = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode,  viewId);
            searchWizardAdaptor.GetStep1(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = xmlDocumentOut.OuterXml.DeserializeXML<Document>();
                querySearchListResponse.SearchWizard.SearchType.Level = querySearchListResponse.SearchWizard.SearchType.Level.OrderBy(x => x.Label).ToList();

                XmlNode oInstanceNode = xmlDocumentOut.SelectSingleNode("Document");
                xmlDocumentOut1.LoadXml(oInstanceNode.OuterXml);
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Get QuerySearch Step 2.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="searchWizardAdaptor">The SearchWizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="searchStepInput">The SearchStep Input.</param>
        /// <returns>Get the QuerySearch Step 2.</returns>
        internal static Document GetQuerySearchStep2(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor,  string languageCode,  SearchStepInput searchStepInput)
        {
            Document querySearchListResponse = new Document();
            XmlDocument xmlDocumentOut1 = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode, searchStepInput.View);
            SearchTemplateHelper.FillStep2(ref xmlTemplate, searchStepInput);
            SearchTemplateHelper.FillAdminTrackingStep(ref xmlTemplate, searchStepInput);
            searchWizardAdaptor.GetStep2n3(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = xmlDocumentOut.OuterXml.DeserializeXML<Document>();

                XmlNode oInstanceNode = xmlDocumentOut.SelectSingleNode("Document");
                xmlDocumentOut1.LoadXml(oInstanceNode.OuterXml);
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
        /// <param name="diaryObject">The SearchWizard Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="configKeys">he Configuration Keys.</param>
        /// <param name="authToken">The Authentication Token.</param>
        /// <param name="logger">The Logger Object.</param>
        internal static void LoadDropDownLists(Document diaryObject, UserLogin objUserLogin, IConfiguration configKeys, string authToken, ILogger<QueryDesignerController> logger)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem;

            try
            {
                JObject jobject = null;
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

                    var response = httpClient.GetAsync("pages/256/resources?format=all");
                    GetResponseObject(diaryObject, objUserLogin, ref jobject, response);
                }

                var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);

                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("user")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "user_option1":
                            objItem.value = 1;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "user_option2":
                            objItem.value = 2;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                diaryObject.SearchWizard.UserLevelList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("fieldtype")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    switch (item.Key)
                    {
                        case "fieldtype_option1":
                            objItem.value = 0;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "fieldtype_option2":
                            objItem.value = 3;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "fieldtype_option3":
                            objItem.value = 14;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "fieldtype_option4":
                            objItem.value = 6;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        case "fieldtype_option5":
                            objItem.value = 15;
                            objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                            lstItem.Add(objItem);
                            break;
                        default:
                            break;
                    }
                }

                diaryObject.SearchWizard.ControlTypeList = lstItem;
                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();

                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("lblSelectCategory")).ToDictionary(x => x.Key, x => x.Value);
                objItem = new ExpandoObject() as IDictionary<string, object>;

                foreach (var item in filteredResoureItem)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;

                    objItem.value = 0;
                    objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                }

                diaryObject.SearchWizard.FldsAvlDisp.DisplayCategory.Insert(0, new DisplayCategory() { Value = string.Empty, Label = objItem.label });
                filteredResoureItem.Clear();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = ex.Message,
                    Type = MessageType.ERROR,
                };
                diaryObject.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Get QuerySearch Step 4.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="searchWizardAdaptor">The SearchWizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="viewId">The ViewId.</param>
        /// <returns>Get the QuerySearch Step 4.</returns>
        internal static Document GetQuerySearchStep4(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor, string languageCode, string viewId)
        {
            Document querySearchListResponse = new Document();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode, viewId);

            searchWizardAdaptor.GetStep4(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = xmlDocumentOut.OuterXml.DeserializeXML<Document>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Get AdminTracking QuerySearch.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="searchWizardAdaptor">The SearchWizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="searchStepInput">The searchStepInput.</param>
        /// <returns>Get the AdminTracking QuerySearch.</returns>
        internal static Document GetAdminTrackingStep(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor, string languageCode,  SearchStepInput searchStepInput)
        {
            Document querySearchListResponse = new Document();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode, searchStepInput.View);
            SearchTemplateHelper.FillStep2(ref xmlTemplate, searchStepInput);
            searchWizardAdaptor.GetAdmTrckStep(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                querySearchListResponse = xmlDocumentOut.OuterXml.DeserializeXML<Document>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Save the Search.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="searchWizardAdaptor">The Searchwizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="searchStepInput">The Search Steps Input.</param>
        /// <returns>Save Search.</returns>
        internal static Document SearchSave(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor, string languageCode, SearchStepInput searchStepInput)
        {
            Document querySearchListResponse = new Document();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode, searchStepInput.SelectedView);
            SearchTemplateHelper.FillStep2(ref xmlTemplate, searchStepInput);
            if (searchStepInput.SelectedSearchType == 20)
            {
                SearchTemplateHelper.FillAdminTrackingStep(ref xmlTemplate, searchStepInput);
            }

            SearchTemplateHelper.FillStep3(ref xmlTemplate, searchStepInput);
            SearchTemplateHelper.FillStep4(ref xmlTemplate, searchStepInput);
            SearchTemplateHelper.FillStep5(ref xmlTemplate, searchStepInput);
            searchWizardAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        /// <summary>
        /// Get QuerySearch Step Details.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="clientId">The ClientId.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionstring Keys.</param>
        /// <param name="searchWizardAdaptor">The SearchWizard Adaptor.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="viewId">The ViewId.</param>
        /// <returns>Get the QuerySearch Step Details.</returns>
        internal static SearchStepInput GetSearchStepDetails(UserLogin objUserLogin, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISearchWizardAdaptor searchWizardAdaptor, string languageCode, string viewId)
        {
            SearchStepInput querySearchListResponse = new SearchStepInput();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(clientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlDocumentOut1 = new XmlDocument();
            XmlDocument xmlDocumentOut2 = new XmlDocument();
            XmlDocument xmlServiceDoc = new XmlDocument();
            XmlDocument xmlTemplate = SearchTemplateHelper.LoadSearchWizardTemplate(SearchPageId, languageCode, viewId);
            searchWizardAdaptor.GetStep1(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            searchWizardAdaptor.GetAdmTrckStep(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            searchWizardAdaptor.GetStep2n3(xmlDocumentOut, ref xmlDocumentOut1, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);
            searchWizardAdaptor.GetStep4(xmlDocumentOut1, ref xmlDocumentOut2, ref businessAdaptorErrors, objUserLogin, clientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut2.OuterXml))
            {
                xmlServiceDoc.LoadXml(xmlDocumentOut2.OuterXml);

                GetSearchData(querySearchListResponse, xmlServiceDoc);
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return querySearchListResponse;
        }

        private static void GetSearchData(SearchStepInput querySearchListResponse, XmlDocument xmlServiceDoc)
        {
            XmlElement objXmlSourceElement;
            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/SearchName");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.SearchName = objXmlSourceElement.InnerText;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/SearchDesc");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.SearchDescription = objXmlSourceElement.InnerText;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/SelectedSearchTypeId");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.SelectedSearchType = Conversion.ConvertStrToInteger(objXmlSourceElement.InnerText);
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/SearchType/level[@selected='1']");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.SelectedSearchType = Conversion.ConvertStrToInteger(objXmlSourceElement.GetAttribute("id"));
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/DefaultChkboxValue");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.IsVoidFlagEnabled = Conversion.ConvertStrToBool(objXmlSourceElement.InnerText);
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/ChkDynamicSearch");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.IsDynamicSearch = Conversion.ConvertStrToBool(objXmlSourceElement.InnerText);
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/ViewID");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.SelectedView = objXmlSourceElement.InnerText;
            }

            querySearchListResponse.SelectedFieldstoSearch = FillSearchFields(xmlServiceDoc.SelectSingleNode("Document/SearchWizard/FldsToSrch"));
            querySearchListResponse.SelectedFieldstoDisplay = FillSearchFields(xmlServiceDoc.SelectSingleNode("Document/SearchWizard/FldsToDisp"));

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/AllUsersSelected");
            if (objXmlSourceElement != null)
            {
                querySearchListResponse.AllowAllUsers = Conversion.ConvertStrToBool(objXmlSourceElement.InnerText);
            }

            if (!querySearchListResponse.AllowAllUsers)
            {
                querySearchListResponse.SelectedUserGroups = FillUsers(xmlServiceDoc.SelectSingleNode("Document/SearchWizard/UsersPermitted/listrow"));
                querySearchListResponse.SelectedUserGroups = querySearchListResponse.SelectedUserGroups + "|" + FillUsers(xmlServiceDoc.SelectSingleNode("Document/SearchWizard/GroupsPermitted/listrow"));
            }

            if (querySearchListResponse.SelectedSearchType == 20)
            {
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("Document/SearchWizard/AdmTable/level[@selected='1']");
                if (objXmlSourceElement != null)
                {
                    querySearchListResponse.SelectedAdminTable = objXmlSourceElement.GetAttribute("id");
                }
            }
        }

        /// <summary>
        /// Fill search fields.
        /// </summary>
        /// <param name="xmlNode">The Xml Node.</param>
        /// <returns>search fields.</returns>
        private static string FillSearchFields(XmlNode xmlNode)
        {
            string fieldText;

            List<string> selectedFields = new List<string>();

            if (xmlNode.InnerXml != null)
            {
                foreach (XmlElement objElement in xmlNode)
                {
                    if (objElement.GetAttribute("required") != null && objElement.GetAttribute("required") == "-1")
                    {
                        selectedFields.Add("1^" + objElement.GetAttribute("id") + "_" + objElement.GetAttribute("name") + "_" + objElement.GetAttribute("suppflag") + "_" + objElement.GetAttribute("querytype"));
                    }
                    else
                    {
                        selectedFields.Add(objElement.GetAttribute("id") + "_" + objElement.GetAttribute("name") + "_" + objElement.GetAttribute("suppflag") + "_" + objElement.GetAttribute("querytype"));
                    }
                }
            }

            fieldText = string.Join("|", selectedFields.ToArray());
            return fieldText;
        }

        /// <summary>
        /// Fill users.
        /// </summary>
        /// <param name="xmlNode">The Xml Node.</param>
        /// <returns>users list.</returns>
        private static string FillUsers(XmlNode xmlNode)
        {
            string fieldText;

            List<string> selectedFields = new List<string>();

            if (xmlNode.InnerXml != null)
            {
                foreach (XmlElement objElement in xmlNode)
                {
                        selectedFields.Add(objElement.GetAttribute("type") + "_" + objElement.GetAttribute("id") + "_" + objElement.GetAttribute("title"));
                }
            }

            fieldText = string.Join("|", selectedFields.ToArray());
            return fieldText;
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="diaryObject">The Diary Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObject(Document diaryObject, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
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
                diaryObject.Errors.Add(objApiMessage);
            }
        }
    }
}