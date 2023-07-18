// <copyright file="OrganisationHierarchy.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.OrgHierarchy
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Helpers;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    /// OrganisationHierarchy helper class.
    /// </summary>
    /// <seealso cref="Claims.OrganisationHierarchyAPI.OrgHierarchy.IOrganisationHierarchy" />
    public class OrganisationHierarchy : IOrganisationHierarchy
    {
        /// <summary>
        /// Client short name.
        /// </summary>
        private const string CLIENT = "C";

        /// <summary>
        /// Company short name.
        /// </summary>
        private const string COMPANY = "CO";

        /// <summary>
        /// Operation short name.
        /// </summary>
        private const string OPERATION = "O";

        /// <summary>
        /// Region short name.
        /// </summary>
        private const string REGION = "R";

        /// <summary>
        /// Location short name.
        /// </summary>
        private const string LOCATION = "L";

        /// <summary>
        /// Division short name.
        /// </summary>
        private const string DIVISION = "D";

        /// <summary>
        /// Facility short name.
        /// </summary>
        private const string FACILITY = "F";

        /// <summary>
        /// Department short name.
        /// </summary>
        private const string DEPARTMENT = "DT";

        /// <summary>
        /// Gets or sets isHttps.
        /// </summary>
        private readonly bool isHttps = false;

        /// <summary>
        /// The user login.
        /// </summary>
        private readonly UserLogin userLogin = default;

        /// <summary>
        /// The SQL parameters.
        /// </summary>
        private readonly Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

        /// <summary>
        /// is Bes Enabled.
        /// </summary>
        private bool isBesEnabled = default;

        /// <summary>
        /// User id.
        /// </summary>
        private long userId = 0;

        /// <summary>
        /// ClientId.
        /// </summary>
        private int clientId = default;

        /// <summary>
        /// Filter by Effective Date status.
        /// </summary>
        private string sFilter = string.Empty;

        /// <summary>
        /// Represents the connection string.
        /// </summary>
        private string connectionString = string.Empty;

        /// <summary>
        /// Table name.
        /// </summary>
        private string table = string.Empty;

        /// <summary>
        /// Event Date.
        /// </summary>
        private string eventDate = string.Empty;

        /// <summary>
        /// Policy Date.
        /// </summary>
        private string policyDate = string.Empty;

        /// <summary>
        /// Claim Date.
        /// </summary>
        private string claimDate = string.Empty;

        /// <summary>
        /// System Date.
        /// </summary>
        private string systemDate = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchy"/> class.
        /// </summary>
        public OrganisationHierarchy()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchy"/> class.
        /// </summary>
        /// <param name="objUserLogin">The user login.</param>
        /// <param name="isHttpsScheme">Is https.</param>
        public OrganisationHierarchy(UserLogin objUserLogin, bool isHttpsScheme)
        {
            this.userLogin = objUserLogin;
            this.isHttps = isHttpsScheme;
        }

        /// <summary>
        /// Gets the helper.
        /// </summary>
        /// <value>
        /// The helper.
        /// </value>
        private OrgHierarchyHelper Helper => new OrgHierarchyHelper(this.userLogin);

        /// <summary>
        /// Gets the org hierarchy custom TreeView.
        /// </summary>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="httpContextAccessor">Http context accessor.</param>
        /// <param name="url">The URL.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="bLookup">if set to <c>true</c> [b lookup].</param>
        /// <param name="maximumNumberItem">The maximum number item.</param>
        /// <param name="p_bLoadLevel">if set to <c>true</c> [p b load level].</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_bExpand">if set to <c>true</c> [p b expand].</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="sSelectedLevel">The s selected level.</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_sParent">The p s parent.</param>
        /// <param name="p_eventDate">The p event date.</param>
        /// <param name="p_claimDate">The p claim date.</param>
        /// <param name="p_policyDate">The p policy date.</param>
        /// <param name="lSelectedId">The l selected identifier.</param>
        /// <returns>The custom organization hierarchy.</returns>
        public CustomOrganizationHierarchy GetOrgHierarchyCustomTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, int entityid, string allowedLevel, string p_sChkFilter, bool bLookup, long maximumNumberItem, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default)
        {
            long rootLoadToLevel = default;
            this.eventDate = p_eventDate;
            this.claimDate = p_claimDate;
            this.policyDate = p_policyDate;
            this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
            this.userId = this.userLogin.objUser.UserId;
            this.clientId = this.userLogin.ClientId;
            this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;

            if (lSelectedId > 0 && sSelectedLevel != null)
            {
                rootLoadToLevel = OrgHierarchyHelper.GetRoot(this.connectionString, sSelectedLevel, lSelectedId);
            }

            this.sqlParameters.Add("m_eventDate", this.eventDate);
            this.sqlParameters.Add("m_systemDate", this.systemDate);
            this.sqlParameters.Add("m_claimDate", this.claimDate);
            this.sqlParameters.Add("m_policyDate", this.policyDate);
            this.sqlParameters.Add("nodeId", nodeId);
            this.sFilter = p_sChkFilter;
            this.table = p_tableName;
            this.sqlParameters.Add("p_lRowId", p_lRowId);
            this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
            CustomOrganizationHierarchy objOrg = this.Helper.OpenToThisLevelCustom(configKeys, url, entityid, p_lLevel, p_tableName, p_lRowId, bLookup, allowedLevel, maximumNumberItem, this.isHttps, rootLoadToLevel);
            return objOrg;
        }

        /// <summary>
        /// Update Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <returns>true/false.</returns>
        public bool UpdateCustomOrgHierarchySelectedNode(int entityId)
        {
            bool success = default;
            XmlDocument objPrefXml = new XmlDocument();
            string sXml = this.Helper.GetUserPrefXml(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId);
            if (!string.IsNullOrEmpty(sXml))
            {
                try
                {
                    objPrefXml.LoadXml(sXml);
                }
                catch
                {
                    sXml = string.Empty;
                }
            }

            if (!string.IsNullOrEmpty(sXml))
            {
                XmlElement objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                if (objElem != null)
                {
                    string eid = objElem.GetAttribute("eid");
                    if (string.IsNullOrEmpty(eid))
                    {
                        objElem.SetAttribute("eid", entityId.ToString());
                    }
                    else
                    {
                        eid = string.Format("{0},{1}", eid, entityId);
                        objElem.SetAttribute("eid", eid.TrimEnd(','));
                    }
                }
                else
                {
                    objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                    XmlElement objNewElem = (XmlElement)objPrefXml.ImportNode(this.Helper.GetNewElement("CustomOrgView"), true);
                    objNewElem.SetAttribute("eid", entityId.ToString());
                    objElem.AppendChild(objNewElem);
                }

                sXml = objPrefXml.InnerXml;
                this.Helper.UpdateUserPrefXML(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId, sXml);
                success = true;
            }

            return success;
        }

        /// <summary>
        /// Load Custom OrganizationHierarchy List.
        /// </summary>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>object of CustomOrganizationHierarchyList class.</returns>
        public CustomOrganizationHierarchyList LoadCustomOrganizationHierarchyList()
        {
            CustomOrganizationHierarchyList objCustomOrganizationHierarchyList = null;
            string entity_id = string.Empty;
            XmlDocument objPrefXml = new XmlDocument();
            string sXml = this.Helper.GetUserPrefXml(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId);
            if (!string.IsNullOrEmpty(sXml))
            {
                try
                {
                    objPrefXml.LoadXml(sXml);
                }
                catch
                {
                    return objCustomOrganizationHierarchyList;
                }
            }

            if (!string.IsNullOrEmpty(sXml))
            {
                XmlElement objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                if (objElem != null)
                {
                    entity_id = objElem.GetAttribute("eid");
                }
            }

            if (!string.IsNullOrEmpty(entity_id))
            {
                objCustomOrganizationHierarchyList = new CustomOrganizationHierarchyList();
                string sSql = string.Format("SELECT ENTITY_ID, LAST_NAME, ABBREVIATION , SYSTEM_TABLE_NAME FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID WHERE ENTITY_ID <> 0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_ID IN ({0})", entity_id.TrimEnd(','));

                using DbReader reader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSql);
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        objCustomOrganizationHierarchyList.List.Add(
                            new CustomOrgHierarchy
                            {
                                Id = reader.GetInt32("ENTITY_ID"),
                                Level = reader.GetString("SYSTEM_TABLE_NAME"),
                                Text = string.Format("{0} {1}", reader.GetString("ABBREVIATION"), reader.GetString("LAST_NAME")),
                            });
                    }
                }
            }

            return objCustomOrganizationHierarchyList;
        }

        /// <summary>
        /// Delete Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <returns>true/false.</returns>
        public bool DeleteCustomOrgHierarchySelectedNode(int entityId)
        {
            bool success = default;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            objPrefXml = new XmlDocument();
            sXml = this.Helper.GetUserPrefXml(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId);
            if (!string.IsNullOrEmpty(sXml))
            {
                try
                {
                    objPrefXml.LoadXml(sXml);
                }
                catch
                {
                    sXml = string.Empty;
                }
            }

            if (!string.IsNullOrEmpty(sXml))
            {
                objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                if (objElem != null)
                {
                    string eid = objElem.GetAttribute("eid");
                    if (!string.IsNullOrEmpty(eid))
                    {
                        objElem.SetAttribute("eid", string.Join(",", eid.Split(',').Where(i => i != entityId.ToString())));
                    }
                }

                sXml = objPrefXml.InnerXml;
                this.Helper.UpdateUserPrefXML(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId, sXml);
                success = true;
            }

            return success;
        }

        /// <summary>
        /// Fetches the results of Org Hierarchy Grid View search.
        /// </summary>
        /// <param name="configJson">the config json.</param>
        /// <param name="connectionStringKeys">the connectionStringKeys.</param>
        /// <param name="objCache">the objCache.</param>
        /// <param name="systemSettings">the systemSettings.</param>
        /// <param name="isOracleDatabase">the IsOracleDatabase.</param>
        /// <param name="nodeCat">the node catagory..</param>
        /// <param name="p_sLookUp">the p_sLookUp.</param>
        /// <param name="cityName">the cityName.</param>
        /// <param name="stateId">the stateId.</param>
        /// <param name="zipCode">the zipCode.</param>
        /// <param name="recordId">the recordId.</param>
        /// <param name="start">the start.</param>
        /// <param name="sortOrder">the sort order.</param>
        /// <param name="objFilterData">the objFilterData.</param>
        /// <param name="pageSize">the page size.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        public async Task<OrgHierarchyList> GetOrgHierarchyGridView(IConfiguration configJson, ConnectionStrings connectionStringKeys, LocalCache objCache, SysSettings systemSettings, bool isOracleDatabase, string nodeCat, string p_sLookUp, string cityName, long stateId, string zipCode, long recordId, int start, int sortOrder, Dictionary<string, string> objFilterData, int pageSize)
        {
            bool isCaseSensitive = false;
            string operatorExpresion = "=";
            string searchCriteria = p_sLookUp;
            bool isAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList
            {
                List = new List<OrganisationHierarchyListView>(),
            };
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            if (searchCriteria.IndexOf("*", 0) > -1)
            {
                operatorExpresion = "LIKE";
                searchCriteria = searchCriteria.Replace("*", "%").Replace("%%", "%");
            }

            int entityId = OrgHierarchyHelper.GetCodeTableId(nodeCat);
            searchCriteria = searchCriteria.Replace("'", "''");
            cityName = cityName.Replace("'", "''");
            zipCode = zipCode.Replace("'", "''");
            string currentDate = DateTime.Now.ToString("MM/dd/yyyy");
            startIndex = ((start - 1) * pageSize) + 1;
            endIndex = start * pageSize;

            if (isOracleDatabase)
            {
                isCaseSensitive = systemSettings.OracleCaseIns != default;
            }

            if (this.userLogin.objRiskmasterDatabase.OrgSecFlag)
            {
                isAdmin = this.Helper.GetGroupSecurity(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId) == "<ALL>";
            }

            Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
            sbsql.AppendFormat(this.Helper.GetGridViewSQL(ref queryParamenters, entityId, recordId, operatorExpresion, searchCriteria, isCaseSensitive, this.userLogin.objRiskmasterDatabase.OrgSecFlag, isAdmin, cityName, stateId, zipCode, this.userLogin.UserId));

            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, isOracleDatabase, systemSettings, objFilterData));

            string finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), this.Helper.GetOrgSortingOrder(sortOrder, systemSettings), startIndex, endIndex, isOracleDatabase);
            StringBuilder countQuery = new StringBuilder();
            countQuery.Append("SELECT COUNT(1) AS TOTALCOUNT ");
            string count = sbsql.ToString();
            if (count.IndexOf("FROM") >= 0)
            {
                count = count[count.IndexOf("FROM") ..];
            }

            countQuery.Append(count);
            objReturn.Total = Convert.ToInt64(DbFactory.ExecuteScalar(this.userLogin.objRiskmasterDatabase.ConnectionString, countQuery.ToString(), queryParamenters));
            using (System.Data.Common.DbDataReader reader = await DbFactory.ExecuteReaderAsync(this.userLogin.objRiskmasterDatabase.ConnectionString, finalquery, queryParamenters))
            {
                if (reader == null || !reader.HasRows)
                {
                    objReturn.Errortext = Globalization.GetString("OrgHierarchyNoRecords", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString());
                    return objReturn;
                }
                else
                {
                    this.CreateOrgHierarchyList(objReturn, reader, currentDate, objCache, configJson, connectionStringKeys);
                }
            }

            return objReturn;
        }

        /// <summary>
        /// Gets the org hierarchy TreeView.
        /// </summary>
        /// <param name = "configKeys" >Configuration keys.</ param >
        /// < param name="httpContextAccessor">Http context accessor.</param>
        /// <param name="format">the format.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="p_sOrgCat">The p s org cat.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="bLookup">if set to <c>true</c> [b lookup].</param>
        /// <param name="m_OrgHierarchySettings">The m org hierarchy settings.</param>
        /// <param name="p_bLoadLevel">if set to <c>true</c> [p b load level].</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_bExpand">if set to <c>true</c> [p b expand].</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="sSelectedLevel">The s selected level.</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_sParent">The p s parent.</param>
        /// <param name="p_eventDate">The p event date.</param>
        /// <param name="p_claimDate">The p claim date.</param>
        /// <param name="p_policyDate">The p policy date.</param>
        /// <param name="lSelectedId">The l selected identifier.</param>
        /// <returns>the object of OrganisationHierarchyTree model class.</returns>
        public OrganisationHierarchyTree GetOrgHierarchyTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, string allowedLevel, string p_sOrgCat, string p_sChkFilter, bool bLookup, long m_OrgHierarchySettings, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default)
        {
            OrganisationHierarchyTree objOrg = new OrganisationHierarchyTree();
            string p_sErrorMessage = string.Empty;
            long rootLoadToLevel = default;
            this.eventDate = p_eventDate;
            this.claimDate = p_claimDate;
            this.policyDate = p_policyDate;
            this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
            this.userId = this.userLogin.objUser.UserId;
            this.clientId = this.userLogin.ClientId;
            this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;

            if (lSelectedId > 0 && sSelectedLevel != null)
            {
                rootLoadToLevel = OrgHierarchyHelper.GetRoot(this.connectionString, sSelectedLevel, lSelectedId);
            }

            this.sqlParameters.Add("m_eventDate", this.eventDate);
            this.sqlParameters.Add("m_systemDate", this.systemDate);
            this.sqlParameters.Add("m_claimDate", this.claimDate);
            this.sqlParameters.Add("m_policyDate", this.policyDate);
            this.sqlParameters.Add("nodeId", nodeId);
            this.sFilter = p_sChkFilter;
            this.table = p_tableName;
            this.sqlParameters.Add("p_lRowId", p_lRowId);

            if (p_lRowId == 0)
            {
                this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
            }
            else
            {
                this.Helper.SetEffectiveDate(p_tableName, p_lRowId);
            }

            if (!string.IsNullOrEmpty(nodeCategory) && p_bExpand)
            {
                using DataSet objDataSet = this.Helper.GetTreeNode(this.connectionString, this.sFilter, p_tableName, this.sqlParameters, this.clientId, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                objOrg = this.Helper.MakeJSON(configKeys, format, objDataSet, nodeCategory, p_sErrorMessage, bLookup, allowedLevel, urlHelper, this.isHttps, rootLoadToLevel);
            }
            else if (string.IsNullOrEmpty(nodeCategory) && p_bExpand)
            {
                if (this.Helper.GetOrgPreferenceXml(p_sOrgCat, p_bLoadLevel, out string nodeCat) == 1)
                {
                    objOrg = this.Helper.OpenToThisLevel(configKeys, format, m_OrgHierarchySettings, nodeCat, p_lLevel, p_tableName, p_lRowId, bLookup, allowedLevel, urlHelper, this.sFilter, this.clientId, this.sqlParameters, this.systemDate, this.isHttps, rootLoadToLevel);
                    objOrg.Links = OrgHierarchyHelper.NoNavigationPage(httpContextAccessor, configKeys);
                    return objOrg;
                }
                else
                {
                    objOrg = this.Helper.OpenToThisLevel(configKeys, format, m_OrgHierarchySettings, "C", 1, p_tableName, p_lRowId, bLookup, allowedLevel, urlHelper, this.sFilter, this.clientId, this.sqlParameters, this.systemDate, this.isHttps, rootLoadToLevel);
                    objOrg.Links = OrgHierarchyHelper.NoNavigationPage(httpContextAccessor, configKeys);
                    return objOrg;
                }
            }

            objOrg.Links = OrgHierarchyHelper.NoNavigationPage(httpContextAccessor, configKeys);
            return objOrg;
        }

        /// <summary>
        /// Gets the org hierarchy search data.
        /// </summary>
        /// <param name="configKeys">configuration settings.</param>
        /// <param name="httpContextAccessor">Http context accessor.</param>
        /// <param name="format">the format.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="m_OrgHierarchySettings">The m org hierarchy settings.</param>
        /// <param name="sysSettings">The system settings.</param>
        /// <param name="isOracleDatabase">if set to <c>true</c> [is oracle database].</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_searchCriteria">The p search criteria.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="stateId">The state identifier.</param>
        /// <param name="zipCode">The zip code.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="nodeId">The node identifier.</param>
        /// <param name="treeNode">The tree node.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="entityId">The entity identifier.</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <returns>The organisation hierarchy tree.</returns>
        public async Task<OrganisationHierarchyTree> GetOrgHierarchySearchData(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, long m_OrgHierarchySettings, SysSettings sysSettings, bool isOracleDatabase, string nodeCategory, string p_searchCriteria, string cityName, long stateId, string zipCode, string p_sChkFilter, long nodeId = 0, string treeNode = "", bool isLookup = false, long entityId = 0, string p_tableName = "", long p_lRowId = 0)
        {
            OrganisationHierarchyTree objOrg = null;
            bool isCaseSensitive = false;
            string searchCriteria, sSql = string.Empty;
            bool isAdmin = false;
            Dictionary<string, object> sqlParameter = new Dictionary<string, object>();
            this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
            this.clientId = this.userLogin.ClientId;
            this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;

            searchCriteria = p_searchCriteria.Replace("'", "''");
            cityName = cityName.Replace("'", "''");
            zipCode = zipCode.Replace("'", "''");

            string operatorExpresion = "=";
            if (searchCriteria.IndexOf("*", 0) > -1)
            {
                operatorExpresion = "LIKE";
                searchCriteria = searchCriteria.Replace("*", "%").Replace("%%", "%");
            }

            this.userId = this.userLogin.UserId;
            this.table = p_tableName;

            bool effDateFilter = p_sChkFilter == "1";

            nodeCategory = this.IsTableOrNode(p_tableName, p_lRowId, nodeCategory, entityId);

            isAdmin = this.isBesEnabled ? this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>" : isAdmin;

            if (!string.IsNullOrEmpty(nodeCategory))
            {
                // look for case sensitiveness in case of Oracle database
                if (isOracleDatabase)
                {
                    isCaseSensitive = sysSettings.OracleCaseIns != default;
                }

                switch (nodeCategory.ToUpper())
                {
                    case CLIENT:
                        sSql = this.Helper.GetOrgClientLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case COMPANY:
                        sSql = this.Helper.GetOrgCompanyLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case OPERATION:
                        sSql = this.Helper.GetOrgOpeartionLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case REGION:
                        sSql = this.Helper.GetOrgRegionLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case DIVISION:
                        sSql = this.Helper.GetOrgDivisionLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case LOCATION:
                        sSql = this.Helper.GetOrgLocationLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case FACILITY:
                        sSql = this.Helper.GetOrgFacilityLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;

                    case DEPARTMENT:
                        sSql = this.Helper.GetOrgDepartmentLevelSQL(sqlParameter, entityId, operatorExpresion, searchCriteria, isCaseSensitive, nodeCategory, cityName, stateId, zipCode, treeNode, nodeId, effDateFilter, this.isBesEnabled, isAdmin, this.userId, this.table, this.systemDate, this.claimDate, this.eventDate, this.policyDate);
                        break;
                }

                objOrg = await this.Helper.GetJSONbyName(sqlParameter, configKeys, format, m_OrgHierarchySettings, sSql, nodeCategory, entityId, isLookup, urlHelper, this.isHttps);
                objOrg.Links = OrgHierarchyHelper.NoNavigationPage(httpContextAccessor, configKeys);
            }

            return objOrg;
        }

        /// <summary>
        /// Get OrgHierarchy Children.
        /// </summary>
        /// <param name="configKeys">the config keys.</param>
        /// <param name="httpContextAccessor">Http context accessor.</param>
        /// <param name="url">the url helper.</param>
        /// <param name="isFromLookup">the is from lookup.</param>
        /// <param name="chkFilter">the chkFilter.</param>
        /// <param name="iParentID">the parent id.</param>
        /// <param name="allowedLevel">the allowed level.</param>
        /// <param name="rowId">the row identifier.</param>
        /// <param name="tablename">the table name.</param>
        /// <param name="claimDate">the claim date.</param>
        /// <param name="eventDate">the event date.</param>
        /// <param name="policyDate">the policy date.</param>
        /// <returns>The object of OrgHierarchyElement.</returns>
        public List<OrgHierarchyElement> GetOrgHierarchyChildren(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, bool isFromLookup, string chkFilter, int iParentID = 0, int allowedLevel = -1, long rowId = 0, string tablename = "", string claimDate = "", string eventDate = "", string policyDate = "")
        {
            string sChildCodeID = string.Empty;
            bool isAdmin = false;
            int userID = this.userLogin.UserId;
            DataTable childTable = null;
            this.sFilter = chkFilter;
            this.table = tablename;
            this.claimDate = claimDate;
            this.eventDate = eventDate;
            this.policyDate = policyDate;
            this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
            this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
            this.userId = this.userLogin.UserId;
            this.Helper.SetEffectiveDate(this.table, rowId);

            if (this.isBesEnabled)
            {
                this.sqlParameters.Add("p_sUserId", this.userId);
                isAdmin = this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>";
            }

            string sTempConcinnateString = DbFactory.IsOracleDatabase(this.connectionString) ? "|| '-' ||" : "+ '-' +";

            // if user has clicked on one of the org tree node
            if (iParentID != 0)
            {
                switch (OrgHierarchyHelper.GetCodeNameByCodeId(Convert.ToString(this.Helper.GetEntityTableIdenfier(iParentID))))
                {
                    case CLIENT:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = COMPANY;
                        break;
                    case COMPANY:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = OPERATION;
                        break;
                    case OPERATION:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = REGION;
                        break;
                    case REGION:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = DIVISION;
                        break;
                    case DIVISION:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = LOCATION;
                        break;
                    case LOCATION:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = FACILITY;
                        break;
                    case FACILITY:
                        this.sqlParameters.Add("p_iParentId", iParentID);
                        childTable = this.Helper.GetChildNodesByParent(this.connectionString, this.sFilter, this.table, this.isBesEnabled, isAdmin, userID, sTempConcinnateString, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.sqlParameters);
                        sChildCodeID = DEPARTMENT;
                        break;
                }
            }
            else
            {
                sChildCodeID = CLIENT;
            }

            return this.OrgHierarchyElementRows(childTable, sChildCodeID, isFromLookup, allowedLevel, configKeys, url);
        }

        /// <summary>
        /// Get advance search org hierarchy data.
        /// </summary>
        /// <param name="localCache">the local cache.</param>
        /// <param name="systemSettings">the system settings.</param>
        /// <param name="isOracleDatabase">The is oracle database.</param>
        /// <param name="entityId">entity id.</param>
        /// <param name="p_sLookUp">search text.</param>
        /// <param name="cityName">city.</param>
        /// <param name="stateId">state.</param>
        /// <param name="zipCode">zip code.</param>
        /// <param name="start">the start.</param>
        /// <param name="objFilterData">filter data.</param>
        /// <param name="sortColumn">sort column.</param>
        /// <param name="sortOrder">sort order.</param>
        /// <param name="pageSize">page size.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        public OrgHierarchyList GetOrgHierarchyListByLevel(LocalCache localCache, SysSettings systemSettings, bool isOracleDatabase, long entityId, string p_sLookUp, string cityName, long stateId, string zipCode, int start, Dictionary<string, string> objFilterData, string sortColumn, string sortOrder, int pageSize)
        {
            bool isCaseSensitive = false;
            string operatorExpresion = "=";
            string searchCriteria = p_sLookUp;
            bool isAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList
            {
                List = new List<OrganisationHierarchyListView>(),
            };
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            string nodeCategory = string.Empty;
            StringBuilder countQuery;
            this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
            this.clientId = this.userLogin.ClientId;
            this.userId = this.userLogin.UserId;
            this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
            if (searchCriteria.IndexOf("*", 0) > -1)
            {
                operatorExpresion = "LIKE";
                searchCriteria = searchCriteria.Replace("*", "%").Replace("%%", "%");
            }

            searchCriteria = searchCriteria.Replace("'", "''");
            cityName = cityName.Replace("'", "''");
            zipCode = zipCode.Replace("'", "''");

            startIndex = ((start - 1) * pageSize) + 1;
            endIndex = start * pageSize;

            if (isOracleDatabase)
            {
                isCaseSensitive = systemSettings.OracleCaseIns != default;
            }

            // start: case when user comes from advance search screen.
            if (entityId > 0)
            {
                string sTempCode = Convert.ToString(this.Helper.GetEntityTableId(this.connectionString, entityId.ToString()));
                nodeCategory = OrgHierarchyHelper.GetCodeNameByCodeId(sTempCode);
            }

            // end
            string orderByClause = "ORDER BY CID";
            if (this.isBesEnabled)
            {
                isAdmin = this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>";
            }

            if (!string.IsNullOrEmpty(nodeCategory))
            {
                // look for case sensitiveness in case of Oracle database
                if (isOracleDatabase)
                {
                    isCaseSensitive = systemSettings.OracleCaseIns != default;
                }

                OrgHierarchyList orgHierarchyList;
                string count;
                int iCountFrom;
                string finalquery;
                string sSQL;
                switch (nodeCategory.ToUpper())
                {
                    case CLIENT:
                        sSQL = this.Helper.GetGridViewClientSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);

                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("SELECT COUNT(1) AS TOTALCOUNT ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case COMPANY:
                        sSQL = this.Helper.GetGridViewCompanySQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("SELECT COUNT(1) AS TOTALCOUNT ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case OPERATION:

                        sSQL = this.Helper.GetGridViewOperationSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("SELECT COUNT(1) AS TOTALCOUNT ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case REGION:
                        sSQL = this.Helper.GetGridViewRegionSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("SELECT COUNT(1) AS TOTALCOUNT ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery, sortColumn, sortOrder);
                        break;

                    case DIVISION:
                        sSQL = this.Helper.GetGridViewDivisionSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("Select Count(1) As TotalCount ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case LOCATION:
                        sSQL = this.Helper.GetGridViewLocationSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("Select Count(1) As TotalCount ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case FACILITY:
                        sSQL = this.Helper.GetGridViewFacilitySQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("Select Count(1) As TotalCount ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;

                    case DEPARTMENT:
                        sSQL = this.Helper.GetGridViewDepartmentSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                        sbsql.AppendFormat(sSQL);
                        sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                        finalquery = OrgHierarchyHelper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                        countQuery = new StringBuilder();
                        countQuery.Append("Select Count(1) As TotalCount ");
                        count = sbsql.ToString();
                        iCountFrom = count.IndexOf("FROM");
                        orgHierarchyList = this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                        this.SetOrgHierarchyData(orgHierarchyList, iCountFrom, count, countQuery);
                        break;
                }
            }

            return objReturn;
        }

        /// <summary>
        /// OrgHierarchyDataList.
        /// </summary>
        /// <param name="objReturn">The request.</param>
        /// <param name="reader">Database reader.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="objCache">The cache.</param>
        /// <param name="configJson">Configurations.</param>
        /// <param name="connectionStringKeys">Connections strings.</param>
        private void CreateOrgHierarchyList(OrgHierarchyList objReturn, System.Data.Common.DbDataReader reader, string currentDate, LocalCache objCache, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            string tmp = string.Empty;
            string filler = string.Empty;
            string tmpResult = string.Empty;
            while (reader.Read())
            {
                OrganisationHierarchyListView objChild = new OrganisationHierarchyListView
                {
                    Entityid = Convert.ToString(reader["ENTITY_ID"]),
                    Level = objCache.GetUserTableName(Convert.ToInt64(reader["ENTITY_TABLE_ID"])),
                    Abbreviation = reader.GetString("ABBREVIATION"),
                    Name = reader.GetString("ABBREVIATION") + " - " + reader.GetString("LAST_NAME"),
                    LastName = Convert.ToString(reader["LAST_NAME"]),
                    Address1 = Convert.ToString(reader["ADDR1"]),
                    Address2 = Convert.ToString(reader["ADDR2"]),
                    City = Convert.ToString(reader["CITY"]),
                };
                objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(reader["STATE_ID"]), out _), ref tmp, ref tmpResult);
                if (tmp != string.Empty && tmpResult != string.Empty)
                {
                    filler = " - ";
                }

                objChild.State = tmp + filler + tmpResult;
                objChild.Zip = Convert.ToString(reader["ZIP_CODE"]);
                objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(reader["COUNTRY_CODE"]), out _), this.userLogin.ClientId);

                this.SetDateValues(objChild, reader, currentDate, configJson, connectionStringKeys);

                objChild.AddedByUser = Convert.ToString(reader["ADDED_BY_USER"]);
                objChild.UpdatedByUser = Convert.ToString(reader["UPDATED_BY_USER"]);
                if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_ADDED"])))
                {
                    objChild.AddDate = Conversion.ToDate(reader.GetString("DTTM_RCD_ADDED").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys, this.userLogin.AuthToken);
                }

                if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_LAST_UPD"])))
                {
                    objChild.UpdateDate = Conversion.ToDate(reader.GetString("DTTM_RCD_LAST_UPD").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys, this.userLogin.AuthToken);
                }

                objReturn.List.Add(objChild);
            }
        }

        /// <summary>
        /// SetDateValues.
        /// </summary>
        /// <param name="objChild">Child.</param>
        /// <param name="reader">Date reader.</param>
        /// <param name="currentDate">current Date.</param>
        /// <param name="configJson">config Json.</param>
        /// <param name="connectionStringKeys">connection StringKeys.</param>
        private void SetDateValues(OrganisationHierarchyListView objChild, System.Data.Common.DbDataReader reader, string currentDate, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])))
            {
                objChild.EffectiveDate = Conversion.ToDate(reader.GetString("EFFECTIVE_DATE").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys, this.userLogin.AuthToken);
            }

            if (!string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
            {
                objChild.ExpirationDate = Conversion.ToDate(reader.GetString("EXPIRATION_DATE").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys, this.userLogin.AuthToken);
            }

            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])) && !string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
            {
                objChild.IsActive = Convert.ToString((Convert.ToDateTime(objChild.EffectiveDate) <= Convert.ToDateTime(currentDate)) && (Convert.ToDateTime(objChild.ExpirationDate) >= Convert.ToDateTime(currentDate)) ? "Yes" : "No");
            }
            else
            {
                objChild.IsActive = "Yes";
            }
        }

        private string IsTableOrNode(string p_tableName, long p_lRowId, string nodeCategory, long entityId)
        {
            if (!string.IsNullOrEmpty(p_tableName) && p_tableName != "nothing")
            {
                this.Helper.SetEffectiveDate(p_tableName, p_lRowId);
            }

            if (string.IsNullOrEmpty(nodeCategory) && entityId > 0)
            {
                return OrgHierarchyHelper.GetCodeNameByCodeId(Convert.ToString(this.Helper.GetEntityTableId(this.connectionString, entityId.ToString())));
            }

            return nodeCategory;
        }

        /// <summary>
        /// OrgHierarchyElementRows.
        /// </summary>
        /// <param name="childTable">child Table.</param>
        /// <param name="sChildCodeID">Child CodeID.</param>
        /// <param name="isFromLookup">From Lookup.</param>
        /// <param name="allowedLevel">allowed Level.</param>
        /// <param name="configKeys">config Keys.</param>
        /// <param name="url">Uri.</param>
        /// <returns>OrgHierarchyElement rows.</returns>
        private List<OrgHierarchyElement> OrgHierarchyElementRows(DataTable childTable, string sChildCodeID, bool isFromLookup, int allowedLevel, IConfiguration configKeys, IUrlHelper url)
        {
            List<OrgHierarchyElement> rows = new List<OrgHierarchyElement>();
            if (childTable != null && childTable.Rows.Count > 0)
            {
                int nodeCatTableId = OrgHierarchyHelper.GetCodeTableId(sChildCodeID);
                rows = childTable.AsEnumerable().Select(row => new OrgHierarchyElement
                {
                    Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.clientId),
                    LastName = Conversion.ConvertObjToStr(row["LastName"]),
                    Abbreviation = Conversion.ConvertObjToStr(row["ABBREVIATION"]),
                    Text = Conversion.ConvertObjToStr(row["DISPLAY"]),
                    ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.clientId),
                    EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId),
                    SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                    Code = sChildCodeID,
                    Format = DataFormat.UX.ToString(),
                    Links = (Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) == 1012) ? new ChildLink() : GenericHelpers.GetChildLink(configKeys, url, Convert.ToInt32(Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.clientId)), this.isHttps),
                    State = new NodeState { Disabled = isFromLookup && allowedLevel != -1 && OrgHierarchyHelper.GetLevel(sChildCodeID) != allowedLevel },
                    Children = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) != 1012 && Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId,
                    Embedded = new OrganisationHierarchyDataChildren() { Items = (Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) != 1012) && Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId },
                }).ToList();
            }

            return rows;
        }

        /// <summary>
        /// SetOrgHierarchyData.
        /// </summary>
        /// <param name="iCountFrom">Count From.</param>
        /// <param name="count">count.</param>
        /// <param name="countQuery">count Query.</param>
        /// <param name="sortColumn">sort Column.</param>
        /// <param name="sortOrder">sort Order.</param>
        private void SetOrgHierarchyData(OrgHierarchyList objReturn, int iCountFrom, string count, StringBuilder countQuery, string sortColumn = null, string sortOrder = null)
        {
            if (iCountFrom >= 0)
            {
                count = count[iCountFrom..];
            }

            countQuery.Append(count);

            if (!string.IsNullOrEmpty(sortColumn))
            {
                if (string.Compare(sortOrder, "asc", true) == 0)
                {
                    objReturn.List = objReturn.List.OrderBy(o => sortColumn).ToList();
                }
                else
                {
                    objReturn.List = objReturn.List.OrderByDescending(o => sortColumn).ToList();
                }
            }

            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
        }
    }
}
