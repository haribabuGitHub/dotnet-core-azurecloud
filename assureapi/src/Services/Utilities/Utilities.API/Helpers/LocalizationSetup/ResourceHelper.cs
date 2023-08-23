// <copyright file="ResourceHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.LocalizationSetup
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    /// Localization Resource Helper Class.
    /// </summary>
    internal class ResourceHelper
    {
        /// <summary>
        /// Get XML Page Resource Information.
        /// </summary>
        /// <param name="pageId">Page Id.</param>
        /// <param name="objUserLogin">User Login.</param>
        /// <param name="isFDMPage">FDM screen flag.</param>
        /// <param name="baseLangCode">Base Language Code.</param>
        /// <param name="langCode">User Language Code.</param>
        /// <param name="connectionStringKeys">ConnectionString Keys.</param>
        /// <param name="configKeys">Config keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Page specific Resource Type List.</returns>
        internal List<IDictionary<string, object>> GetPageResourceInfo(string pageId, UserLogin objUserLogin, bool isFDMPage, string baseLangCode, string langCode, ConnectionStrings connectionStringKeys, IConfiguration configKeys, string authToken)
        {
            StringBuilder sbSql = new StringBuilder();
            DbReader objReader;
            IDictionary<string, object> objUserMessage;
            List<IDictionary<string, object>> lstMLMessage = new List<IDictionary<string, object>>();

            langCode = this.SetLanguageCode(langCode, baseLangCode);
            if (isFDMPage)
            {
                GetResourceFDML(pageId, objUserLogin, baseLangCode, langCode, connectionStringKeys, configKeys, authToken, ref lstMLMessage);
            }
            else
            {
                sbSql = sbSql.Append(string.Format("SELECT LOCAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM LOCAL_RESOURCE WHERE PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", pageId, langCode));
                using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objUserMessage = new Dictionary<string, object>
                        {
                            { "resourceKey", objReader.GetString("RESOURCE_KEY") },
                            { "resourceValue", objReader.GetString("RESOURCE_VALUE") },
                            { "resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID") },
                            { "resourceType", objReader.GetInt32("RESOURCE_TYPE") },
                            { "pageId", pageId },
                        };
                        lstMLMessage.Add(objUserMessage);
                    }
                }

                if (lstMLMessage.Count == 0)
                {
                    sbSql = sbSql.Remove(0, sbSql.Length);
                    sbSql = sbSql.Append(string.Format("SELECT LOCAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM LOCAL_RESOURCE WHERE PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", pageId, baseLangCode));
                    using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                    {
                        while (objReader.Read())
                        {
                            objUserMessage = new Dictionary<string, object>();
                            objUserMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                            objUserMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                            objUserMessage.Add("resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID"));
                            objUserMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                            objUserMessage.Add("pageId", pageId);
                            lstMLMessage.Add(objUserMessage);
                        }
                    }
                }

                string sSQL = string.Format("SELECT COUNT(RESOURCE_KEY) FROM LOCAL_RESOURCE WHERE PAGE_ID={0} AND LANGUAGE_ID={1}", pageId, baseLangCode);
                int iCount = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, sSQL));
                if (lstMLMessage.Count != iCount)
                {
                    sbSql.Clear();
                    sbSql = sbSql.Append(string.Format("SELECT LOCAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM LOCAL_RESOURCE WHERE PAGE_ID={0} AND LANGUAGE_ID={1} AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM LOCAL_RESOURCE WHERE PAGE_ID={0} AND LANGUAGE_ID={2}) ORDER BY RESOURCE_TYPE", pageId, baseLangCode, langCode));

                    using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                    {
                        while (objReader.Read())
                        {
                            objUserMessage = new Dictionary<string, object>();
                            objUserMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                            objUserMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                            objUserMessage.Add("resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID"));
                            objUserMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                            objUserMessage.Add("pageId", pageId);
                            lstMLMessage.Add(objUserMessage);
                        }
                    }
                }
            }

            return lstMLMessage;
        }

        /// <summary>
        /// Gets UXMDI menu resource items.
        /// </summary>
        /// <param name="searchMenuNode">Parent menu node.</param>
        /// <param name="resourceType">Resource Type.</param>
        /// <param name="selectedLangCode">Selected Language Code.</param>
        /// <param name="baseLangCode">Base Language Code.</param>
        /// <param name="configKeys">App setting keys.</param>
        /// <param name="connectionStringKeys">Connection String Keys.</param>
        /// <returns>UXMDI menu resource items.</returns>
        internal List<IDictionary<string, object>> GetUXMdiRootKeys(string searchMenuNode, int resourceType, string selectedLangCode, string baseLangCode, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            StringBuilder sbSql = new StringBuilder();
            DbReader objReader = null;
            string rootnodeValue = null;
            XmlNodeList rootnodes;
            XmlNode rootnodeschild;
            IDictionary<string, object> objMDINode;
            List<IDictionary<string, object>> lstMDINode = new List<IDictionary<string, object>>();

            RMConfigurator objRMConfigurator = new RMConfigurator(configKeys);
            XmlDocument mdiMenu = new XmlDocument();
            mdiMenu.Load(objRMConfigurator.AppFilesPath + "//Mdi//UXMDIMenu.xml");
            XmlNode objElement = mdiMenu;
            if (string.IsNullOrEmpty(searchMenuNode))
            {
                rootnodes = objElement.SelectNodes("MDIMenu/item[@root='true']");
                List<string> lstParentNode = new List<string>();
                foreach (XmlNode parentNode in rootnodes)
                {
                    AddNodeToList(parentNode, ref lstParentNode);
                }

                rootnodeValue = string.Join(", ", from l in lstParentNode select string.Format("'{0}'", l));
            }
            else
            {
                rootnodeschild = objElement.SelectSingleNode("MDIMenu/item[@root='true'][@sysName='" + searchMenuNode + "']");
                List<string> lstChildNode = new List<string>();
                foreach (XmlNode childNode in rootnodeschild)
                {
                    AddNodeToList(childNode, ref lstChildNode);
                }

                rootnodeValue = string.Join(", ", from l in lstChildNode select string.Format("'{0}'", l));
            }

            sbSql = sbSql.AppendFormat("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE RESOURCE_TYPE=12 AND LANGUAGE_ID={0} ", selectedLangCode);
            if (!string.IsNullOrEmpty(rootnodeValue))
            {
                sbSql = sbSql.AppendFormat(" AND RESOURCE_KEY IN ({0})", rootnodeValue);
            }

            sbSql.Append(" ORDER BY RESOURCE_TYPE");
            using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
            {
                while (objReader.Read())
                {
                    objMDINode = new Dictionary<string, object>();
                    objMDINode.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                    objMDINode.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                    objMDINode.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                    objMDINode.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                    lstMDINode.Add(objMDINode);
                }
            }

            if (lstMDINode.Count == 0)
            {
                sbSql.Clear();
                sbSql = sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE RESOURCE_TYPE=12 AND LANGUAGE_ID={0} ", baseLangCode));
                this.AppendRootNode(sbSql, rootnodeValue);
                sbSql.Append(" ORDER BY RESOURCE_TYPE");

                using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objMDINode = new Dictionary<string, object>();
                        objMDINode.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                        objMDINode.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                        objMDINode.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                        objMDINode.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                        lstMDINode.Add(objMDINode);
                    }
                }
            }

            sbSql.Clear();
            sbSql = sbSql.Append(string.Format("SELECT COUNT(RESOURCE_KEY) FROM GLOBAL_RESOURCE WHERE RESOURCE_TYPE=12 AND LANGUAGE_ID={0}", baseLangCode));
            this.AppendRootNode(sbSql, rootnodeValue);
            int iCount = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, sbSql.ToString()));
            this.MDINodeCountDiff(iCount, rootnodeValue, sbSql, resourceType, baseLangCode, selectedLangCode, connectionStringKeys, ref lstMDINode);

            return lstMDINode;
        }

        /// <summary>
        /// Get Search Resource Information.
        /// </summary>
        /// <param name="searchType">SearchType.</param>
        /// <param name="categoryId">Search categoryId.</param>
        /// <param name="tableId">Table Id.</param>
        /// <param name="displayCategory">Display Category.</param>
        /// <param name="connectionString">Connection String.</param>
        /// <returns>Search Resource List.</returns>
        internal List<IDictionary<string, object>> GetSearchResourceInfo(int searchType, int categoryId, int tableId, string displayCategory, string connectionString)
        {
            StringBuilder sbSql = new StringBuilder();
            IDictionary<string, object> objSearchMessage;
            List<IDictionary<string, object>> lstSearchMessage = new List<IDictionary<string, object>>();
            eDatabaseType dbType = DbFactory.GetDatabaseType(connectionString);
            switch (searchType)
            {
                case 5:
                    if (dbType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        SearchType5OracleQuery(categoryId, tableId, sbSql, displayCategory);
                    }
                    else
                    {
                        SearchType5Query(categoryId, tableId, sbSql, displayCategory);
                    }

                    break;
                case 6:
                    if (dbType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        SearchType6OracleQuery(categoryId, tableId, sbSql, displayCategory);
                    }
                    else
                    {
                        SearchType6Query(categoryId, tableId, sbSql, displayCategory);
                    }

                    break;
                case 7:
                    AppendSearchCatQuery(dbType, sbSql);
                    break;
                case 8:
                    AppendGlossaryQuery(dbType, sbSql);
                    break;
            }

            if (sbSql.Length > 0)
            {
                using (DbReader objReader = DbFactory.GetDbReader(connectionString, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objSearchMessage = new Dictionary<string, object>();
                        objSearchMessage.Add("resKey", objReader.GetInt32("SEARCH_VALUE"));
                        objSearchMessage.Add("resourceValue", objReader.GetString("SEARCH_TEXT"));
                        objSearchMessage.Add("resourceKey", Regex.Replace(objReader.GetString("RESOURCE_KEY"), "[^a-zA-Z0-9]+", " "));
                        lstSearchMessage.Add(objSearchMessage);
                    }
                }
            }

            return lstSearchMessage;
        }

        /// <summary>
        /// Gets Global Resource Items.
        /// </summary>
        /// <param name="resourceType">Resource Type.</param>
        /// <param name="baseLangCode">Base Language Code.</param>
        /// <param name="selectedLangCode">Selected  Language Code..</param>
        /// <param name="connectionStringKeys">Connection String Keys.</param>
        /// <returns>Global Resource Items.</returns>
        internal List<IDictionary<string, object>> GetGlobalResourceInfo(string resourceType, string baseLangCode, string selectedLangCode, ConnectionStrings connectionStringKeys)
        {
            StringBuilder sbSql = new StringBuilder();
            DbReader objReader;
            IDictionary<string, object> objUserMessage;
            List<IDictionary<string, object>> lstMLMessage = new List<IDictionary<string, object>>();

            sbSql = sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_TYPE={1} ", selectedLangCode, resourceType));

            using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
            {
                while (objReader.Read())
                {
                    objUserMessage = new Dictionary<string, object>();
                    objUserMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                    objUserMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                    objUserMessage.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                    objUserMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                    lstMLMessage.Add(objUserMessage);
                }
            }

            if (lstMLMessage.Count == 0)
            {
                sbSql.Clear();
                sbSql = sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_TYPE={1}", baseLangCode, resourceType));

                using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objUserMessage = new Dictionary<string, object>();
                        objUserMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                        objUserMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                        objUserMessage.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                        objUserMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                        lstMLMessage.Add(objUserMessage);
                    }
                }
            }

            string sSQL = string.Format("SELECT COUNT(RESOURCE_KEY) FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_TYPE={1}", baseLangCode, resourceType);
            int iCount = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, sSQL));
            if (lstMLMessage.Count != iCount)
            {
                sbSql.Clear();
                sbSql = sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_TYPE={2} AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={1} AND RESOURCE_TYPE={2}) ", baseLangCode, selectedLangCode, resourceType));
                using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objUserMessage = new Dictionary<string, object>();
                        objUserMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                        objUserMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                        objUserMessage.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                        objUserMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                        lstMLMessage.Add(objUserMessage);
                    }
                }
            }

            return lstMLMessage;
        }

        /// <summary>
        /// Save Resource Item.
        /// </summary>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="baseLangCode">Base Language code.</param>
        /// <param name="viewConStr">view connection string.</param>
        /// <param name="userName">User Name.</param>
        /// <param name="clientId">Client Id.</param>
        internal void SaveResources(ResourceOption objResourceItem, string baseLangCode, string viewConStr, string userName, int clientId)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            switch (objResourceItem.ResourceKey)
            {
                case "MDIMenuXML":
                    this.MDImenuXml(objResourceItem, baseLangCode, viewConStr, clientId);
                    break;
                case "CHILDSCREENXML":
                    this.ChildScreenXML(objResourceItem, baseLangCode, viewConStr, clientId);
                    break;
                case "UX_CHILDSCREEN_XML":
                    this.UXChildScreen(objResourceItem, baseLangCode, viewConStr, clientId);
                    break;
                default:
                    this.GlobalMessages(objResourceItem, viewConStr, userName, clientId);
                    break;
            }
        }

        /// <summary>
        /// Save Resource Item.
        /// </summary>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="viewConStr">view connection string.</param>
        /// <param name="clientId">Client Id.</param>
        internal void SaveTasks(ResourceOption objResourceItem, string viewConStr, int clientId)
        {
            this.TaskXml(objResourceItem, viewConStr, clientId);
        }

        private void MDImenuXml(ResourceOption objResourceItem, string baseLangCode, string viewConStr, int clientId)
        {
            int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, "SELECT COUNT(1) FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId), clientId);
            if (count > 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Where.Add(string.Format("LANGUAGE_CODE={0}", objResourceItem.LanguageId));
                dbWriter.Fields.Add("MDIMENU_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Fields.Add("MDIMENU_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("LANGUAGE_CODE", objResourceItem.LanguageId);
                dbWriter.Fields.Add("CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
        }

        private void ChildScreenXML(ResourceOption objResourceItem, string baseLangCode, string viewConStr, int clientId)
        {
            int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, "SELECT COUNT(1) FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId), clientId);
            if (count > 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Where.Add(string.Format("LANGUAGE_CODE={0}", objResourceItem.LanguageId));
                dbWriter.Fields.Add("MDIMENU_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT MDIMENU_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("CHILDSCREEN_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Fields.Add("MDIMENU_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT MDIMENU_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("LANGUAGE_CODE", objResourceItem.LanguageId);
                dbWriter.Fields.Add("CHILDSCREEN_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT UX_CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
        }

        private void UXChildScreen(ResourceOption objResourceItem, string baseLangCode, string viewConStr, int clientId)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, "SELECT COUNT(1) FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId), clientId);
            if (count > 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Where.Add(string.Format("LANGUAGE_CODE={0}", objResourceItem.LanguageId));
                dbWriter.Fields.Add("MDIMENU_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT MDIMENU_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + objResourceItem.LanguageId));
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("MDI_MENU");
                dbWriter.Fields.Add("MDIMENU_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT MDIMENU_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("LANGUAGE_CODE", objResourceItem.LanguageId);
                dbWriter.Fields.Add("CHILDSCREEN_XML", DbFactory.ExecuteScalar(viewConStr, "SELECT CHILDSCREEN_XML FROM MDI_MENU WHERE LANGUAGE_CODE=" + int.Parse(baseLangCode)));
                dbWriter.Fields.Add("UX_CHILDSCREEN_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
        }

        private void TaskXml(ResourceOption objResourceItem, string viewConStr, int clientId)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "LANGCODE", objResourceItem.LanguageId },
                { "TASKXML", objResourceItem.ResourceKey },
            };

            int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, "SELECT COUNT(1) FROM SCHEDULER_TASK_VIEWS WHERE LANGUAGE_CODE = ~LANGCODE~ AND TASK_NAME = ~TASKXML~", sqlParameters), clientId);
            if (count > 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("SCHEDULER_TASK_VIEWS");
                dbWriter.Where.Add(string.Format("LANGUAGE_CODE={0} AND", objResourceItem.LanguageId));
                dbWriter.Where.Add(string.Format("TASK_NAME='{0}'", objResourceItem.ResourceKey));
                dbWriter.Fields.Add("TASK_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("LAST_UPDATED", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("SCHEDULER_TASK_VIEWS");
                dbWriter.Fields.Add("LANGUAGE_CODE", objResourceItem.LanguageId);
                dbWriter.Fields.Add("TASK_XML", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("TASK_NAME", objResourceItem.ResourceKey);
                dbWriter.Fields.Add("LAST_UPDATED", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Execute();
            }
        }

        private void GlobalMessages(ResourceOption objResourceItem, string viewConStr, string userName, int clientId)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            string sql;
            int count;
            if (objResourceItem.PageId == "GlobalMessages")
            {
                this.SaveGlobalMessages(objResourceItem, viewConStr, userName, clientId);
            }
            else
            {
                // RMA-105460, If we already have resource id, then we need not to add resource key in the where clause. Resource Key is null when FDM page's controls are rendered on localization screen
                // specially for controls like tooltips.
                sql = "SELECT COUNT(LOCAL_RESOURCE_ID) FROM LOCAL_RESOURCE WHERE LOCAL_RESOURCE_ID=~Resource_Id~ AND LANGUAGE_ID=~Language_Code~ AND PAGE_ID=~Page_Id~";
                sqlParameters.Add("Resource_Id", objResourceItem.ResourceId);
                sqlParameters.Add("Language_Code", objResourceItem.LanguageId);
                sqlParameters.Add("Page_Id", objResourceItem.PageId);
                count = Convert.ToInt32(DbFactory.ExecuteScalar(viewConStr, sql, sqlParameters));
                sqlParameters.Clear();
                if (count == 0)
                {
                    DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                    eDatabaseType dbType = DbFactory.GetDatabaseType(viewConStr);
                    dbWriter.Tables.Add("LOCAL_RESOURCE");
                    if (dbType == eDatabaseType.DBMS_IS_ORACLE)
                    {
                        dbWriter.Fields.Add("LOCAL_RESOURCE_ID", DbFactory.ExecuteScalar(viewConStr, "SELECT SEQ_LOCAL_RESOURCE_ID.NEXTVAL FROM DUAL"));
                    }

                    dbWriter.Fields.Add("PAGE_ID", objResourceItem.PageId);
                    dbWriter.Fields.Add("DATA_SOURCE_ID", 0);
                    dbWriter.Fields.Add("LANGUAGE_ID", objResourceItem.LanguageId);
                    dbWriter.Fields.Add("RESOURCE_KEY", objResourceItem.ResourceKey);
                    dbWriter.Fields.Add("RESOURCE_TYPE", objResourceItem.ResourceType);
                    dbWriter.Fields.Add("RESOURCE_VALUE", objResourceItem.ResourceValue);
                    dbWriter.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDateTime(DateTime.Now));
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                    dbWriter.Fields.Add("ADDED_BY_USER", userName);
                    this.AddSectionDetails(ref sqlParameters, ref objResourceItem, viewConStr, dbWriter);
                    dbWriter.Execute();

                    sql = "SELECT LOCAL_RESOURCE_ID FROM LOCAL_RESOURCE WHERE RESOURCE_KEY=~Resource_Key~ AND LANGUAGE_ID=~Language_Code~  AND PAGE_ID=~Page_Id~";
                    sqlParameters.Add("Resource_Key", objResourceItem.ResourceKey);
                    sqlParameters.Add("Language_Code", objResourceItem.LanguageId);
                    sqlParameters.Add("Page_Id", objResourceItem.PageId);
                    objResourceItem.ResourceId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, sql, sqlParameters), clientId);
                }
                else
                {
                    DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                    dbWriter.Tables.Add("LOCAL_RESOURCE");
                    dbWriter.Where.Add(string.Format("LOCAL_RESOURCE_ID={0}", objResourceItem.ResourceId));
                    dbWriter.Where.Add(string.Format("AND PAGE_ID={0}", objResourceItem.PageId));
                    dbWriter.Where.Add(string.Format("AND LANGUAGE_ID={0}", objResourceItem.LanguageId));
                    dbWriter.Fields.Add("RESOURCE_VALUE", objResourceItem.ResourceValue);
                    dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                    dbWriter.Fields.Add("ADDED_BY_USER", userName);
                    this.AddSectionDetails(ref sqlParameters, ref objResourceItem, viewConStr, dbWriter);
                    dbWriter.Execute();
                }
            }
        }

        private void AddSectionDetails(ref Dictionary<string,object> sqlParameters, ref ResourceOption objResourceItem, string viewConStr, DbWriter dbWriter)
        {
            string section = string.Empty;
            string keyWord = string.Empty;
            string subSection = string.Empty;
            string sql = "SELECT SECTION_NAME, KEYWORDS, SUBSECTION_NAME  FROM LOCAL_RESOURCE WHERE RESOURCE_KEY=~RESOURCE_KEY~ AND LANGUAGE_ID=1033 AND PAGE_ID=~PAGE_ID~";
            sqlParameters.Add("RESOURCE_KEY", objResourceItem.ResourceKey);
            sqlParameters.Add("PAGE_ID", objResourceItem.PageId);
            using (DbReader reader = DbFactory.ExecuteReader(viewConStr, sql, sqlParameters))
            {
                if (reader.Read())
                {
                    section = reader.GetString("SECTION_NAME");
                    keyWord = reader.GetString("KEYWORDS");
                    subSection = reader.GetString("SUBSECTION_NAME");

                    dbWriter.Fields.Add("SECTION_NAME", section);
                    dbWriter.Fields.Add("KEYWORDS", keyWord);
                    dbWriter.Fields.Add("SUBSECTION_NAME", subSection);
                }
            }
            sqlParameters.Clear();
        }

        private void SaveGlobalMessages(ResourceOption objResourceItem, string viewConStr, string userName, int clientId)
        {
            string sql = "SELECT COUNT(GLOBAL_RESOURCE_ID) FROM GLOBAL_RESOURCE WHERE GLOBAL_RESOURCE_ID=~ResourceId~ AND RESOURCE_KEY=~ResourceKey~";
            Dictionary<string, object> parameters = new Dictionary<string, object>
                {
                    { "ResourceId", objResourceItem.ResourceId },
                    { "ResourceKey", objResourceItem.ResourceKey },
                };

            int count = Convert.ToInt32(DbFactory.ExecuteScalar(viewConStr, sql, parameters));

            if (count.Equals(default))
            {
                return;
            }

            sql = "SELECT COUNT(GLOBAL_RESOURCE_ID) FROM GLOBAL_RESOURCE WHERE GLOBAL_RESOURCE_ID=~ResourceId~ AND RESOURCE_KEY=~ResourceKey~ AND LANGUAGE_ID=~LanguageId~";
            parameters.Add("LanguageId", objResourceItem.LanguageId);

            count = Convert.ToInt32(DbFactory.ExecuteScalar(viewConStr, sql, parameters));

            if (count != 0)
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                dbWriter.Tables.Add("GLOBAL_RESOURCE");
                dbWriter.Where.Add(string.Format("GLOBAL_RESOURCE_ID={0}", objResourceItem.ResourceId));
                dbWriter.Where.Add(string.Format("AND RESOURCE_KEY='{0}'", objResourceItem.ResourceKey));
                dbWriter.Where.Add(string.Format("AND LANGUAGE_ID={0}", objResourceItem.LanguageId));
                dbWriter.Fields.Add("RESOURCE_VALUE", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Fields.Add("ADDED_BY_USER", userName);
                dbWriter.Execute();
            }
            else
            {
                DbWriter dbWriter = DbFactory.GetDbWriter(viewConStr);
                eDatabaseType dbType = DbFactory.GetDatabaseType(viewConStr);
                dbWriter.Tables.Add("GLOBAL_RESOURCE");
                if (dbType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    dbWriter.Fields.Add("GLOBAL_RESOURCE_ID", DbFactory.ExecuteScalar(viewConStr, "SELECT SEQ_GLOBAL_RESOURCE_ID.NEXTVAL FROM DUAL"));
                }

                dbWriter.Fields.Add("DATA_SOURCE_ID", 0);
                dbWriter.Fields.Add("LANGUAGE_ID", objResourceItem.LanguageId);
                dbWriter.Fields.Add("RESOURCE_KEY", objResourceItem.ResourceKey);
                dbWriter.Fields.Add("RESOURCE_TYPE", objResourceItem.ResourceType);
                dbWriter.Fields.Add("RESOURCE_VALUE", objResourceItem.ResourceValue);
                dbWriter.Fields.Add("DTTM_RCD_ADDED", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                dbWriter.Fields.Add("ADDED_BY_USER", userName);
                dbWriter.Execute();

                sql = string.Format("SELECT GLOBAL_RESOURCE_ID FROM GLOBAL_RESOURCE WHERE RESOURCE_KEY='{0}' AND LANGUAGE_ID={1}", objResourceItem.ResourceKey, objResourceItem.LanguageId);
                objResourceItem.ResourceId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(viewConStr, sql), clientId);
            }
        }

        private void AddResourceValue(List<IDictionary<string, object>> lstMessage, string p_PageId, string p_LangCode, string viewConStr)
        {
            IDictionary<string, object> objMessage;
            string sKeyName = "'lblReserveAmount','lblFinancialSummary','lblShowMaximize','lblMinimize','lblIncurredAmount','lblPrintTotal','lblPaidTotal','lblAllocatedTotal','lblCollectionAmount','lblBalanceAmount','lblName','lblAmount','lblClaimNumber'";
            string sbSql = string.Format("SELECT LOCAL_RESOURCE_ID,RESOURCE_VALUE,RESOURCE_TYPE,RESOURCE_KEY FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} AND RESOURCE_KEY IN ({2})", p_PageId, p_LangCode, sKeyName);
            using (DbReader objReader = DbFactory.GetDbReader(viewConStr, sbSql))
            {
                while (objReader.Read())
                {
                    objMessage = new Dictionary<string, object>();
                    objMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                    objMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                    objMessage.Add("resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID"));
                    objMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                    objMessage.Add("pageId", p_PageId);
                    lstMessage.Add(objMessage);
                }
            }
        }

        /// <summary>
        /// Inserts Message Items to the MessageList after formatting the element values.
        /// </summary>
        /// <param name="sourceElement">Element to be copied.</param>
        /// <param name="lstMessage">List in which the element needs to be copied.</param>
        /// <param name="p_PageId">Page Id.</param>
        /// <param name="p_LangCode">User Language Code.</param>
        /// <param name="baseLangCode">Base Language Code.</param>
        /// <param name="viewConStr">View Connection STring.</param>
        /// <remarks>
        /// 1. MESSAGE, TEXTLABEL and PHONE type is handled in default case
        /// 2. SPACE type is removed - codewise there is no message items being addedd to MessageList.
        /// 3. ADMINTRACKING type is removed because its xml is restructured in UxViewXml and this case is obsolete - string.Compare(sourceElement.GetAttribute("mandatory"), "true", true) == 0 - this condition will never be true, also none of the FDM xml has 'mandatory' attribute.
        /// </remarks>
        private void WriteFieldOption(XmlElement sourceElement, List<IDictionary<string, object>> lstMessage, string p_PageId, string p_LangCode, string baseLangCode, string viewConStr)
        {
            string sName = this.GetName(sourceElement.Name.ToLower(), sourceElement);
            switch (sName)
            {
                case "control":
                    switch (sourceElement.GetAttribute("type"))
                    {
                        case "controlgroup":
                            foreach (XmlElement objCtl in sourceElement.SelectNodes("//control[@name='" + sourceElement.GetAttribute("name") + "']//control"))
                            {
                                this.GetResourceTypeValueButtonOrSpace(objCtl, lstMessage, p_PageId, p_LangCode, viewConStr);
                            }
                            break;
                        case "buttonscript":
                        case "button":
                            this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 4);
                            break;
                        case "imagebutton":
                            this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 2);
                            break;
                        default:
                            this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 0);
                            if (sourceElement.GetAttribute("type").Equals("combobox", StringComparison.InvariantCultureIgnoreCase))
                            {
                                StringBuilder sbSqlCb = new StringBuilder();
                                IDictionary<string, object> objMessage;
                                string sKeyNameCb = sourceElement.GetAttribute("name");
                                // rkotak : if we dont put : in resource key for combobox values, the label of the drop down and the dropdown values, both are displayed
                                // in the resource messages. so is dropdown label has localization for label as well as dropdown values, two same resources are displayed
                                sbSqlCb.Append("SELECT CASE WHEN LR2.LOCAL_RESOURCE_ID IS NOT NULL THEN LR2.LOCAL_RESOURCE_ID ELSE LR1.LOCAL_RESOURCE_ID END AS LOCAL_RESOURCE_ID,CASE WHEN LR2.RESOURCE_KEY IS NOT NULL THEN LR2.RESOURCE_KEY ELSE LR1.RESOURCE_KEY END AS RESOURCE_KEY, CASE WHEN LR2.RESOURCE_VALUE IS NOT NULL THEN LR2.RESOURCE_VALUE ELSE LR1.RESOURCE_VALUE END AS RESOURCE_VALUE");
                                sbSqlCb.Append(" FROM LOCAL_RESOURCE LR1 LEFT OUTER JOIN LOCAL_RESOURCE LR2 ON LR1.PAGE_ID = LR2.PAGE_ID AND LR1.RESOURCE_KEY = LR2.RESOURCE_KEY");
                                sbSqlCb.AppendFormat(" AND LR2.LANGUAGE_ID={0} WHERE LR1.PAGE_ID = {1} AND LR1.LANGUAGE_ID={2} AND LR1.RESOURCE_KEY like '%{3}:%'", p_LangCode, p_PageId, baseLangCode, sKeyNameCb);
                                using (DbReader objReader = DbFactory.GetDbReader(viewConStr, sbSqlCb.ToString()))
                                {
                                    while (objReader.Read())
                                    {
                                        objMessage = new Dictionary<string, object>();
                                        objMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));

                                        // RMA-105461. Resource Key should come from databse in case of combobox as it is generally in format controlname: combobox option
                                        objMessage.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                                        objMessage.Add("resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID"));
                                        objMessage.Add("resourceType", 13);
                                        objMessage.Add("pageId", p_PageId);
                                        lstMessage.Add(objMessage);
                                    }
                                }
                            }

                            break;
                    }

                    break;
                case "group":
                    this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 0);
                    break;
                case "button":
                case "buttonscript":
                    switch (sourceElement.ParentNode.Name)
                    {
                        case "toolbar":
                            this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 2);
                            break;
                        default:
                            this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 4);
                            break;
                    }

                    break;
                case "form":
                    this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, sourceElement, 0);
                    break;
                default:
                    break;
            }
        }

        private void GetResourceTypeValue(List<IDictionary<string, object>> lstMessage, string pageId, string langCode, string viewConStr, XmlElement sourceElement, int resourceType)
        {
            IDictionary<string, object> objMessage = null;
            // RMA-105460. For controls like tooltip, we dont have Name attribute available, so the select query was failing as resource key was set to null or empty.
            string resourceKey = string.IsNullOrEmpty(sourceElement.GetAttribute("name")) ? this.GetFieldTitle(sourceElement) : sourceElement.GetAttribute("name");
            string sbSql = string.Format("SELECT LOCAL_RESOURCE_ID,RESOURCE_VALUE,RESOURCE_TYPE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} AND RESOURCE_KEY='{2}' ORDER BY RESOURCE_TYPE", pageId, langCode, resourceKey);
            using (DbReader objReader = DbFactory.GetDbReader(viewConStr, sbSql))
            {
                if (objReader.Read())
                {
                    objMessage = new Dictionary<string, object>();
                    objMessage.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                    objMessage.Add("resourceId", objReader.GetInt32("LOCAL_RESOURCE_ID"));
                    objMessage.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                    objMessage.Add("pageId", pageId);
                }
                else
                {
                    string resourceVal = this.GetFieldTitle(sourceElement);
                    if (!string.IsNullOrEmpty(resourceVal))
                    {
                    objMessage = new Dictionary<string, object>();
                        objMessage.Add("resourceValue", resourceVal);
                    objMessage.Add("resourceId", -1);
                    objMessage.Add("resourceType", resourceType);
                    objMessage.Add("pageId", pageId);
                    }
                }
            }

            if (objMessage != null)
            {
            objMessage.Add("resourceKey", resourceKey);
            lstMessage.Add(objMessage);
            }
        }

        /// <summary>
        /// Gets the title attribute for the xmlelement passed.
        /// </summary>
        /// <param name="p_objElement">XML Element.</param>
        /// <returns>Title value.</returns>
        private string GetFieldTitle(XmlElement p_objElement)
        {
            string sReturnValue = string.Empty;
            if (p_objElement.GetAttribute("title") != null && !string.IsNullOrEmpty(p_objElement.GetAttribute("title").Trim()))
            {
                sReturnValue = p_objElement.GetAttribute("title");
            }

            if (!string.IsNullOrEmpty(p_objElement.GetAttribute("title")) && p_objElement.GetAttribute("pvtitle") != null && !string.IsNullOrEmpty(p_objElement.GetAttribute("pvtitle").Trim()))
            {
                sReturnValue = p_objElement.GetAttribute("pvtitle");
            }
            else if (p_objElement.GetAttribute("pvtitle") != null && !string.IsNullOrEmpty(p_objElement.GetAttribute("pvtitle").Trim()))
            {
                sReturnValue = p_objElement.GetAttribute("pvtitle");
            }

            if (!string.IsNullOrEmpty(p_objElement.GetAttribute("gridtitle")) && !string.IsNullOrEmpty(p_objElement.GetAttribute("gridtitle").Trim()))
            {
                sReturnValue = p_objElement.GetAttribute("gridtitle");
            }

            return sReturnValue;
        }

        private void AddSuppDefinition(UserLogin objUserLogin, XmlDocument p_objXMLDocument, IConfiguration configKeys, string authToken)
        {
            string sTableName = ((XmlElement)p_objXMLDocument.GetElementsByTagName("form")[0]).GetAttribute("supp");
            string sLOBForPowerView = ((XmlElement)p_objXMLDocument.GetElementsByTagName("form")[0]).GetAttribute("name");
            if (!string.IsNullOrEmpty(sTableName.Trim()))
            {
                string suppObjectXml = string.Empty;
                XmlDocument objSuppDoc = new XmlDocument();
                string supplementalUrl = "riskmasterapi/extensionfields/supplementals?tablename=" + sTableName + "&lob=" + sLOBForPowerView;
                foreach (XmlNode objSection in p_objXMLDocument.SelectNodes("//section"))
                {
                    if (((XmlElement)objSection).GetAttribute("name") == "suppdata")
                    {
                        using (var httpClient = new HttpClient())
                        {
                            httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("BaseUrl"));
                            httpClient.DefaultRequestHeaders.Accept.Clear();
                            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                            if (configKeys.GetValue<bool>("CloudDeployed"))
                            {
                                httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
                            }

                            var response = httpClient.GetAsync(supplementalUrl);
                            {
                                if (response.Result.IsSuccessStatusCode)
                                {
                                    suppObjectXml = JsonConvert.DeserializeObject<string>(response.Result.Content.ReadAsStringAsync().Result);
                                }
                                else
                                {
                                    return;
                                }
                            }
                        }

                        this.CreateSupplementObject(suppObjectXml, sTableName, ref p_objXMLDocument);
                    }
                }
            }
        }

        private void CreateSupplementObject(string suppObjectXml, string sTableName, ref XmlDocument p_objXMLDocument)
        {
            if (!string.IsNullOrEmpty(suppObjectXml))
            {
                XmlDocument objSuppDoc = new XmlDocument();
                XmlElement objSuppGrp;
                objSuppDoc.LoadXml(suppObjectXml);
                objSuppGrp = p_objXMLDocument.CreateElement("group");
                foreach (XmlAttribute attr in objSuppDoc.SelectSingleNode("//group").Attributes)
                {
                    if (attr.Value == "jurisgroup")
                    {
                        attr.Value = "pvjurisgroup";
                    }

                    objSuppGrp.SetAttribute(attr.Name, attr.Value);
                }

                if (sTableName == "FUNDS_TRANS_SPLIT_SUPP" && !string.IsNullOrEmpty(objSuppDoc.SelectSingleNode("//group").InnerXml))
                {
                    string sTempInnerXML = objSuppDoc.SelectSingleNode("//group").InnerXml;
                    sTempInnerXML = sTempInnerXML.Replace("/Instance/*/Supplementals", "/option/Supplementals");

                    objSuppGrp.InnerXml = sTempInnerXML;
                }
                else
                {
                    objSuppGrp.InnerXml = objSuppDoc.SelectSingleNode("//group").InnerXml;
                }

                p_objXMLDocument.SelectSingleNode("//form").InsertAfter(objSuppGrp, p_objXMLDocument.SelectSingleNode("//form/group[last()]"));
            }
        }

        private string GetName(string sName, XmlElement sourceElement)
        {
            if (sName == "control" && sourceElement.GetAttribute("type") != null)
            {
                return "control";
            }
            else
            {
                return sourceElement.Name.ToLower();
            }
        }

        private void GetResourceTypeValueButtonOrSpace(XmlElement objCtl, List<IDictionary<string, object>> lstMessage, string p_PageId, string p_LangCode, string viewConStr)
        {
            if ((objCtl.GetAttribute("type") == "button") || (objCtl.GetAttribute("type") == "buttonscript"))
            {
                this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, objCtl, 4);
            }
            else if (objCtl.GetAttribute("type") != "space")
            {
                this.GetResourceTypeValue(lstMessage, p_PageId, p_LangCode, viewConStr, objCtl, 0);
            }
        }

        private void AppendRootNode(StringBuilder sbSql, string rootnodeValue)
        {
            if (!string.IsNullOrEmpty(rootnodeValue))
            {
                sbSql.Append(string.Format(" AND RESOURCE_KEY IN ({0})", rootnodeValue));
            }
        }

        private void MDINodeCountDiff(int iCount, string rootnodeValue, StringBuilder sbSql, int resourceType, string baseLangCode, string selectedLangCode, ConnectionStrings connectionStringKeys, ref List<IDictionary<string, object>> lstMDINode)
        {
            DbReader objReader = null;
            IDictionary<string, object> objMDINode;
            if (lstMDINode.Count != iCount)
            {
                sbSql.Clear();
                if (string.IsNullOrEmpty(rootnodeValue))
                {
                    if (resourceType == 0)
                    {
                        sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={1}) ORDER BY RESOURCE_TYPE", baseLangCode, selectedLangCode));
                    }
                    else
                    {
                        sbSql.Append(string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_TYPE=12 AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={1} AND RESOURCE_TYPE=12 ) ORDER BY RESOURCE_TYPE", baseLangCode, selectedLangCode));
                    }
                }
                else
                {
                    sbSql.Append(" SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE ");
                    sbSql.AppendFormat(" FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} ", baseLangCode);
                    sbSql.Append("AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY");
                    sbSql.AppendFormat(" FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0})", selectedLangCode);
                    sbSql.AppendFormat(" AND RESOURCE_TYPE =12");
                    if (!string.IsNullOrEmpty(rootnodeValue))
                    {
                        sbSql.AppendFormat(" AND RESOURCE_KEY IN ({0})", rootnodeValue);
                    }
                }

                using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        objMDINode = new Dictionary<string, object>();
                        objMDINode.Add("resourceKey", objReader.GetString("RESOURCE_KEY"));
                        objMDINode.Add("resourceValue", objReader.GetString("RESOURCE_VALUE"));
                        objMDINode.Add("resourceId", objReader.GetInt32("GLOBAL_RESOURCE_ID"));
                        objMDINode.Add("resourceType", objReader.GetInt32("RESOURCE_TYPE"));
                        lstMDINode.Add(objMDINode);
                    }
                }
            }
        }

        private void AddNodeToList(XmlNode node, ref List<string> lstParentNode)
        {
            if (node.NodeType != XmlNodeType.Comment)
            {
                lstParentNode.Add("uxmdimenu." + node.Attributes["sysName"].Value);
            }
        }

        private void SearchType5OracleQuery(int categoryId, int tableId, StringBuilder sbSql, string displayCategory)
        {
            if (categoryId == 20)
            {
                if (tableId != 0)
                {
                    sbSql.Append(string.Format("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,'srh' || (REPLACE(SUPP_TABLE_NAME,' ',''))||(REPLACE(USER_PROMPT,' ','')) AS RESOURCE_KEY,(SUPP_DICTIONARY.USER_PROMPT ||'|^|'|| SUPP_TABLE_NAME) AS SEARCH_TEXT FROM SUPP_DICTIONARY ,GLOSSARY,GLOSSARY_TEXT WHERE SUPP_TABLE_NAME IN (SELECT GLOSSARY.SYSTEM_TABLE_NAME FROM GROUP_PERMISSIONS,GLOSSARY_TEXT,GLOSSARY WHERE GROUP_PERMISSIONS.FUNC_ID =  5000000 + GLOSSARY.TABLE_ID*20 AND GLOSSARY.GLOSSARY_TYPE_CODE=468  AND GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033 ) AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 AND FIELD_TYPE <> 4  AND FIELD_TYPE<> 17 AND GLOSSARY.SYSTEM_TABLE_NAME=SUPP_DICTIONARY.SUPP_TABLE_NAME AND GLOSSARY.GLOSSARY_TYPE_CODE=468  AND GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033  AND GLOSSARY.TABLE_ID={0} ORDER BY SUPP_DICTIONARY.SUPP_TABLE_NAME", tableId));
                }
            }
            else
            {
                sbSql.Append(string.Format("SELECT DISPLAY_CAT,FIELD_ID AS SEARCH_VALUE ,(FIELD_DESC ||'|^|'||nvl(FIELD_NAME,'')) AS SEARCH_TEXT ,FIELD_TYPE,('srh' || REPLACE('{0}', ' ','') || REPLACE(FIELD_DESC, ' ','')) AS RESOURCE_KEY FROM SEARCH_DICTIONARY  WHERE CAT_ID = {1} AND DISPLAY_CAT= '{2}' ORDER BY DISPLAY_CAT,FIELD_DESC", displayCategory, categoryId, displayCategory));
            }
        }

        private void SearchType5Query(int categoryId, int tableId, StringBuilder sbSql, string displayCategory)
        {
            if (categoryId == 20)
            {
                if (tableId != 0)
                {
                    sbSql.Append(string.Format("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,'srh' + (REPLACE(SUPP_TABLE_NAME,' ',''))+(REPLACE(USER_PROMPT,' ','')) AS RESOURCE_KEY,(SUPP_DICTIONARY.USER_PROMPT +'|^|'+ SUPP_TABLE_NAME) AS SEARCH_TEXT FROM SUPP_DICTIONARY ,GLOSSARY,GLOSSARY_TEXT WHERE SUPP_TABLE_NAME IN (SELECT GLOSSARY.SYSTEM_TABLE_NAME FROM GROUP_PERMISSIONS,GLOSSARY_TEXT,GLOSSARY WHERE GROUP_PERMISSIONS.FUNC_ID =  5000000 + GLOSSARY.TABLE_ID*20 AND GLOSSARY.GLOSSARY_TYPE_CODE=468  AND GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033 ) AND FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 AND FIELD_TYPE <> 4  AND FIELD_TYPE<> 17 AND GLOSSARY.SYSTEM_TABLE_NAME=SUPP_DICTIONARY.SUPP_TABLE_NAME AND GLOSSARY.GLOSSARY_TYPE_CODE=468  AND GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE=1033  AND GLOSSARY.TABLE_ID={0} ORDER BY SUPP_DICTIONARY.SUPP_TABLE_NAME ", tableId));
                }
            }
            else
            {
                sbSql.Append(string.Format("SELECT DISPLAY_CAT,FIELD_ID AS SEARCH_VALUE ,(FIELD_DESC +'|^|'+ ISNULL(FIELD_NAME,'')) AS SEARCH_TEXT ,FIELD_TYPE,('srh' + REPLACE('{0}', ' ','') + REPLACE(FIELD_DESC, ' ','')) AS RESOURCE_KEY FROM SEARCH_DICTIONARY  WHERE CAT_ID = {1} AND DISPLAY_CAT=  '{2}' ORDER BY DISPLAY_CAT,FIELD_DESC", displayCategory, categoryId, displayCategory));
            }
        }

        private void SearchType6OracleQuery(int categoryId, int tableId, StringBuilder sbSql, string displayCategory)
        {

            if (categoryId == 20)
            {
                if (tableId != 0)
                {
                    sbSql.Append(string.Format("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,('srh'|| REPLACE(GLOSSARY.SYSTEM_TABLE_NAME ,' ','')) as RESOURCE_KEY,GLOSSARY.SYSTEM_TABLE_NAME AS SEARCH_TEXT FROM GLOSSARY, GLOSSARY_TEXT WHERE GLOSSARY.GLOSSARY_TYPE_CODE=468  and GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID and GLOSSARY_TEXT.LANGUAGE_CODE=1033 and  GLOSSARY.TABLE_ID={0} ORDER BY TABLE_NAME", tableId));
                }
            }
            else
            {
                sbSql.Append(string.Format("select Distinct (DISPLAY_CAT) as SEARCH_TEXT, CAT_ID AS SEARCH_VALUE , ('srh'|| REPLACE(DISPLAY_CAT, ' ','')) AS RESOURCE_KEY  from SEARCH_DICTIONARY where CAT_ID = {0} ORDER BY SEARCH_TEXT", categoryId));
            }

        }

        private void SearchType6Query(int categoryId, int tableId, StringBuilder sbSql, string displayCategory)
        {
            if (categoryId == 20)
            {
                if (tableId != 0)
                {
                    sbSql.Append(string.Format("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,('srh'+ REPLACE(GLOSSARY.SYSTEM_TABLE_NAME ,' ','')) as RESOURCE_KEY,GLOSSARY.SYSTEM_TABLE_NAME AS SEARCH_TEXT FROM GLOSSARY, GLOSSARY_TEXT WHERE GLOSSARY.GLOSSARY_TYPE_CODE=468  and GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID and GLOSSARY_TEXT.LANGUAGE_CODE=1033 and  GLOSSARY.TABLE_ID={0} ORDER BY TABLE_NAME ", tableId));
                }
            }
            else
            {
                sbSql.Append(string.Format("select Distinct (DISPLAY_CAT) as SEARCH_TEXT, CAT_ID AS SEARCH_VALUE , ('srh'+ REPLACE(DISPLAY_CAT, ' ','')) AS RESOURCE_KEY  from SEARCH_DICTIONARY where CAT_ID = {0} ORDER BY SEARCH_TEXT", categoryId));
            }
        }

        private void AppendSearchCatQuery(eDatabaseType dbType, StringBuilder sbSql)
        {
            if (dbType == eDatabaseType.DBMS_IS_ORACLE)
            {
                sbSql.Append("select CAT_ID  AS SEARCH_VALUE , CAT_NAME AS SEARCH_TEXT,('srh'||REPLACE(CAT_NAME, ' ','')) AS RESOURCE_KEY from SEARCH_CAT ORDER BY CAT_NAME");
            }
            else
            {
                sbSql.Append("select CAT_ID AS SEARCH_VALUE , CAT_NAME AS SEARCH_TEXT,('srh'+REPLACE(CAT_NAME, ' ','')) AS RESOURCE_KEY from SEARCH_CAT ORDER BY CAT_NAME");
            }
        }

        private void AppendGlossaryQuery(eDatabaseType dbType, StringBuilder sbSql)
        {
            if (dbType == eDatabaseType.DBMS_IS_ORACLE)
            {
                sbSql.Append("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,(GLOSSARY_TEXT.TABLE_NAME ||'|^|'|| GLOSSARY.SYSTEM_TABLE_NAME)AS SEARCH_TEXT,('srh'|| REPLACE(GLOSSARY_TEXT.TABLE_NAME ,' ',''))AS RESOURCE_KEY FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.GLOSSARY_TYPE_CODE=468  and GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID and GLOSSARY_TEXT.LANGUAGE_CODE=1033 ORDER BY TABLE_NAME");
            }
            else
            {
                sbSql.Append("SELECT GLOSSARY.TABLE_ID AS SEARCH_VALUE,(GLOSSARY_TEXT.TABLE_NAME +'|^|'+ GLOSSARY.SYSTEM_TABLE_NAME)AS SEARCH_TEXT,('srh'+ REPLACE(GLOSSARY_TEXT.TABLE_NAME ,' ',''))AS RESOURCE_KEY FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.GLOSSARY_TYPE_CODE=468  and GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID and GLOSSARY_TEXT.LANGUAGE_CODE=1033 ORDER BY TABLE_NAME");
            }
        }

        private string SetLanguageCode(string langCode, string baseLangCode)
        {
            if (string.IsNullOrEmpty(langCode) || langCode == "0")
            {
                return baseLangCode;
            }
            else
            {
                return langCode;
            }
        }

        private string GetViewXml(DbReader objReader)
        {
            if (Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]) != null)
            {
                return Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]);
            }
            else
            {
                return Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
            }
        }

        private void AppendSupplementalDefination(DbReader objReader, UserLogin objUserLogin, IConfiguration configKeys, string authToken, ref XmlDocument objXMLlstFields)
        {
            if (objReader.Read())
            {
                string sXml = this.GetViewXml(objReader);
                objXMLlstFields.LoadXml(sXml);
                this.AddSuppDefinition(objUserLogin, objXMLlstFields, configKeys, authToken);
            }
        }

        private bool IsNotIDAndHidden(XmlNode objElem)
        {
            return objElem.NodeType == XmlNodeType.Element && ((XmlElement)objElem).GetAttribute("type") != "id" && ((XmlElement)objElem).GetAttribute("type") != "hidden" && ((XmlElement)objElem).GetAttribute("type") != "javascript";
        }

        private bool IsControlRequired(XmlNode objElem)
        {
            return objElem.Name.ToLower() == "control" && ((XmlElement)objElem).GetAttribute("required") != null && ((XmlElement)objElem).GetAttribute("required").ToLower() != "yes";
        }

        private void IsNoLineOrBreak(XmlNode objDisplayColumnChildNode, List<IDictionary<string, object>> lstMLMessage, string pageId, string langCode, string baseLangCode, string connectionStringViewDataSource)
        {
            if (objDisplayColumnChildNode.Name.ToLower() == "control" && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id" && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden" && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript" && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "linebreak" && ((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "blank")
            {
                this.WriteFieldOption((XmlElement)objDisplayColumnChildNode, lstMLMessage, pageId, langCode, baseLangCode, connectionStringViewDataSource);
            }
        }

        private void GetResourceFDML(string pageId, UserLogin objUserLogin, string baseLangCode, string langCode, ConnectionStrings connectionStringKeys, IConfiguration configKeys, string authToken, ref List<IDictionary<string, object>> lstMLMessage)
        {
            StringBuilder sbSql = new StringBuilder();
            DbReader objReader;
            string sPageName = Convert.ToString(DbFactory.ExecuteScalar(connectionStringKeys.ViewDataSource, "SELECT PAGE_NAME FROM PAGE_INFO WHERE PAGE_ID=" + pageId));
            sbSql.Append(string.Format("SELECT VIEW_XML, UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'", Constants.Views.BASE_VIEWID, sPageName.ToLower().Substring(0, sPageName.ToLower().IndexOf(".aspx")) + ".xml", objUserLogin.DatabaseId));
            XmlDocument objXMLlstFields = new XmlDocument();
            using (objReader = DbFactory.GetDbReader(connectionStringKeys.ViewDataSource, sbSql.ToString()))
            {
                this.AppendSupplementalDefination(objReader, objUserLogin, configKeys, authToken, ref objXMLlstFields);
            }

            if ((XmlElement)objXMLlstFields.SelectSingleNode("/form") != null)
            {
                this.WriteFieldOption((XmlElement)objXMLlstFields.SelectSingleNode("/form"), lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                this.AddResourceValue(lstMLMessage, pageId, langCode, connectionStringKeys.ViewDataSource);
                XmlNode objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (this.IsNotIDAndHidden(objElem))
                    {
                        ChildNodeFieldOptions(objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys);
                    }
                }

                XmlNodeList objNodeList;
                objNodeList = objXMLlstFields.SelectNodes("form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    this.WriteFieldOption(objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                }

                objNodeList = objXMLlstFields.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    this.WriteFieldOption(objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                }

                objNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    this.WriteFieldOption(objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                }

                objNodeList = objXMLlstFields.SelectNodes("Document/FieldList");
                foreach (XmlElement objElem in objNodeList)
                {
                    this.WriteFieldOption(objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                }
            }
        }

        private void ChildNodeFieldOptions(XmlNode objElem, List<IDictionary<string, object>> lstMLMessage, string pageId, string langCode, string baseLangCode, ConnectionStrings connectionStringKeys)
        {
            if (this.IsControlRequired(objElem))
            {
                this.WriteFieldOption((XmlElement)objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
            }
            else if (objElem.Name.ToLower() == "group")
            {
                this.WriteFieldOption((XmlElement)objElem, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                {
                    if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                    {
                        foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                        {
                            this.IsNoLineOrBreak(objDisplayColumnChildNode, lstMLMessage, pageId, langCode, baseLangCode, connectionStringKeys.ViewDataSource);
                        }
                    }
                }
            }
        }
    }
}
