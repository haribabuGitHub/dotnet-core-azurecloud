// <copyright file="LocalizationSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.LocalizationSetup
{
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Utilities.API.Helpers;
    using Utilities.Application;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    /// Localization Setup Helper class.
    /// </summary>
    public class LocalizationSetup : ILocalization
    {
        private readonly static string SearchPageId = "255";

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
                    objMLPage = new Dictionary<string, object>();
                    objMLPage.Add("value", objReader.GetInt32("PAGE_ID"));
                    objMLPage.Add("label", objReader.GetString("PAGE_NAME"));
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
        /// <param name="logger">Logger instance.</param>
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
            string menuResource = string.Empty;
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

            menuResource = localizationHelper.GetFormattedMenuXML(menuXmlQuery, connectionStringKeys.ViewDataSource, baseLangCode, langId.ToString());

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
        /// <param name="logger">Logger instance.</param>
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
        /// <param name="logger">Logger instance.</param>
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
        /// <param name="logger">Logger instance.</param>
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
            string sCountryRowId = string.Empty;
            int iDefaultCountry = 0;
            List<RegionalFormat> lstRegionalFormat = new List<RegionalFormat>();
            RegionalFormat objRegionalFormat;
            string tempString = string.Empty;
            
            GlobalFormat objGlobalFormat;

            objGlobalFormat = this.GetGlobalFormatsList(objUserLogin, configKeys, authToken);

            iDefaultCountry = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'DEFAULT_COUNTRY'"), objUserLogin.ClientId);
            string sSQL = "SELECT CODE_ID,SHORT_CODE,CODE_DESC FROM CODES_TEXT WHERE CODE_ID IN (SELECT CODE_ID FROM CODES WHERE TABLE_ID=(SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='COUNTRY') AND DELETED_FLAG='0')";
            using (DbReader objRead = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (objRead.Read())
                {
                    objRegionalFormat = new RegionalFormat();
                    objRegionalFormat.RowId = objRead.GetInt("CODE_ID");
                    sCountryRowId = objRegionalFormat.RowId.ToString();
                    objRegionalFormat.CountryName = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")) + " " + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC"));

                    this.SetRegionalFormatParameters(objUserLogin, sCountryRowId, ref objGlobalFormat, ref objRegionalFormat);

                    string sSql = string.Format("SELECT SSN_FORMATDESC, SSN_ISNUMERIC, MASK_LENGTH, MASK_DIRECTION FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", sCountryRowId);
                    int iMaskLength = 0;
                    int isNumericFlag = 0;
                    this.SetSSNAndMask(sSql, objUserLogin, ref objGlobalFormat, ref objRegionalFormat, out isNumericFlag, out iMaskLength);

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
            string[] value = { };
            string[] sDataSeparator = { "," };
            Dictionary<int, string> ssnFormatList = new Dictionary<int, string>();
            DbWriter dbr = DbFactory.GetDbWriter(objUserLogin.objRiskmasterDatabase.ConnectionString);
            string ssnCodes = string.Empty;
            SetRegionalFormat(objRegionalFormat, ref ssnCodes, ref ssnFormatList, objUserLogin);

            DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, string.Format("DELETE FROM SSN_FORMAT WHERE COUNTRY_ID='{0}'", objRegionalFormat.RowId));
            dbr = DbFactory.GetDbWriter(objUserLogin.objRiskmasterDatabase.ConnectionString);
            if (objRegionalFormat.DefaultCountry)
            {
                DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, "DELETE FROM SSN_FORMAT WHERE COUNTRY_ID=-1");
                dbr = DbFactory.GetDbWriter(objUserLogin.objRiskmasterDatabase.ConnectionString);
            }

            value = ssnCodes.Split(sDataSeparator, StringSplitOptions.RemoveEmptyEntries);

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
                InsertCountry(value, dbr, objRegionalFormat);
            }
        }

        private void InsertCountry(string[] value, DbWriter dbr, RegionalFormat objRegionalFormat)
        {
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
        /// <param name="authToken">Authorization Token</param>
        /// <returns>Saves Localization Resources.</returns>
        public ResourceOption SaveLocalResource(int resourceItemId, int resourceTypeId, ResourceOption objResourceItem, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken)
        {
            ResourceHelper objResourceHelper = new ResourceHelper();
            XmlDocument objDoc = new XmlDocument();
            string baseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];
            UtilitiesHelper utilitiesHelper = null;
            switch (resourceTypeId)
            {
                case 5: //// Search Field
                case 6: //// Search Group
                case 7: //// Search Category
                case 8: ///// Admin tracking table
                    objResourceItem.PageId = SearchPageId;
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
                    new UtilitiesHelper().ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "riskmasterapi/menuconfiguration/configurations/MDIChildScreen");
                    break;
                default:
                    string key;
                    utilitiesHelper = new UtilitiesHelper();
                    if (resourceItemId == 0 || resourceItemId == 2 || resourceItemId == 12) //// Global Resource or UX MDI menu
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
                            utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "riskmasterapi/resources/pages/" + objResourceItem.PageId);
                        }
                    }

                    utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "riskmasterapi/globalresources/" + objResourceItem.ResourceKey);
                    utilitiesHelper.ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "riskmasterapi/menuconfiguration/configurations/MDIMenu");
                    break;
            }

            return objResourceItem;
        }

        private void SetRegionalFormatParameters(UserLogin objUserLogin, string sCountryRowId, ref GlobalFormat objGlobalFormat, ref RegionalFormat objRegionalFormat)
        {
            string tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT ZIPCODE_FORMATDESC FROM ZIPCODE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));

            if (tempString == "0")
            {
                tempString = string.Empty;
            }
            else if (!object.ReferenceEquals(objGlobalFormat.ZipCodeList.FirstOrDefault(x => x["label"].ToString() == tempString), null))
            {
                objRegionalFormat.ZipCodeFormatId = Conversion.ConvertObjToInt(objGlobalFormat.ZipCodeList.FirstOrDefault(x => x["label"].ToString() == tempString)["value"], objUserLogin.ClientId);
            }

            objRegionalFormat.ZipCodeFormat = tempString;

            tempString = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT PHONE_FORMATDESC FROM PHONE_FORMAT WHERE COUNTRY_ID=" + sCountryRowId));

            if (tempString == "0")
            {
                tempString = string.Empty;
            }
            else if (!object.ReferenceEquals(objGlobalFormat.PhoneFormatList.FirstOrDefault(x => x["label"].ToString() == tempString), null))
            {
                objRegionalFormat.PhoneFormatId = Conversion.ConvertObjToInt(objGlobalFormat.PhoneFormatList.FirstOrDefault(x => x["label"].ToString() == tempString)["value"], objUserLogin.ClientId);
            }

            objRegionalFormat.PhoneFormat = tempString;
        }

        private void SetSSNAndMask(string sSql,UserLogin objUserLogin, ref GlobalFormat objGlobalFormat, ref RegionalFormat objRegionalFormat, out int isNumericFlag, out int iMaskLength)
        {
            string sSSNDesc = string.Empty;
            string sMaskDirection = string.Empty;
            isNumericFlag = 0;
            iMaskLength = 0;
            int ssnId = 0;
            List<Codes> lstCodes = new List<Codes>();
            Codes ssnCodes;
            using (DbReader dbr = DbFactory.ExecuteReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql))
            {
                lstCodes = new List<Codes>();
                while (dbr.Read())
                {
                    if (!object.ReferenceEquals(objGlobalFormat.SSNFormatList.FirstOrDefault(x => x["label"].ToString() == dbr.GetString("SSN_FORMATDESC")), null))
                    {
                        ssnId = Conversion.ConvertObjToInt(objGlobalFormat.SSNFormatList.FirstOrDefault(x => x["label"].ToString() == dbr.GetString("SSN_FORMATDESC"))["value"], objUserLogin.ClientId);
                    }

                    if (ssnId > 0)
                    {
                        ssnCodes = new Codes();
                        ssnCodes.Id = ssnId;
                        ssnCodes.Desc = dbr.GetString("SSN_FORMATDESC");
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
            objRegionalFormat.MaskDirection = string.IsNullOrEmpty(sMaskDirection) ? objRegionalFormat.MaskDirection = "Left" : sMaskDirection == "L" ? "Left" : "Right";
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
