// <copyright file="LocalizationSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.LocalizationSetup
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    /// Localization Setup Helper class.
    /// </summary>
    public class LocalizationSetup : ILocalization
    {
        private readonly string searchPageId = "255";

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalizationSetup"/> class.
        /// </summary>
        public LocalizationSetup()
        {
        }

        /// <summary>
        /// Loads Localization Settings.
        /// </summary>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Localization Settings.</returns>
        public LocalizationResource LoadLocalizationSettings(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            LocalizationResource objLocalizationResource = new LocalizationResource();
            LocalizationHelper localizationHelper = new LocalizationHelper();
            Codes countryCode = new Codes();
            UtilitiesHelper objHelper = new UtilitiesHelper();
            LocalCache localCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys);
            SysSettings objSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys);

            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            countryCode.Id = Conversion.ConvertStrToInteger(objSettings.RetrieveSystemSettings("BASE_CURRENCY_CODE"));
            objHelper.SetCodeInfo(countryCode, localCache);

            objLocalizationResource.SelectedLanguage = Conversion.ConvertStrToInteger(baseLangCode);
            localizationHelper.GetLanguageList(objLocalizationResource, connectionStringKeys.RMXSecurity);
            localizationHelper.GetResourceTypeList(objLocalizationResource, objUserLogin, configKeys, authToken);
            objLocalizationResource.UseMultipleCurrency = Conversion.ConvertStrToBool(objSettings.RetrieveSystemSettings("USE_MULTI_CURRENCY"));
            objLocalizationResource.BaseCurrency = countryCode;
            return objLocalizationResource;
        }

        /// <summary>
        /// Loads Global Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="searchNode">Search Node.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Global Resource List.</returns>
        public List<IDictionary<string, object>> LoadGlobalResources(int langId, int resourceType, string searchNode, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            List<IDictionary<string, object>> lstGlobalMessage;

            ResourceHelper objResourceHelper = new ResourceHelper();
            if (resourceType == 12) //// Ux MDI Menu.
            {
                List<IDictionary<string, object>> lstAllMDINode = objResourceHelper.GetUXMdiRootKeys(searchNode.Replace("uxmdimenu.", string.Empty), resourceType, langId.ToString(), baseLangCode, configKeys, connectionStringKeys);
                lstGlobalMessage = lstAllMDINode.Where(messageItem => messageItem["resourceType"].ToString() == resourceType.ToString()).ToList();
            }
            else
            {
                lstGlobalMessage = objResourceHelper.GetGlobalResourceInfo(resourceType.ToString(), baseLangCode, langId.ToString(), connectionStringKeys);
            }

            return lstGlobalMessage;
        }

        /// <summary>
        /// Loads Multi Lingual Pages.
        /// </summary>
        /// <param name="viewConStr">View connection string.</param>
        /// <returns>Multi Lingual Page List.</returns>
        public List<IDictionary<string, object>> LoadMLPages(string viewConStr)
        {
            IDictionary<string, object> objMLPage;
            List<IDictionary<string, object>> lstMLPage = new List<IDictionary<string, object>>();
            string mlSql = "SELECT PAGE_ID, PAGE_NAME FROM PAGE_INFO ORDER BY PAGE_NAME";
            using (DbReader objReader = DbFactory.GetDbReader(viewConStr, mlSql))
            {
                while (objReader.Read())
                {
                    objMLPage = new Dictionary<string, object>
                    {
                        { "value", objReader.GetInt32("PAGE_ID") },
                        { "label", objReader.GetString("PAGE_NAME") },
                    };
                    lstMLPage.Add(objMLPage);
                }
            }

            return lstMLPage;
        }

        /// <summary>
        /// Loads Global Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="pageId">Page Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Global Resource List.</returns>
        public List<IDictionary<string, object>> LoadLocalResources(int langId, int resourceType, int pageId, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            bool isFDMScreen = false;
            if ((pageId >= 10000) && (pageId != 1480000) && (pageId != 1470000) && (pageId != 1460000) && (pageId != 20009))
            {
                isFDMScreen = true;
            }

            ResourceHelper objResourceHelper = new ResourceHelper();
            List<IDictionary<string, object>> lstResourceMessage = objResourceHelper.GetPageResourceInfo(pageId.ToString(), objUserLogin, isFDMScreen, baseLangCode, langId.ToString(), connectionStringKeys, configKeys, authToken);
            return lstResourceMessage.Where(messageItem => messageItem["resourceType"].ToString() == resourceType.ToString()).ToList();
        }

        /// <summary>
        /// Loads UX MDI Menu Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>UX MDI Menu List.</returns>
        public List<IDictionary<string, object>> LoadUXMDIResources(int langId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            int resourceType = 12;
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            ResourceHelper objResourceHelper = new ResourceHelper();
            List<IDictionary<string, object>> lstAllMDINode = objResourceHelper.GetUXMdiRootKeys(string.Empty, resourceType, langId.ToString(), baseLangCode, configKeys, connectionStringKeys);
            return lstAllMDINode.Where(messageItem => messageItem["resourceType"].ToString() == resourceType.ToString()).ToList();
        }

        /// <summary>
        /// Loads UX MDI Menu Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>UX MDI Menu List.</returns>
        public string LoadMenuResources(int langId, int resourceType, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            string menuXmlQuery = string.Empty;
            LocalizationHelper localizationHelper = new LocalizationHelper();

            switch (resourceType)
            {
                case 9: //// ChildScreen Xml
                    menuXmlQuery = "SELECT CHILDSCREEN_XML AS MENUXML FROM MDI_MENU WHERE LANGUAGE_CODE=~LANGCODE~";
                    break;
                case 10: //// MDI Menu Xml
                    menuXmlQuery = "SELECT MDIMENU_XML AS MENUXML FROM MDI_MENU WHERE LANGUAGE_CODE=~LANGCODE~";
                    break;
                case 11: //// UxChildScreen Xml
                    menuXmlQuery = "SELECT UX_CHILDSCREEN_XML AS MENUXML FROM MDI_MENU WHERE LANGUAGE_CODE=~LANGCODE~";
                    break;
            }

            string menuResource = localizationHelper.GetFormattedMenuXML(menuXmlQuery, connectionStringKeys.ViewDataSource, baseLangCode, langId.ToString());

            return menuResource;
        }

        /// <summary>
        /// Loads Task Xml.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="taskId">Resource Type.</param>
        /// <param name="subTaskId">Sub Task Id.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Task Xml.</returns>
        public string LoadTaskXml(int langId, int taskId, int subTaskId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            string taskName = this.GetTaskName(taskId, connectionStringKeys);
            string subtaskName = this.GetSubTaskNameId(subTaskId, connectionStringKeys);
            taskName = Regex.Replace(taskName, @"\s", string.Empty);
            subtaskName = Regex.Replace(subtaskName, @"\s", string.Empty);
            if (taskName != "HistoryTracking")
            {
                taskName = this.GetTakName(taskName, subtaskName);
            }

            string menuXmlQuery;
            LocalizationHelper localizationHelper = new LocalizationHelper();

            menuXmlQuery = "SELECT TASK_XML FROM SCHEDULER_TASK_VIEWS WHERE LANGUAGE_CODE= ~LANGCODE~ AND TASK_NAME = ~TASKNAME~";

            string menuResource = localizationHelper.GetFormattedMenuXMLForTask(menuXmlQuery, connectionStringKeys.ViewDataSource, baseLangCode, langId.ToString(), taskName);

            return menuResource;
        }

        /// <summary>
        /// Loads Search Category List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category List.</returns>
        public List<IDictionary<string, object>> LoadSearchCategories(int langId, int resourceType, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            LocalizationHelper localizationHelper = new LocalizationHelper();
            Dictionary<string, string> dictTypeResourceMessage = localizationHelper.GetResourceByResourceType(objUserLogin, baseLangCode, langId.ToString(), connectionStringKeys, configKeys, authToken);
            return localizationHelper.LoadSearchResource(objUserLogin.objRiskmasterDatabase.ConnectionString, dictTypeResourceMessage, resourceType);
        }

        /// <summary>
        /// Loads Search Category Group or Field Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="categoryId">Category Id.</param>
        /// <param name="displayCategory">Group Name.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category Group or Field Resource List.</returns>
        public List<IDictionary<string, object>> LoadSearchCategoryResource(int langId, int resourceType, int categoryId, string displayCategory, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            LocalizationHelper localizationHelper = new LocalizationHelper();
            Dictionary<string, string> dictTypeResourceMessage = localizationHelper.GetResourceByResourceType(objUserLogin, baseLangCode, langId.ToString(), connectionStringKeys, configKeys, authToken);
            return localizationHelper.LoadSearchResource(objUserLogin.objRiskmasterDatabase.ConnectionString, dictTypeResourceMessage, resourceType, categoryId, 0, displayCategory);
        }

        /// <summary>
        /// Loads Search Category Group or Field Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="admTableId">Admin tracking table Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category Group or Field Resource List.</returns>
        public List<IDictionary<string, object>> LoadAdmTableResource(int langId, int resourceType, int admTableId, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            LocalizationHelper localizationHelper = new LocalizationHelper();
            Dictionary<string, string> dictTypeResourceMessage = localizationHelper.GetResourceByResourceType(objUserLogin, baseLangCode, langId.ToString(), connectionStringKeys, configKeys, authToken);
            return localizationHelper.LoadSearchResource(objUserLogin.objRiskmasterDatabase.ConnectionString, dictTypeResourceMessage, resourceType, 20, admTableId);
        }

        /// <summary>
        /// Get Globalization Language Formats.
        /// </summary>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Globalization Language Formats.</returns>
        public List<RegionalFormat> LoadRegionalFormats(UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            List<RegionalFormat> lstRegionalFormat = new List<RegionalFormat>();
            RegionalFormat objRegionalFormat;
            GlobalFormat objGlobalFormat;
            objGlobalFormat = this.GetGlobalFormatsList(objUserLogin, configKeys, authToken);
            int iDefaultCountry = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), objUserLogin.ClientId);
            string sSQL = "SELECT CODE_ID,SHORT_CODE,CODE_DESC FROM CODES_TEXT WHERE CODE_ID IN (SELECT CODE_ID FROM CODES WHERE TABLE_ID=(SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='COUNTRY') AND DELETED_FLAG='0')";
            using (DbReader objRead = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objRead.Read())
                {
                    objRegionalFormat = new RegionalFormat
                    {
                        RowId = objRead.GetInt("CODE_ID"),
                    };
                    string sCountryRowId = objRegionalFormat.RowId.ToString();
                    objRegionalFormat.CountryName = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC"));

                    this.SetRegionalFormatParameters(objUserLogin, sCountryRowId, ref objGlobalFormat, ref objRegionalFormat);

                    string sSql = string.Format("SELECT SSN_FORMATDESC, SSN_ISNUMERIC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sCountryRowId);
                    this.SetSSNAndMask(sSql, objUserLogin, ref objGlobalFormat, ref objRegionalFormat, out int isNumericFlag, out int iMaskLength);

                    this.SetIsNumericField(isNumericFlag, iMaskLength, ref objRegionalFormat);

                    bool bUseGST = false;
                    bool bAutoCalcDescAdj = false;
                    int iGSTLenght = 0;
                    double dblGSTRate = 0;
                    using (DbReader objGSTRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM GST_SETTING WHERE COUNTRY_ID=" + sCountryRowId))
                    {
                        if (objGSTRdr.Read())
                        {
                            bAutoCalcDescAdj = Conversion.ConvertObjToBool(objGSTRdr.GetValue("AUTO_DESC_ADJ"), objUserLogin.ClientId);
                            bUseGST = Conversion.ConvertObjToBool(objGSTRdr.GetValue("USE_GST"), objUserLogin.ClientId);
                            dblGSTRate = Conversion.ConvertObjToDouble(objGSTRdr.GetValue("GST_RATE"), objUserLogin.ClientId);
                            iGSTLenght = Conversion.ConvertObjToInt(objGSTRdr.GetValue("GSTN_LENGTH"), objUserLogin.ClientId);
                        }
                    }

                    objRegionalFormat.UseGST = bUseGST;
                    objRegionalFormat.AutoCalcDescAdj = bAutoCalcDescAdj;
                    objRegionalFormat.GSTNLength = iGSTLenght;
                    objRegionalFormat.GSTNLengthColumn = Convert.ToString(objRegionalFormat.GSTNLength);
                    objRegionalFormat.GSTRate = dblGSTRate.ToString() + "%";
                    if (objRegionalFormat.UseGST)
                    {
                        objRegionalFormat.UseGSTColumn = "True";
                    }
                    else
                    {
                        objRegionalFormat.UseGSTColumn = "False";
                    }

                    if (objRegionalFormat.AutoCalcDescAdj)
                    {
                        objRegionalFormat.AutoCalcDescAdjColumn = "True";
                    }
                    else
                    {
                        objRegionalFormat.AutoCalcDescAdjColumn = "False";
                    }

                    if (iDefaultCountry == Conversion.ConvertStrToInteger(sCountryRowId))
                    {
                        objRegionalFormat.DefaultCountry = true;
                    }
                    else
                    {
                        objRegionalFormat.DefaultCountry = false;
                    }

                    if (objRegionalFormat.DefaultCountry)
                    {
                        objRegionalFormat.DefaultCountryColumn = "True";
                    }
                    else
                    {
                        objRegionalFormat.DefaultCountryColumn = "False";
                    }

                    lstRegionalFormat.Add(objRegionalFormat);
                }
            }

            return lstRegionalFormat;
        }

        /// <summary>
        /// Get Globalization Language Formats.
        /// </summary>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Globalization Language Formats.</returns>
        public GlobalFormat GetGlobalFormatsList(UserLogin objUserLogin, IConfiguration configKeys, string authToken)
        {
            GlobalFormat objGlobalFormat = new GlobalFormat();
            LocalizationHelper localizationHelper = new LocalizationHelper();
            localizationHelper.GetStandardFormatsList(objGlobalFormat, objUserLogin, configKeys, authToken);
            localizationHelper.GetResourceList(objGlobalFormat, objUserLogin, configKeys, authToken);
            return objGlobalFormat;
        }

        /// <summary>
        /// Pre Save Validation.
        /// </summary>
        /// <param name="objRegionalFormat">RegionalFormat instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        public void PreSaveValidation(RegionalFormat objRegionalFormat, UserLogin objUserLogin)
        {
            string[] sDataSeparator = { "," };
            Dictionary<int, string> ssnFormatList = new Dictionary<int, string>();
            string ssnCodes = string.Empty;
            this.SetRegionalFormat(objRegionalFormat, ref ssnCodes, ref ssnFormatList, objUserLogin);

            DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, string.Format("DELETE FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", objRegionalFormat.RowId));
            DbWriter dbr = DbFactory.GetDbWriter(objUserLogin.objRiskmasterDatabase.ConnectionString);
            if (objRegionalFormat.DefaultCountry)
            {
                DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM SSN_FORMAT WHERE COUNTRY_ID=-1");
                dbr = DbFactory.GetDbWriter(objUserLogin.objRiskmasterDatabase.ConnectionString);
            }

            string[] value = ssnCodes.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries);

            if (value.Length == 0)
            {
                dbr.Tables.Add("SSN_FORMAT");
                dbr.Fields.Add("COUNTRY_ID", objRegionalFormat.RowId);
                dbr.Fields.Add("SSN_FORMATDESC", 0);
                dbr.Fields.Add("SSN_ISNUMERIC", objRegionalFormat.IsNumeric);
                dbr.Fields.Add("MASK_LENGTH", objRegionalFormat.MaskLength);
                dbr.Fields.Add("MASK_DIRECTION", objRegionalFormat.MaskDirection);
                dbr.Execute();
                dbr.Reset(true);
            }
            else
            {
                foreach (string str in value)
                {
                    dbr.Tables.Add("SSN_FORMAT");
                    if (!string.IsNullOrEmpty(str))
                    {
                        dbr.Fields.Add("COUNTRY_ID", objRegionalFormat.RowId);
                        dbr.Fields.Add("SSN_FORMATDESC", str);
                        dbr.Fields.Add("SSN_ISNUMERIC", objRegionalFormat.IsNumeric);
                        dbr.Fields.Add("MASK_LENGTH", objRegionalFormat.MaskLength);
                        dbr.Fields.Add("MASK_DIRECTION", objRegionalFormat.MaskDirection);
                        dbr.Execute();
                        dbr.Reset(true);
                    }
                }
            }

            dbr.Reset(true);

            if (objRegionalFormat.DefaultCountry)
            {
                this.InsertDefaultCountry(value, dbr, objRegionalFormat);
            }
        }

        /// <summary>
        /// Save Global Configuration Settings.
        /// </summary>
        /// <param name="objLocalizationResource">GlobalizationResource Instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Global Configuration Settings.</returns>
        public LocalizationResource SaveGlobalConfigSettings(LocalizationResource objLocalizationResource, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            string useMultiCurr = "0";
            SysSettings objSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (objLocalizationResource.UseMultipleCurrency)
            {
                useMultiCurr = "-1";
            }

            objSettings.AssignSystemSettings("USE_MULTI_CURRENCY", useMultiCurr);
            objSettings.AssignSystemSettings("BASE_CURRENCY_CODE", Convert.ToString(objLocalizationResource.BaseCurrency.Id));
            objSettings.SaveSystemSettings();

            UtilitiesHelper objHelper = new UtilitiesHelper();
            LocalCache localCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys);
            objHelper.SetCodeInfo(objLocalizationResource.BaseCurrency, localCache);
            return objLocalizationResource;
        }

        /// <summary>
        /// Saves Localization resources.
        /// </summary>
        /// <param name="resourceItemId">Selected resource item id.</param>
        /// <param name="resourceTypeId">Selected resource type id.</param>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">App setting keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <param name="authToken">Authorization Token.</param>
        /// <returns>Saves Localization Resources.</returns>
        public ResourceOption SaveLocalResource(int resourceItemId, int resourceTypeId, ResourceOption objResourceItem, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            ResourceHelper objResourceHelper = new ResourceHelper();
            XmlDocument objDoc = new XmlDocument();
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            switch (resourceTypeId)
            {
                case 5: //// Search Field
                case 6: //// Search Group
                case 7: //// Search Category
                case 8: ///// Admin tracking table
                    objResourceItem.PageId = this.searchPageId;
                    objResourceHelper.SaveResources(objResourceItem, baseLangCode, connectionStringKeys.ViewDataSource, objUserLogin.LoginName, objUserLogin.ClientId);
                    break;
                case 9: //// Child Menu
                    objResourceItem.ResourceKey = "CHILDSCREENXML";
                    objDoc.LoadXml(objResourceItem.ResourceValue.Trim());
                    objResourceItem.ResourceValue = objDoc.OuterXml;
                    objResourceHelper.SaveResources(objResourceItem, baseLangCode, connectionStringKeys.ViewDataSource, objUserLogin.LoginName, objUserLogin.ClientId);
                    break;
                case 10: //// MDI menu
                    objResourceItem.ResourceKey = "MDIMenuXML";
                    objDoc.LoadXml(objResourceItem.ResourceValue.Trim());
                    objResourceItem.ResourceValue = objDoc.OuterXml;
                    objResourceHelper.SaveResources(objResourceItem, baseLangCode, connectionStringKeys.ViewDataSource, objUserLogin.LoginName, objUserLogin.ClientId);
                    break;
                case 11: //// UX Child Menu
                    objResourceItem.ResourceKey = "UX_CHILDSCREEN_XML";
                    objDoc.LoadXml(objResourceItem.ResourceValue.Trim());
                    objResourceItem.ResourceValue = objDoc.OuterXml;
                    objResourceHelper.SaveResources(objResourceItem, baseLangCode, connectionStringKeys.ViewDataSource, objUserLogin.LoginName, objUserLogin.ClientId);
                    new UtilitiesHelper().ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "menuconfiguration/configurations/MDIChildScreen");
                    break;
                default:
                    string key;
                    UtilitiesHelper utilitiesHelper = new UtilitiesHelper();
                    if (resourceItemId == 0 || resourceItemId == 2 || resourceItemId == 12 || resourceItemId == 5 || resourceItemId == 6) //// Global Resource or UX MDI menu
                    {
                        objResourceItem.PageId = "GlobalMessages";
                        key = "global_" + objUserLogin.ClientId.ToString() + "_" + objResourceItem.LanguageId.ToString();
                    }
                    else
                    {
                        key = "local_" + objResourceItem.PageId + "_" + objUserLogin.ClientId.ToString() + "_" + objResourceItem.LanguageId.ToString();
                    }

                    if (!string.IsNullOrEmpty(objResourceItem.PageId))
                    {
                        objResourceHelper.SaveResources(objResourceItem, baseLangCode, connectionStringKeys.ViewDataSource, objUserLogin.LoginName, objUserLogin.ClientId);
                        LocalCache localCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys);
                        localCache.RemoveAnyKeyFromCache(key);
                        if (!objResourceItem.PageId.Equals("GlobalMessages", StringComparison.InvariantCultureIgnoreCase))
                        {
                            utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "resources/pages/" + objResourceItem.PageId);
                        }
                    }

                    utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "globalresources/" + objResourceItem.ResourceKey);
                    utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "menuconfiguration/configurations/MDIMenu");
                    break;
            }

            return objResourceItem;
        }

        /// <summary>
        /// Saves Scheduler Tasks.
        /// </summary>
        /// <param name="langId">LANG id.</param>
        /// <param name="taskId">Task id.</param>
        /// <param name="subTaskId">sub task id.</param>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="authToken">Authorization Token.</param>
        /// <returns>Save Scheduler Tasks.</returns>
        public ResourceOption SaveSchedulerTasks(int langId, int taskId, int subTaskId, ResourceOption objResourceItem, UserLogin objUserLogin, string authToken)
        {
            ResourceHelper objResourceHelper = new ResourceHelper();
            XmlDocument objDoc = new XmlDocument();
            string taskName = this.GetTaskName(taskId, objUserLogin.ConnectionStrings);
            taskName = Regex.Replace(taskName, @"\s", string.Empty);
            string subtaskName = this.GetSubTaskNameId(subTaskId, objUserLogin.ConnectionStrings);
            subtaskName = Regex.Replace(subtaskName, @"\s", string.Empty);
            taskName = this.GetTakName(taskName, subtaskName);
            objResourceItem.ResourceKey = taskName;
            objDoc.LoadXml(objResourceItem.ResourceValue.Trim());
            objResourceItem.ResourceValue = objDoc.OuterXml;
            objResourceHelper.SaveTasks(objResourceItem, objUserLogin.ConnectionStrings.ViewDataSource, objUserLogin.ClientId);

            return objResourceItem;
        }

        /// <summary>
        /// Get the scheduler tasks.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>The list of scheduler tasks.</returns>
        public List<IDictionary<string, object>> GetTasks(string connectionString)
        {
            IDictionary<string, object> task;
            List<IDictionary<string, object>> tasks = new List<IDictionary<string, object>>();
            Dictionary<string, string> dictParams = new ();
            dictParams.Add("REMOVETASK", "Adjuster Transfer");
            string mlSql = "SELECT TASK_TYPE_ID, NAME FROM TM_TASK_TYPE WHERE IS_UX_JOB IS NOT NULL AND IS_UX_JOB <> 0 AND NAME<>~REMOVETASK~";
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, mlSql, dictParams))
            {
                while (objReader.Read())
                {
                    task = new Dictionary<string, object>
                    {
                        { "value", objReader.GetInt32("TASK_TYPE_ID") },
                        { "label", objReader.GetString("NAME") },
                    };
                    tasks.Add(task);
                }
            }

            return tasks;
        }

        /// <summary>
        /// Get the scheduler sub tasks.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="taskId">Task Id.</param>
        /// <returns>The list of scheduler sub tasks.</returns>
        public List<IDictionary<string, object>> GetSubTasks(string connectionString, int taskId)
        {
            IDictionary<string, object> task;
            List<IDictionary<string, object>> tasks = new List<IDictionary<string, object>>();
            Dictionary<string, int> dictParams = new Dictionary<string, int>
            {
                { "TASK_ID", taskId },
            };

            string mlSql = "SELECT SUB_TASK_ID, SUB_TASK_NAME FROM TM_SUB_TASK_TYPE WHERE TASK_TYPE_ID=~TASK_ID~";
            using (DbReader objReader = DbFactory.ExecuteReader(connectionString, mlSql, dictParams))
            {
                while (objReader.Read())
                {
                    task = new Dictionary<string, object>
                    {
                        { "value", objReader.GetInt32("SUB_TASK_ID") },
                        { "label", objReader.GetString("SUB_TASK_NAME") },
                    };
                    tasks.Add(task);
                }
            }

            return tasks;
        }

        /// <summary>
        /// Get the scheduler task resources.
        /// </summary>
        /// <param name="taskId">The task Id.</param>
        /// <param name="subTaskId">The subtask Id.</param>
        /// <param name="resourceType">The resource type.</param>
        /// <param name="languageCode">The language code.</param>
        /// <param name="connectionStrings">the connection strings.</param>
        /// <param name="configuration"> Configuration.</param>
        /// <returns>List of resources.</returns>
        public List<ResourceItem> GetTaskResources(int taskId, int subTaskId, int resourceType, int languageCode, ConnectionStrings connectionStrings, IConfiguration configuration)
        {
            string taskName = this.GetTaskName(taskId, connectionStrings);
            string subtaskName = this.GetSubTaskNameId(subTaskId, connectionStrings);
            List<string> taskPrefix = this.GetTaskPrefix(taskName, subtaskName);
            if ((taskPrefix != null) && (!taskPrefix.Any()))
            {
                return new List<ResourceItem>();
            }

            return this.GetTaskMessages(resourceType, languageCode, connectionStrings, taskPrefix, configuration);
        }

        private List<ResourceItem> GetTaskMessages(int resourceType, int languageCode, ConnectionStrings connectionStrings, List<string> taskPrefix, IConfiguration configuration)
        {
            int baseLangCode = Conversion.ConvertStrToInteger(configuration.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0]);
            List<ResourceItem> messages = this.GetTaskMLMessages(resourceType, languageCode, connectionStrings, taskPrefix);
            if (baseLangCode == languageCode)
            {
                return messages;
            }

            List<ResourceItem> baseMessages = this.GetTaskMLMessages(resourceType, baseLangCode, connectionStrings, taskPrefix);
            List<ResourceItem> missingMessages = baseMessages.Where(basemessage => !messages.Any(message => message.ResourceKey.Equals(basemessage.ResourceKey))).ToList();
            missingMessages.ForEach(message => messages.Add(message));
            return messages;
        }

        private List<ResourceItem> GetTaskMLMessages(int resourceType, int languageCode, ConnectionStrings connectionStrings, List<string> taskPrefix)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append($"SELECT * FROM GLOBAL_RESOURCE WHERE (");
            foreach (var item in taskPrefix.Select((value, index) => new { value, index }))
            {
                if (item.index == 0)
                {
                    sql.Append($"RESOURCE_KEY LIKE '{item.value}%'");
                }
                else
                {
                    sql.Append($" OR RESOURCE_KEY LIKE '{item.value}%'");
                }
            }

            sql.Append($") AND RESOURCE_TYPE = ~RESOURCETYPE~ AND LANGUAGE_ID = ~LANGUAGEID~");

            Dictionary<string, int> parms = new Dictionary<string, int>
            {
                { "RESOURCETYPE", resourceType },
                { "LANGUAGEID", languageCode },
            };

            List<ResourceItem> messages = new List<ResourceItem>();
            ResourceItem message;
            DbReader reader;
            using (reader = DbFactory.ExecuteReader(connectionStrings.ViewDataSource, sql.ToString(), parms))
            {
                while (reader.Read())
                {
                    message = new ResourceItem
                    {
                        ResourceId = reader.GetInt32("GLOBAL_RESOURCE_ID"),
                        ResourceKey = reader.GetString("RESOURCE_KEY"),
                        ResourceValue = reader.GetString("RESOURCE_VALUE"),
                        ResourceType = reader.GetInt32("RESOURCE_TYPE"),
                    };
                    messages.Add(message);
                }
            }

            return messages;
        }

        private List<string> GetTaskPrefix(string taskName, string subtaskName)
        {
            List<string> taskPrefix = new List<string>();
            taskName = this.GetTakName(taskName, subtaskName);

            switch (taskName)
            {
                case "BES Scheduler":
                    taskPrefix.Add("Claims.Scheduler.BesScheduler");
                    break;
                case "1099-MISC And NEC":
                    taskPrefix.Add("Claims.Scheduler.1099Extract");
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");
                    break;
                case "Reserve Balance":
                    taskPrefix.Add("Claims.Scheduler.ReserveBalance");
                    break;
                case "Financial History Processing":
                    taskPrefix.Add("Claims.Scheduler.FinancialHistoryProcessing");
                    break;
                case "MBR-IMPORT":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.MBR");
                    break;
                case "MBR-EXTRACT":
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");

                    break;
                case "PositivePay-IMPORT":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.PositivePay");
                    break;
                case "PositivePay-EXTRACT":
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");
                    break;
                case "Custom Import":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.CustomImport");
                    break;
                case "MMSEA-IMPORT":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.MMSEA");
                    break;
                case "MMSEA-EXTRACT":
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");
                    taskPrefix.Add("Claims.Scheduler.MMSEAExtract");
                    break;
                case "PUS":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.PUS");
                    break;
                case "HR_INTERFACE-IMPORT":
                    taskPrefix.Add("Claims.Scheduler.ImportTool");
                    taskPrefix.Add("Claims.Scheduler.HR_INTERFACE");
                    break;
                case "HR_Interface-EXTRACT":
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");
                    taskPrefix.Add("Claims.Scheduler.HR_Interface");
                    break;
                case "EDI-US-EXTRACT":
                    taskPrefix.Add("Claims.Scheduler.ExtractTool");
                    taskPrefix.Add("Claims.Scheduler.EDI");
                    break;
            }

            return taskPrefix;
        }

        private string GetTaskName(int taskId, ConnectionStrings connectionStrings)
        {
            string taskName = string.Empty;
            string sql = "SELECT NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~TASKID~";
            Dictionary<string, int> parms = new Dictionary<string, int>
                {
                    { "TASKID", taskId },
                };
            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource))
            {
                objConn.Open();
                using (DbReader reader = objConn.ExecuteReader(sql, parms))
                {
                    if (reader.Read())
                    {
                        taskName = reader.GetString("NAME");
                    }
                }
            }

            return taskName;
        }

        private string GetSubTaskNameId(int subtaskId, ConnectionStrings connectionStrings)
        {
            string subtaskName = string.Empty;
            string sql = "SELECT SUB_TASK_NAME_ID FROM TM_SUB_TASK_TYPE WHERE SUB_TASK_ID = ~SUB_TASKID~";
            Dictionary<string, int> parms = new Dictionary<string, int>
                {
                    { "SUB_TASKID", subtaskId },
                };
            using (DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource))
            {
                objConn.Open();
                using (DbReader reader = objConn.ExecuteReader(sql, parms))
                {
                    if (reader.Read())
                    {
                        subtaskName = reader.GetString("SUB_TASK_NAME_ID");
                    }
                }
            }
            return subtaskName;
        }

        private string GetTakName(string taskname, string subtaskNameId)
        {
            return string.IsNullOrEmpty(subtaskNameId) ? taskname : taskname + "-" + subtaskNameId;
        }

        private void InsertDefaultCountry(string[] value, DbWriter dbr, RegionalFormat objRegionalFormat)
        {
            if (value.Length == 0)
            {
                dbr.Tables.Add("SSN_FORMAT");
                dbr.Fields.Add("COUNTRY_ID", "-1");
                dbr.Fields.Add("SSN_FORMATDESC", 0);
                dbr.Fields.Add("SSN_ISNUMERIC", objRegionalFormat.IsNumeric);
                dbr.Fields.Add("MASK_LENGTH", objRegionalFormat.MaskLength);
                dbr.Fields.Add("MASK_DIRECTION", objRegionalFormat.MaskDirection);
                dbr.Execute();
                dbr.Reset(true);
            }
            else
            {
                foreach (string str in value)
                {
                    dbr.Tables.Add("SSN_FORMAT");
                    if (!string.IsNullOrEmpty(str))
                    {
                        dbr.Fields.Add("COUNTRY_ID", "-1");
                        dbr.Fields.Add("SSN_FORMATDESC", str);
                        dbr.Fields.Add("SSN_ISNUMERIC", objRegionalFormat.IsNumeric);
                        dbr.Fields.Add("MASK_LENGTH", objRegionalFormat.MaskLength);
                        dbr.Fields.Add("MASK_DIRECTION", objRegionalFormat.MaskDirection);
                        dbr.Execute();
                        dbr.Reset(true);
                    }
                }
            }

            dbr.Reset(true);
        }

        private void SetRegionalFormat(RegionalFormat objRegionalFormat, ref string ssnCodes, ref Dictionary<int, string> ssnFormatList, UserLogin objUserLogin)
        {
            if (objRegionalFormat.ZipCodeFormatId == 0)
            {
                objRegionalFormat.ZipCodeFormat = string.Empty;
            }

            if (objRegionalFormat.PhoneFormatId == 0)
            {
                objRegionalFormat.PhoneFormat = string.Empty;
            }

            if (objRegionalFormat.SSNFormatCodes.Count > 0)
            {
                objRegionalFormat.SSNFormat = string.Join(",", objRegionalFormat.SSNFormatCodes.Select(codes => codes.Desc));
                ssnCodes = objRegionalFormat.SSNFormat;

                string sSQL = "SELECT SSN_ROWID, SSN_FORMAT_DESC FROM SSN_FORMAT_LIST";
                using (DbReader objDbReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        ssnFormatList.Add(objDbReader.GetInt32("SSN_ROWID"), objDbReader.GetString("SSN_FORMAT_DESC"));
                    }
                }

                objRegionalFormat.SSNFormat = string.Join(",", ssnFormatList.Where(dictValue => objRegionalFormat.SSNFormatId.Any(id => id.ToString() == dictValue.Key.ToString())).Select(x => x.Value).ToArray());
            }
            else
            {
                objRegionalFormat.SSNFormat = "0";
            }

            objRegionalFormat.MaskDirection = objRegionalFormat.MaskDirectionId == 0 ? "L" : "R";
        }

        private void SetRegionalFormatParameters(UserLogin objUserLogin, string sCountryRowId, ref GlobalFormat objGlobalFormat, ref RegionalFormat objRegionalFormat)
        {
            string tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));

            if (tempString == "0")
            {
                tempString = string.Empty;
            }
            else if (objGlobalFormat.ZipCodeList.FirstOrDefault(x => x["label"].ToString() == tempString) != null)
            {
                objRegionalFormat.ZipCodeFormatId = Conversion.ConvertObjToInt(objGlobalFormat.ZipCodeList.FirstOrDefault(x => x["label"].ToString() == tempString)["value"], objUserLogin.ClientId);
            }

            objRegionalFormat.ZipCodeFormat = tempString;

            tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));

            if (tempString == "0")
            {
                tempString = string.Empty;
            }
            else if (objGlobalFormat.PhoneFormatList.FirstOrDefault(x => x["label"].ToString() == tempString) != null)
            {
                objRegionalFormat.PhoneFormatId = Conversion.ConvertObjToInt(objGlobalFormat.PhoneFormatList.FirstOrDefault(x => x["label"].ToString() == tempString)["value"], objUserLogin.ClientId);
            }

            objRegionalFormat.PhoneFormat = tempString;
        }

        private void SetSSNAndMask(string sSql, UserLogin objUserLogin, ref GlobalFormat objGlobalFormat, ref RegionalFormat objRegionalFormat, out int isNumericFlag, out int iMaskLength)
        {
            string sSSNDesc = string.Empty;
            string sMaskDirection = string.Empty;
            isNumericFlag = 0;
            iMaskLength = 0;
            int ssnId = 0;
            Codes ssnCodes;
            List<Codes> lstCodes;
            using (DbReader dbr = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql))
            {
                lstCodes = new List<Codes>();
                while (dbr.Read())
                {
                    if (objGlobalFormat.SSNFormatList.FirstOrDefault(x => x["label"].ToString() == dbr.GetString("SSN_FORMATDESC")) != null)
                    {
                        ssnId = Conversion.ConvertObjToInt(objGlobalFormat.SSNFormatList.FirstOrDefault(x => x["label"].ToString() == dbr.GetString("SSN_FORMATDESC"))["value"], objUserLogin.ClientId);
                    }

                    if (ssnId > 0)
                    {
                        ssnCodes = new Codes
                        {
                            Id = ssnId,
                            Desc = dbr.GetString("SSN_FORMATDESC"),
                        };
                        lstCodes.Add(ssnCodes);
                    }

                    sSSNDesc = string.IsNullOrEmpty(sSSNDesc) ? dbr.GetString("SSN_FORMATDESC") : sSSNDesc + " , " + dbr.GetString("SSN_FORMATDESC");
                    if (ssnId > 0)
                    {
                        objRegionalFormat.SSNFormatId.Add(ssnId);
                    }

                    iMaskLength = dbr.GetInt16("MASK_LENGTH");
                    sMaskDirection = dbr.GetString("MASK_DIRECTION");
                    isNumericFlag = dbr.GetInt16("SSN_ISNUMERIC");
                }
            }

            objRegionalFormat.SSNFormatCodes = lstCodes;
            objRegionalFormat.SSNFormat = (sSSNDesc == "0") ? string.Empty : sSSNDesc;
            string maskDirection = sMaskDirection == "L" ? "Left" : "Right";
            objRegionalFormat.MaskDirection = string.IsNullOrEmpty(sMaskDirection) ? "Left" : maskDirection;
            objRegionalFormat.MaskDirectionId = objRegionalFormat.MaskDirection == "Left" ? 0 : 1;
        }

        private void SetIsNumericField(int isNumericFlag, int iMaskLength, ref RegionalFormat objRegionalFormat)
        {
            if (isNumericFlag == 0)
            {
                objRegionalFormat.IsNumeric = false;
            }
            else
            {
                objRegionalFormat.IsNumeric = true;
            }

            if (objRegionalFormat.IsNumeric)
            {
                objRegionalFormat.IsNumericColumn = "True";
            }
            else
            {
                objRegionalFormat.IsNumericColumn = "False";
            }

            if (iMaskLength == 0)
            {
                iMaskLength = 5;
            }

            objRegionalFormat.MaskLength = iMaskLength;
            objRegionalFormat.MaskLengthColumn = Convert.ToString(objRegionalFormat.MaskLength);
        }
    }
}
