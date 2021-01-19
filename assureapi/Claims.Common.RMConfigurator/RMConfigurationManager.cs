using System;
using Claims.Db;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using Claims.Cache;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using System.IO;
using Microsoft.Extensions.FileProviders;
using Sigil;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Claims.Security.Encryption;
using Claims.Security;

namespace Claims.Common
{
    /// <summary>
    /// Wraps functionality provided by both .Net Configuration APIs
    /// 1. WebConfigurationManager
    /// 2. ConfigurationManager
    /// </summary>
    [ClassInterface(ClassInterfaceType.AutoDual)]
    public class RMConfigurationManager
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
                // RMConfigurator objRMConfigurator = new RMConfigurator(localJsonConfig);
                //if (localFileProvider != null)
                //{
                //    var elements = XElement.Load(localFileProvider.GetFileInfo(Path.Combine("/localstorage/claims/userdata/configsetting/websetting.xml")).PhysicalPath).Elements().ToList();
                //    return elements.ToDictionary(key => key.Attribute("SectionName").Value,
                //                            val => val.Attribute("Location") != null ?
                //                            val.Attribute("Location").Value : val.Value);
                //}
                //else
                //{
                //    var elements = XElement.Load(objRMConfigurator.BasePath + "/userdata/ConfigSetting/WebSetting.xml").Elements().ToList();
                //    return elements.ToDictionary(key => key.Attribute("SectionName").Value,
                //                            val => val.Attribute("Location") != null ?
                //                            val.Attribute("Location").Value : val.Value);
                //}
                Dictionary<string, string> WebConfigs = new Dictionary<string, string>();
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SharedFilesAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));
                    if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                    }

                    var response = httpClient.GetAsync("/websettings");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            WebConfigs = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                            return WebConfigs;
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            throw new Exception(objApiMessage.Message);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        static object lockObject = new object();
        static Dictionary<string, string> dictWebConfigSection = null;
        static IConfiguration localJsonConfig;
        static int localLangCode = 0;
        static int localClientId = 0;
        static string localAuthToken;

        /// <summary>
        /// Dictionary property for webConnfigSection
        /// </summary>
        public static Dictionary<string, string> WebConfigSection
        {
            get
            {
                lock (lockObject)
                {
                    if (object.ReferenceEquals(dictWebConfigSection, null))
                    {
                        dictWebConfigSection = LoadWebConfigSection();
                    }

                    return dictWebConfigSection;
                }
            }
        }

        static object lockObj = new object();
        static Dictionary<string, string> dictAppConfig = null;

        /// <summary>
        /// Loads the config setting node.
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, string> LoadAppConfigSetting()
        {
            try
            {
                // RMConfigurator objRMConfigurator = new RMConfigurator(localJsonConfig);
                // if (localFileProvider != null)
                // {
                //     var elements = XElement.Load(localFileProvider.GetFileInfo(Path.Combine("/localstorage/claims/userdata/configsetting/appsetting.xml")).PhysicalPath).Elements().ToList();
                //     return elements.ToDictionary(key => key.Attribute("SettingName").Value,
                //                             val => val.Attribute("Location") != null ?
                //                             val.Attribute("Location").Value : val.Value);
                // }
                // else
                // {
                //     var elements = XElement.Load(objRMConfigurator.BasePath + "\\userdata\\ConfigSetting\\AppSetting.xml").Elements().ToList();
                //     return elements.ToDictionary(key => key.Attribute("SettingName").Value,
                //                             val => val.Attribute("Location") != null ?
                //                             val.Attribute("Location").Value : val.Value);
                // }

                Dictionary<string, string> WebConfigs = new Dictionary<string, string>();
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(localJsonConfig.GetValue<string>("SharedFilesAPIBaseUrl"));
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", localAuthToken.Replace("bearer", string.Empty));
                    if (localJsonConfig.GetValue<bool>("CloudDeployed"))
                    {
                        httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(localClientId.ToString()));
                    }

                    var response = httpClient.GetAsync("/appsettings");
                    {
                        if (response.Result.IsSuccessStatusCode)
                        {
                            WebConfigs = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Result.Content.ReadAsStringAsync().Result);
                            return WebConfigs;
                        }
                        else
                        {
                            APIMessage objApiMessage = new APIMessage();
                            objApiMessage.Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("SharedFilesAPI.Get", localClientId, localLangCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result;
                            objApiMessage.Type = MessageType.ERROR;
                            throw new Exception(objApiMessage.Message);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public static Dictionary<string, string> AppConfigSetting
        {
            get
            {
                lock (lockObj)
                {
                    if (object.ReferenceEquals(dictAppConfig, null))
                    {
                        dictAppConfig = LoadAppConfigSetting();
                    }

                    return dictAppConfig;
                }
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
        public static string GetAppSetting(IConfiguration configKeys, string strAppSettingKey, string sConnString = "", int ClientId = 0, int LangCode = 0, string authToken = "")
        {
            string sAppSettingValue = "";
            string sAppSettingKeyLocation = string.Empty;
            localJsonConfig = configKeys;
            localClientId = ClientId;
            localLangCode = LangCode;
            localAuthToken = authToken;
            dictAppConfig = AppConfigSetting;
            if (ClientId == 0 && (dictAppConfig == null || (dictAppConfig.ContainsKey(strAppSettingKey) && ((dictAppConfig.TryGetValue(strAppSettingKey, out sAppSettingKeyLocation) ? sAppSettingKeyLocation : string.Empty).ToLower().Equals("file")))))
            {
                sAppSettingValue = configKeys.GetValue<string>(strAppSettingKey);
            }
            else
            {
                CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
                if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", strAppSettingKey, sConnString), ClientId))
                {
                    string sSQL = String.Format("select VALUE from config_keys where NAME = '{0}'", strAppSettingKey);
                    using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            sAppSettingValue = objRdr["VALUE"].ToString();
                        }
                        else
                        {
                            sAppSettingValue = ConfigurationManager.AppSettings[strAppSettingKey];
                        }
                    }
                    objCacheCommonFunctions.AddValue2Cache<string>(String.Format("{0}_{1}", strAppSettingKey, sConnString), ClientId, sAppSettingValue);
                }
                else
                {
                    sAppSettingValue = objCacheCommonFunctions.RetreiveValueFromCache<string>(String.Format("{0}_{1}", strAppSettingKey, sConnString), ClientId);
                }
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
        public static NameValueCollection GetNameValueSectionSettings(string strSectionName, string sConnString, int p_iClientId, IConfiguration jsonConfig, int LangCode = 0, string authToken = "")
        {
            localJsonConfig = jsonConfig;
            localClientId = p_iClientId;
            localLangCode = LangCode;
            localAuthToken = authToken;
            NameValueCollection nvCollSettings = null;
            string sWebSettingKeyLocation = string.Empty;
            dictWebConfigSection = WebConfigSection;
            if (p_iClientId == 0 && (dictWebConfigSection == null || (dictWebConfigSection.ContainsKey(strSectionName) && ((dictWebConfigSection.TryGetValue(strSectionName, out sWebSettingKeyLocation) ? sWebSettingKeyLocation : string.Empty).ToLower().Equals("file")))))
                nvCollSettings = ConfigurationManager.GetSection(strSectionName) as NameValueCollection;
            else
            {
                CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(jsonConfig);
                if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId))
                {
                    nvCollSettings = new NameValueCollection();
                    string sSQL = String.Format("select distinct ck.name as NAME, ck.value as VALUE from config_sections cs"
                   + " inner join config_keys ck on cs.row_id=ck.section_id where cs.name = '{0}'", strSectionName);

                    using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            do
                            {
                                nvCollSettings.Add(objRdr["NAME"].ToString(), objRdr["VALUE"].ToString());
                            }
                            while (objRdr.Read());
                        }
                        else
                        {
                            nvCollSettings = ConfigurationManager.GetSection(strSectionName) as NameValueCollection;
                        }
                    }
                    objCacheCommonFunctions.AddValue2Cache<NameValueCollection>(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId, nvCollSettings);
                }
                else
                    nvCollSettings = objCacheCommonFunctions.RetreiveValueFromCache<NameValueCollection>(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId);

            }

            CheckConfigurationSection(nvCollSettings, strSectionName);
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
        public static Hashtable GetDictionarySectionSettings(string strSectionName, string sConnString, int p_iClientId, IConfiguration jsonConfig, int LangCode = 0, string authToken = "")
        {
            localJsonConfig = jsonConfig;
            localClientId = p_iClientId;
            localLangCode = LangCode;
            localAuthToken = authToken;
            Hashtable objDictSection = new Hashtable();
            string sWebSettingKeyLocation = string.Empty;// Changes by Ksingh50 for RMA-55331
            dictWebConfigSection = WebConfigSection;
            if (p_iClientId == 0 && (dictWebConfigSection == null || (dictWebConfigSection.ContainsKey(strSectionName) && ((dictWebConfigSection.TryGetValue(strSectionName, out sWebSettingKeyLocation) ? sWebSettingKeyLocation : string.Empty).ToLower().Equals("file")))))
            {
                objDictSection = ConfigurationManager.GetSection(strSectionName) as Hashtable;
            }
            else
            {
                CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(jsonConfig);
                if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId))
                {
                    string sSQL = String.Format("select distinct ck.name as NAME, ck.value as VALUE from config_sections cs"
                    + " inner join config_keys ck on cs.row_id=ck.section_id where cs.name ='{0}'", strSectionName);
                    using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            do
                            {
                                objDictSection.Add(objRdr["NAME"].ToString(), objRdr["VALUE"].ToString());
                            }
                            while (objRdr.Read());
                        }
                        else
                        {
                            objDictSection = ConfigurationManager.GetSection(strSectionName) as Hashtable;
                        }
                    }
                    objCacheCommonFunctions.AddValue2Cache<Hashtable>(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId, objDictSection);
                }
                else
                {
                    objDictSection = objCacheCommonFunctions.RetreiveValueFromCache<Hashtable>(String.Format("{0}_{1}", strSectionName, sConnString), p_iClientId);
                }
            }

            CheckConfigurationSection(objDictSection, strSectionName);

            return objDictSection;
        }

        /// <summary>
        /// Gets a NameValueCollection based on a specified custom configuration
        /// section
        /// </summary>
        /// <param name="strSectionName">string containing the custom configuration section</param>
        /// <returns>NameValueCollection containing all of the settings from the 
        /// custom configuration section</returns>
        public static NameValueCollection GetSectionSettings(string strSectionName, string sConnString, int ClientId, IConfiguration jsonConfig, int LangCode = 0, string authToken = "")
        {
            localJsonConfig = jsonConfig;
            localClientId = ClientId;
            localLangCode = LangCode;
            localAuthToken = authToken;
            NameValueCollection nvCollSettings = new NameValueCollection();
            string sWebSettingKeyLocation = string.Empty;
            dictWebConfigSection = WebConfigSection;
            if (ClientId == 0 && (dictWebConfigSection == null || (dictWebConfigSection.ContainsKey(strSectionName) && ((dictWebConfigSection.TryGetValue(strSectionName, out sWebSettingKeyLocation) ? sWebSettingKeyLocation : string.Empty).ToLower().Equals("file")))))
            {
                NameValueSection nvSection = ConfigurationManager.GetSection(strSectionName) as NameValueSection;
                foreach (NameValueConfigurationElement nvConfigElement in nvSection.Settings)
                {
                    nvCollSettings.Add(nvConfigElement.Name, nvConfigElement.Value);
                }
            }
            else
            {
                CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(jsonConfig);
                if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", strSectionName, sConnString), ClientId))
                {
                    string sSQL = String.Format("select distinct ck.name as NAME, ck.value as VALUE from config_sections cs"
                        + " inner join config_keys ck on cs.row_id=ck.section_id where cs.name = '{0}'", strSectionName);
                    using (DbReader objRdr = DbFactory.GetDbReader(sConnString, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            do
                            {
                                nvCollSettings.Add(objRdr["NAME"].ToString(), objRdr["VALUE"].ToString());
                            }
                            while (objRdr.Read());
                        }
                        else
                        {
                            NameValueSection nvSection = ConfigurationManager.GetSection(strSectionName) as NameValueSection;
                            foreach (NameValueConfigurationElement nvConfigElement in nvSection.Settings)
                            {
                                nvCollSettings.Add(nvConfigElement.Name, nvConfigElement.Value);
                            }
                        }
                    }
                    objCacheCommonFunctions.AddValue2Cache<NameValueCollection>(String.Format("{0}_{1}", strSectionName, sConnString), ClientId, nvCollSettings);
                }
                else
                {
                    nvCollSettings = objCacheCommonFunctions.RetreiveValueFromCache<NameValueCollection>(String.Format("{0}_{1}", strSectionName, sConnString), ClientId);
                }
            }

            return nvCollSettings;
        }

        public static void GetAcrosoftSettings(string sConnString, int iClientId, IConfiguration jsonConfig)
        {
            AcrosoftSection.GetAcrosoftSection(sConnString, iClientId, jsonConfig);
        }
        #endregion Public Methods
    }
}