// <copyright file="LocalizationHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.LocalizationSetup
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    /// LocalizationHelper.
    /// </summary>
    public class LocalizationHelper
    {
        private static readonly string[] DataSeparator = { "|^|" };
        private static readonly string SearchPageId = "255";

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <param name="localizationResource">The localization resource.</param>
        /// <param name="securityConStr">The security con string.</param>
        public void GetLanguageList(LocalizationResource localizationResource, string securityConStr)
        {
            List<IDictionary<string, object>> lstLanguage = new List<IDictionary<string, object>>();
            IDictionary<string, object> objLanguage;
            string sSQL = "SELECT LANG_ID,LANGUAGE_NAME FROM SYS_LANGUAGES WHERE SUPPORTED_FLAG = -1 ORDER BY LANGUAGE_NAME";
            using (DbReader objReader = DbFactory.ExecuteReader(securityConStr, sSQL))
            {
                while (objReader.Read())
                {
                    objLanguage = new Dictionary<string, object>
                    {
                        { "value", objReader.GetInt32("LANG_ID") },
                        { "label", objReader.GetString("LANGUAGE_NAME") },
                    };
                    lstLanguage.Add(objLanguage);
                }
            }

            localizationResource.LanguageList = lstLanguage;
        }

        /// <summary>
        /// Gets the formatted menu XML.
        /// </summary>
        /// <param name="menuQuery">The menu query.</param>
        /// <param name="viewConStr">The view con string.</param>
        /// <param name="baseLangCode">The base language code.</param>
        /// <param name="selectedLangCode">The selected language code.</param>
        /// <returns>Formatted XML.</returns>
        public string GetFormattedMenuXML(string menuQuery, string viewConStr, string baseLangCode, string selectedLangCode)
        {
            string sMDIXml = string.Empty;
            Dictionary<string, object> parms = new Dictionary<string, object>
            {
                { "LANGCODE", selectedLangCode },
            };
            using (DbReader objReader = DbFactory.ExecuteReader(viewConStr, menuQuery, parms))
            {
                if (objReader.Read())
                {
                    sMDIXml = objReader.GetString("MENUXML");
                }
            }

            if (string.IsNullOrEmpty(sMDIXml))
            {
                parms["LANGCODE"] = baseLangCode;
                sMDIXml = Convert.ToString(DbFactory.ExecuteScalar(viewConStr, menuQuery, parms));
            }

            return this.FormatXml(sMDIXml);
        }

        /// <summary>
        /// Gets the LoadXmlForTen99.
        /// </summary>
        /// <param name="menuQuery">The menu query.</param>
        /// <param name="viewConStr">The view con string.</param>
        /// <param name="baseLangCode">The base language code.</param>
        /// <param name="selectedLangCode">The selected language code.</param>
        /// <param name="taskName">The taskName.</param>
        /// <returns>Formatted XML for Ten99.</returns>
        public string GetFormattedMenuXMLForTask(string menuQuery, string viewConStr, string baseLangCode, string selectedLangCode, string taskName)
        {
            string sMDIXml = string.Empty;

            Dictionary<string, object> parms = new Dictionary<string, object>
            {
                    { "LANGCODE", selectedLangCode },
                    { "TASKNAME", taskName },
                };
            using (DbConnection objConn = DbFactory.GetDbConnection(viewConStr))
            {
                objConn.Open();
                using (DbReader objReader = objConn.ExecuteReader(menuQuery, parms))
                {
                    if (objReader.Read())
                    {
                        sMDIXml = objReader.GetString("TASK_XML");
                    }
                }

                if (string.IsNullOrEmpty(sMDIXml))
                {
                    parms["LANGCODE"] = baseLangCode;
                    using (DbReader objReader = objConn.ExecuteReader(menuQuery, parms))
                    {
                        if (objReader.Read())
                        {
                            sMDIXml = objReader.GetString("TASK_XML");
                        }
                    }
                }
            }

            return string.IsNullOrEmpty(sMDIXml) ? string.Empty : this.FormatXml(sMDIXml);
        }

        /// <summary>
        /// Formats the XML.
        /// </summary>
        /// <param name="sUnformattedXml">The s unformatted XML.</param>
        /// <returns>FormatXml.</returns>
        public string FormatXml(string sUnformattedXml)
        {
            XmlDocument xd = new XmlDocument();
            xd.LoadXml(sUnformattedXml);
            StringBuilder sb = new StringBuilder();
            StringWriter sw = new StringWriter(sb);
            using (XmlTextWriter xtw = new XmlTextWriter(sw))
            {
                xtw.Formatting = System.Xml.Formatting.Indented;
                xd.WriteTo(xtw);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Gets the type of the resource by resource.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="baseLangCode">The base language code.</param>
        /// <param name="selectedLangCode">The selected language code.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="authToken">The authentication token.</param>
        /// <returns>Resource Type.</returns>
        public Dictionary<string, string> GetResourceByResourceType(UserLogin userLogin, string baseLangCode, string selectedLangCode, ConnectionStrings connectionStringKeys, IConfiguration configKeys, string authToken)
        {
            Dictionary<string, string> dictTypeResourceMessage = new Dictionary<string, string>();
            ResourceHelper objResourceHelper = new ResourceHelper();

            List<IDictionary<string, object>> lstResourceMessage = objResourceHelper.GetPageResourceInfo(SearchPageId, userLogin, false, baseLangCode, selectedLangCode, connectionStringKeys, configKeys, authToken);
            foreach (IDictionary<string, object> messageItem in lstResourceMessage)
            {
                dictTypeResourceMessage.Add(messageItem["resourceKey"].ToString(), messageItem["resourceId"].ToString() + "|^|" + messageItem["resourceValue"].ToString() + "|^|" + messageItem["resourceType"].ToString());
            }

            return dictTypeResourceMessage;
        }

        /// <summary>
        /// Loads the search resource.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="dictResource">The dictionary resource.</param>
        /// <param name="resourceType">Type of the resource.</param>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="tableId">The table identifier.</param>
        /// <param name="displayCategory">The display category.</param>
        /// <returns>Load Local Resource.</returns>
        public List<IDictionary<string, object>> LoadSearchResource(string connectionString, Dictionary<string, string> dictResource, int resourceType, int categoryId = 0, int tableId = 0, string displayCategory = "")
        {
            List<IDictionary<string, object>> lstSearchMessage = new List<IDictionary<string, object>>();
            IDictionary<string, object> objSearchMessage;
            ResourceHelper objResourceHelper = new ResourceHelper();
            string resourceKey;
            string resourceValue;
            string selectedResourceValue;
            string tableName = string.Empty;
            int resourceId;
            int dictresourceType;

            List<IDictionary<string, object>> lstResourceMessage = objResourceHelper.GetSearchResourceInfo(resourceType, categoryId, tableId, displayCategory, connectionString);
            foreach (IDictionary<string, object> messageItem in lstResourceMessage)
            {
                objSearchMessage = new Dictionary<string, object>();
                resourceId = 0;
                if (messageItem["resourceValue"].ToString().Contains(DataSeparator[0]))
                {
                    resourceValue = messageItem["resourceValue"].ToString().Split(DataSeparator, StringSplitOptions.None)[0];
                    tableName = messageItem["resourceValue"].ToString().Split(DataSeparator, StringSplitOptions.None)[1];
                }
                else
                {
                    resourceValue = messageItem["resourceValue"].ToString();
                }

                resourceKey = this.GenerateResourcKey(messageItem["resourceKey"].ToString());
                if (dictResource.ContainsKey(resourceKey))
                {
                    selectedResourceValue = dictResource[resourceKey].ToString();
                    dictresourceType = Conversion.ConvertStrToInteger(selectedResourceValue.Split(DataSeparator, StringSplitOptions.None)[2]);
                    if (dictresourceType == resourceType)
                    {
                        resourceId = Conversion.ConvertStrToInteger(selectedResourceValue.Split(DataSeparator, StringSplitOptions.None)[0]);
                        resourceValue = selectedResourceValue.Split(DataSeparator, StringSplitOptions.None)[1].ToString();
                    }
                }

                objSearchMessage.Add("resourceKey", resourceKey);
                objSearchMessage.Add("tableName", tableName);
                objSearchMessage.Add("tableId", messageItem["resKey"].ToString());
                objSearchMessage.Add("resourceValue", resourceValue);
                objSearchMessage.Add("displayCategory", messageItem["resourceValue"].ToString());
                objSearchMessage.Add("ResourceId", resourceId);
                objSearchMessage.Add("ResourceType", resourceType);
                lstSearchMessage.Add(objSearchMessage);
            }

            return lstSearchMessage;
        }

        /// <summary>
        /// Generates the resourc key.
        /// </summary>
        /// <param name="strRawKey">The string raw key.</param>
        /// <returns>Genrate Resource Key.</returns>
        public string GenerateResourcKey(string strRawKey)
        {
            string strKey;
            string temp = strRawKey.Replace(" ", string.Empty);
            strKey = Regex.Replace(temp, "[^a-zA-Z0-9]+", string.Empty);
            return strKey;
        }

        /// <summary>
        /// Gets the standard formats list.
        /// </summary>
        /// <param name="objGlobalFormat">The object global format.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="configKeys">The config keys.</param>
        /// <param name="authToken">The auth token.</param>
        public void GetStandardFormatsList(GlobalFormat objGlobalFormat, UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;
            DbReader objDbReader;
            JObject jobject = default;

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

                using var response = httpClient.GetAsync("pages/258/resources?format=all");
                this.DeserializeResponse(objGlobalFormat, response, objUserLogin, ref jobject);
            }

            var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("zipFormat")).ToDictionary(x => x.Key, x => x.Value);

            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "zipFormat_option1":
                        objItem.Add("value", 0);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                }
            }

            string sSQL = "SELECT ZIPCODE_ROWID, ZIPCODE_FORMAT_DESC FROM ZIPCODE_FORMAT_LIST";
            using (objDbReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objDbReader.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objDbReader.GetInt32("ZIPCODE_ROWID") },
                        { "label", objDbReader.GetString("ZIPCODE_FORMAT_DESC") },
                    };
                    lstItem.Add(objItem);
                }
            }

            objGlobalFormat.ZipCodeList = lstItem;
            lstItem = new List<IDictionary<string, object>>();

            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "zipFormat_option1":
                        objItem.Add("value", 0);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                }
            }

            sSQL = "SELECT PH_ROWID, PHONE_FORMAT_DESC FROM PHONE_FORMAT_LIST";
            using (objDbReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objDbReader.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objDbReader.GetInt32("PH_ROWID") },
                        { "label", objDbReader.GetString("PHONE_FORMAT_DESC") },
                    };
                    lstItem.Add(objItem);
                }
            }

            objGlobalFormat.PhoneFormatList = lstItem;
            lstItem = new List<IDictionary<string, object>>();

            sSQL = "SELECT SSN_ROWID, SSN_FORMAT_DESC FROM SSN_FORMAT_LIST";
            using (objDbReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objDbReader.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objDbReader.GetInt32("SSN_ROWID") },
                        { "label", objDbReader.GetString("SSN_FORMAT_DESC") },
                    };
                    lstItem.Add(objItem);
                }
            }

            objGlobalFormat.SSNFormatList = lstItem;
        }

        /// <summary>
        /// Gets the resource list.
        /// </summary>
        /// <param name="objGlobalFormat">The object global format.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="authToken">The authentication token.</param>
        public void GetResourceList(GlobalFormat objGlobalFormat, UserLogin userLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject jobject = default;
            IDictionary<string, object> objItem;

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
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                    }

                    using var response = httpClient.GetAsync("pages/258/resources?format=all");
                    this.DeserializeResponse(objGlobalFormat, response, userLogin, ref jobject);
                }

                var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("maskDirection")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "maskDirection_option1":
                            objItem.Add("value", 0);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "maskDirection_option2":
                            objItem.Add("value", 1);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                    }
                }

                objGlobalFormat.MaskDirection = lstItem;
            }
            catch (Exception)
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()),
                    Type = MessageType.ERROR,
                };
                objGlobalFormat.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Gets the resource type list.
        /// </summary>
        /// <param name="localizationResource">The object localization Resource.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="authToken">The authentication token.</param>
        public void GetResourceTypeList(LocalizationResource localizationResource, UserLogin userLogin, IConfiguration configKeys, string authToken)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            JObject jobject;
            IDictionary<string, object> objItem;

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
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(userLogin.ClientId.ToString()));
                    }

                    using var response = httpClient.GetAsync("pages/258/resources?format=all");
                    if (response.Result.IsSuccessStatusCode)
                    {
                        jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
                    }
                    else
                    {
                        ApiMessage objApiMessage = new ApiMessage
                        {
                            Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                            Type = MessageType.ERROR,
                        };
                        localizationResource.Errors.Add(objApiMessage);
                        return;
                    }
                }

                var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
                var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("resourcesType")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "resourcesType_option0":
                            objItem.Add("value", 0);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "chat");
                            lstItem.Add(objItem);
                            break;
                        case "resourcesType_option1":
                            objItem.Add("value", 1);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "add_alert");
                            lstItem.Add(objItem);
                            break;
                        case "resourcesType_option3":
                            objItem.Add("value", 3);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "error");
                            lstItem.Add(objItem);
                            break;
                        case "resourcesType_option4":
                            objItem.Add("value", 4);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "mouse");
                            lstItem.Add(objItem);
                            break;
                    }
                }

                localizationResource.ResourceTypeList = lstItem;

                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("resourcesType")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "localresourcesType_option1":
                            objItem.Add("value", 1);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "add_alert");
                            lstItem.Add(objItem);
                            break;
                        case "localresourcesType_option3":
                            objItem.Add("value", 4);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "donut_small");
                            lstItem.Add(objItem);
                            break;
                        case "localresourcesType_option2":
                            objItem.Add("value", 2);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "mouse");
                            lstItem.Add(objItem);
                            break;
                        case "localresourcesType_option13":
                            objItem.Add("value", 13);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "view_list");
                            lstItem.Add(objItem);
                            break;
                        case "localresourcesType_option0":
                            objItem.Add("value", 0);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            objItem.Add("iconName", "label");
                            lstItem.Add(objItem);
                            break;
                    }
                }

                localizationResource.LocalResourceTypeList = lstItem;

                lstItem = new List<IDictionary<string, object>>();
                filteredResoureItem.Clear();
                filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("menuResourceType")).ToDictionary(x => x.Key, x => x.Value);
                foreach (var item in filteredResoureItem)
                {
                    objItem = new Dictionary<string, object>();
                    switch (item.Key)
                    {
                        case "menuResourceType_option11":
                            objItem.Add("value", 11);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                        case "menuResourceType_option12":
                            objItem.Add("value", 12);
                            objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                            lstItem.Add(objItem);
                            break;
                    }
                }

                localizationResource.MenuResourceTypeList = lstItem;
                lstItem = GetSchedulerResourcesTypes(resourceData);

                localizationResource.SchedulerResourcesTypes = lstItem;
            }
            catch (Exception)
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()),
                    Type = MessageType.ERROR,
                };
                localizationResource.Errors.Add(objApiMessage);
            }
        }

        /// <summary>
        /// Gets the resource type list.
        /// </summary>
        /// <param name="objGlobalFormat">The Global Format Message.</param>
        /// <param name="response">The response Message.</param>
        /// <param name="userLogin">The User Login Object.</param>
        /// <param name="jobject">The Serialized json object.</param>
        public void DeserializeResponse(GlobalFormat objGlobalFormat, Task<HttpResponseMessage> response, UserLogin userLogin, ref JObject jobject)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                objGlobalFormat.Errors.Add(objApiMessage);
            }
        }

        private static List<IDictionary<string, object>> GetSchedulerResourcesTypes(IEnumerable<object> resourceData)
        {
            IDictionary<string, object> objItem;
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, object> filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains("schedulerResourcesType")).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                objItem = new Dictionary<string, object>();
                switch (item.Key)
                {
                    case "schedulerResourcesType_option0":
                        objItem.Add("value", 5);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                    case "schedulerResourcesType_option1":
                        objItem.Add("value", 6);
                        objItem.Add("label", ((JContainer)((JObject)item.Value).First).First.ToString());
                        lstItem.Add(objItem);
                        break;
                }
            }

            return lstItem;
        }
    }
}
