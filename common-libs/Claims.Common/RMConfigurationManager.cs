// <copyright file="RMConfigurationManager.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using System;
    using System.Collections.Specialized;
    using System.Collections;
    using System.Collections.Generic;
    using System.Configuration;
    using Microsoft.Extensions.Configuration;
    using Claims.Db;
    using Claims.Models;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using Newtonsoft.Json;
    using Claims.Security.Encryption;
    using Claims.ExceptionTypes;

    /// <summary>
    /// Wraps functionality provided by both .Net Configuration APIs
    /// </summary>
    public static class RMConfigurationManager
    {
        #region Public Properties
        /// <summary>
        /// Load WebSetting.xml
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, string> LoadWebConfigSection()
        {
            try
            {
                using var httpClient = new HttpClient();
                httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SettingsAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));
                if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                }

                var response = httpClient.GetAsync("websettings");
                if (response.Result.IsSuccessStatusCode)
                {
                    Dictionary<string, string> WebConfigs = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                    return WebConfigs;
                }
                else
                {
                    ApiMessage objApiMessage = new ApiMessage
                    {
                        Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                        Type = MessageType.ERROR,
                    };

                    throw new RMAppException(objApiMessage.Message);
                }
            }
            catch
            {
                return new Dictionary<string, string>();
            }
        }

        static IConfiguration localJsonConfig;
        static int localLangCode = 0;
        static int localClientId = 0;
        static string localAuthToken;

        /// <summary>
        /// Loads the config setting node.
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, string> LoadAppConfigSetting()
        {
            try
            {
                using var httpClient = new HttpClient();
                httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SettingsAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));
                if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                }

                var response = httpClient.GetAsync("appsettings");
                if (response.Result.IsSuccessStatusCode)
                {
                    Dictionary<string, string> WebConfigs = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                    return WebConfigs;
                }
                else
                {
                    ApiMessage objApiMessage = new ApiMessage
                    {
                        Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                        Type = MessageType.ERROR,
                    };
                    throw new RMAppException(objApiMessage.Message);
                }
            }
            catch
            {
                return new Dictionary<string, string>();
            }
        }

        #endregion Public Properties

        #region Internal Methods
        /// <summary>
        /// Verifies whether a specified configuration section exists
        /// </summary>
        /// <param name="objConfigSection">object instance of the configuration section</param>
        /// <param name="strSectionName">string containing the name of the configuration section</param>
        internal static void CheckConfigurationSection(object objConfigSection, string strSectionName)
        {
            if (objConfigSection == null)
            {
                throw new ConfigurationErrorsException(string.Format("Specified configuration section does not exist or has been removed: {0}", strSectionName));
            }
        }
        #endregion Internal Methods

        #region Public Methods
        /// <summary>
        /// Gets the specified Application Settings from the currently accessible configuration file
        /// </summary>
        /// <param name="strAppSettingKey">string containing the application setting key</param>
        /// <returns>application setting value</returns>
        /// ClientID will remain optional as not all keys will be moved to customer specific db 
        public static string GetAppSetting(IConfiguration configKeys, string strAppSettingKey, int ClientId, int LangCode, string authToken)
        {
            localAuthToken = authToken;
            localJsonConfig = configKeys;
            localClientId = ClientId;
            localLangCode = LangCode;
            string sAppSettingValue = string.Empty;
            try
            {
                using var httpClient = new HttpClient();
                httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SettingsAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));

                if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                }

                var response = httpClient.GetAsync(string.Format("api/settings/appkeys/{0}", strAppSettingKey));
                if (response.Result.IsSuccessStatusCode)
                {
                    sAppSettingValue = JsonConvert.DeserializeObject<string>(response.Result.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    ApiMessage objApiMessage = new ApiMessage
                    {
                        Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                        Type = MessageType.ERROR,
                    };

                    throw new RMAppException(objApiMessage.Message);
                }
            }
            catch
            {
               throw new RMAppException($"Unable to Retrieve Setting {strAppSettingKey}");
            }
            return sAppSettingValue;
        }

        /// <summary>
        /// Gets all of the available settings from a configuration file
        /// when the section is defined as a NameValueCollection (i.e. Key/Value pair)
        /// </summary>
        /// <param name="strSectionName">string containing the name of the defined section in the GetNameValueSectionSettings
        /// Configuration File</param>
        /// <returns>NameValueCollection containing all of the tag elements expressed as key/value pairs</returns>
        /// <example>
        /// <section name="MyNameValueSection" type="System.Configuration.NameValueSectionHandler"/>
        /// <MyNameValueSection>
        /// <add key="mykey" value="myvalue" />
        /// <add key="mykey2" value="myvalue2" />
        /// </MyNameValueSection>
        /// </example>
        /// <remarks>NameValueCollections are particularly useful since they are natively expressed 
        /// as strings and can therefore be easily used to store string collections.  However, given that they are stored 
        /// as strings, an additional cast would be required to cast it to its appropriate object and therefore would be equivalent
        /// to using the SingleTagSectionHandler or DictionarySectionHandler which uses Hashtables instead.  In addition, NameValueCollections
        /// do not have to be unique and therefore can be problematic if configuration sections are accidentally duplicated.
        /// </remarks>
        /// <seealso cref="SingleTagSectionHandler"/>
        /// <seealso cref="DictionarySectionHandler"/>
        public static NameValueCollection GetNameValueSectionSettings(string strSectionName, string sConnString, int p_iClientId, IConfiguration jsonConfig, int LangCode=0, string authToken="")
        {
            Hashtable hstNameValues = GetDictionarySectionSettings(strSectionName, sConnString, p_iClientId, jsonConfig, LangCode, authToken);
            NameValueCollection nvCollSettings = new NameValueCollection();
            if (hstNameValues.Count > 0)
            {
                foreach (DictionaryEntry h in hstNameValues)
                {
                    nvCollSettings.Add(h.Key.ToString(), h.Value.ToString());
                }
            }

            return nvCollSettings;
        }

        /// <summary>
        /// Gets all of the available settings from a configuration file
        /// when the section is defined as a Dictionary collection (i.e. Key/Value pair)
        /// </summary>
        /// <param name="strSectionName">string containing the name of the defined section in the 
        /// Configuration File</param>
        /// <returns>Hashtable containing all of the tag elements expressed as key/value pairs</returns>
        /// <example>
        /// <section name="MyDictionarySection" type="System.Configuration.DictionarySectionHandler"/>
        /// <MyDictionarySection>
        /// <add key="mykey" value="myvalue" />
        /// <add key="mykey2" value="myvalue2" />
        /// </MyDictionarySection>
        /// </example>
        public static Hashtable GetDictionarySectionSettings(string strSectionName, string sConnString, int p_iClientId, IConfiguration jsonConfig, int LangCode, string authToken)
        {
            localAuthToken = authToken;
            localClientId = p_iClientId;
            localJsonConfig = jsonConfig;
            localLangCode = LangCode;
            Hashtable objDictSection;
            try
            {
                using var httpClient = new HttpClient();
                httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SettingsAPIBaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));
                if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                }

                var response = httpClient.GetAsync(string.Format("api/settings/namevaluekeys/{0}", strSectionName));
                if (response.Result.IsSuccessStatusCode)
                {
                    objDictSection = JsonConvert.DeserializeObject<Hashtable>(response.Result.Content.ReadAsStringAsync().Result);
                }
                else
                {
                    ApiMessage objApiMessage = new ApiMessage
                    {
                        Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                        Type = MessageType.ERROR,
                    };
                    throw new RMAppException(objApiMessage.Message);
                }
            }
            catch
            {
                // Don't throw in case of exception.
                throw new RMAppException($"Unable to Retrieve Setting {strSectionName}");
            }

            return objDictSection;
        }

        /// <summary>
        /// Gets a NameValueCollection based on a specified custom configuration
        /// section
        /// </summary>
        /// <param name="strSectionName">string containing the custom configuration section</param>
        /// <returns>NameValueCollection containing all of the settings from the 
        /// custom configuration section</returns>
        public static NameValueCollection GetSectionSettings(string strSectionName, string sConnString, int ClientId, IConfiguration jsonConfig, int LangCode, string authToken)
        {
            Hashtable hstNameValues = GetDictionarySectionSettings(strSectionName, sConnString, ClientId, jsonConfig, LangCode, authToken);
            NameValueCollection nvCollSettings = new NameValueCollection();
            if (hstNameValues.Count > 0)
            {
                foreach (DictionaryEntry h in hstNameValues)
                {
                    nvCollSettings.Add(h.Key.ToString(), h.Value.ToString());
                }
            }

            return nvCollSettings;
        }

        /// <summary>
        /// GetAppkeys
        /// </summary>
        /// <param name="keyname"></param>
        /// <param name="UserLogin"></param>
        /// <param name="ClientId"></param>
        /// <param name="configKeys"></param>
        /// <returns></returns>
        public static string GetAppkeys(string keyname, string connectionString, int ClientId, IConfiguration configKeys)
        {
            string keyvalue;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "KEYNAME", keyname }
            };

            string sSQL = "SELECT VALUE FROM CONFIG_KEYS WHERE NAME=~KEYNAME~";
            object objRdr = DbFactory.ExecuteScalar(connectionString, sSQL, sqlParameters);
            if (objRdr != null)
            {
                keyvalue = objRdr.ToString();
            }
            else
            {
                keyvalue = configKeys.GetValue<string>(keyname);
            }

            return keyvalue;
        }

        #endregion Public Methods
    }
}