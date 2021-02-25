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
    using Newtonsoft.Json;
    using Conversion = Common.Conversion;

    /// <summary>
    /// OrganisationHierarchy helper class.
    /// </summary>
    /// <seealso cref="Claims.OrganisationHierarchyAPI.OrgHierarchy.IOrganisationHierarchy" />
    public class OrganisationHierarchy : IOrganisationHierarchy
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchy"/> class.
        /// </summary>
        public OrganisationHierarchy()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchy"/> class.
        /// </summary>
        /// <param name="objUserLogin"></param>
        /// <param name="isHttpsScheme"></param>
        public OrganisationHierarchy(UserLogin objUserLogin, bool isHttpsScheme)
        {
            this.userLogin = objUserLogin;
            this.isHttps = isHttpsScheme;
        }

        /// <summary>
        /// Gets or sets isHttps.
        /// </summary>
        private bool isHttps = false;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = default(UserLogin);

        /// <summary>
        /// Gets the helper.
        /// </summary>
        /// <value>
        /// The helper.
        /// </value>
        private OrgHierarchyHelper Helper { get => new OrgHierarchyHelper(this.userLogin); }

        /// <summary>
        /// The SQL parameters.
        /// </summary>
        private readonly Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
        
        /// <summary>
        /// is Bes Enabled.
        /// </summary>
        private bool isBesEnabled = default(bool);

        /// <summary>
        /// User id.
        /// </summary>
        private long userId = 0;

        /// <summary>
        /// Flag indicating error in processing.
        /// </summary>
        private bool isError = false;

        /// <summary>
        /// Database Type.
        /// </summary>
        private string sDBType = string.Empty;

        /// <summary>
        /// ClientId.
        /// </summary>
        private int clientId = default(int);

        /// <summary>
        /// The language code.
        /// </summary>
        private string languageCode;

        /// <summary>
        /// Filter by Effective Date status.
        /// </summary>
        private string sFilter = string.Empty;

        /// <summary>
        /// Row id.
        /// </summary>
        private long rowId = 0;

        /// <summary>
        /// Level of the Organization Hierarchy.
        /// </summary>
        private long lLevel = 0;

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
        /// Node category.
        /// </summary>
        private string sNodCat = string.Empty;

        /// <summary>
        /// sSQL Variable.
        /// </summary>
        private string sSQL = string.Empty;

        /// <summary>
        /// The claim.
        /// </summary>
        private const string CLAIM = "CLAIM";

        /// <summary>
        /// The event.
        /// </summary>
        private const string EVENT = "EVENT";

        /// <summary>
        /// The policy.
        /// </summary>
        private const string POLICY = "POLICY";

        /// <summary>
        /// Policy Enhanced.
        /// </summary>
        private const string POLICYENH = "POLICYENH";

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
        /// All levels of Organization Hierarchy.
        /// </summary>
        private const string ALL = "A";

        /// <summary>
        /// Gets the org hierarchy custom TreeView.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="p_sChkFilter">The p s CHK filter.</param>
        /// <param name="bLookup">if set to <c>true</c> [b lookup].</param>
        /// <param name="maximumNumberItem">The maximum number item.</param>
        /// <param name="userLogin">The user login.</param>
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
        /// <returns></returns>
        public CustomOrganizationHierarchy GetOrgHierarchyCustomTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, int entityid, string allowedLevel, string p_sChkFilter, bool bLookup, long maximumNumberItem, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default(long))
        {
            CustomOrganizationHierarchy objOrg = null;
            string sOrgHierarchy = string.Empty;
            int levelAllowed = -1;
            long rootLoadToLevel = default(long);
            try
            {
                this.lLevel = p_lLevel;
                this.eventDate = p_eventDate;
                this.claimDate = p_claimDate;
                this.policyDate = p_policyDate;
                this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
                this.userId = this.userLogin.objUser.UserId;
                this.clientId = this.userLogin.ClientId;
                this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;

                if (lSelectedId > 0 && sSelectedLevel != null)
                {
                    rootLoadToLevel = this.Helper.GetRoot(this.connectionString, sSelectedLevel, lSelectedId);
                }

                this.sqlParameters.Add("m_eventDate", this.eventDate);
                this.sqlParameters.Add("m_systemDate", this.systemDate);
                this.sqlParameters.Add("m_claimDate", this.claimDate);
                this.sqlParameters.Add("m_policyDate", this.policyDate);
                this.sqlParameters.Add("nodeId", nodeId);
                this.sFilter = p_sChkFilter;
                this.table = p_tableName;
                this.rowId = p_lRowId;
                this.sqlParameters.Add("p_lRowId", p_lRowId);
                this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                objOrg = this.Helper.OpenToThisLevelCustom(configKeys, url, entityid, p_lLevel, p_tableName, p_lRowId, bLookup, allowedLevel, maximumNumberItem, this.isHttps, rootLoadToLevel);
                return objOrg;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Update Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <param name="userLogin">the user login.</param>
        /// <returns>true/false.</returns>
        public bool UpdateCustomOrgHierarchySelectedNode(int entityId)
        {
            bool success = default(bool);
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            XmlElement objNewElem = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (entityId > 0)
                {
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
                            objNewElem = (XmlElement)objPrefXml.ImportNode(this.Helper.GetNewElement("CustomOrgView"), true);
                            objNewElem.SetAttribute("eid", entityId.ToString());
                            objElem.AppendChild(objNewElem);
                        }

                        sXml = objPrefXml.InnerXml;
                        this.Helper.UpdateUserPrefXML(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.UserId, sXml);
                        success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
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
            string sSql = string.Empty;
            string entity_id = string.Empty;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            try
            {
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
                        return objCustomOrganizationHierarchyList;
                    }
                }

                if (!string.IsNullOrEmpty(sXml))
                {
                    objElem = (XmlElement)objPrefXml.SelectSingleNode("//CustomOrgView");
                    if (objElem != null)
                    {
                        entity_id = objElem.GetAttribute("eid");
                    }
                }

                if (!string.IsNullOrEmpty(entity_id))
                {
                    objCustomOrganizationHierarchyList = new CustomOrganizationHierarchyList();
                    sSql = string.Format("SELECT ENTITY_ID, LAST_NAME, ABBREVIATION , SYSTEM_TABLE_NAME FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID WHERE ENTITY_ID <> 0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_ID IN ({0})", entity_id.TrimEnd(','));

                    using (DbReader reader = DbFactory.ExecuteReader(this.userLogin.objRiskmasterDatabase.ConnectionString, sSql))
                    {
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
                }

                return objCustomOrganizationHierarchyList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Delete Custom OrgHierarchy Selected Node.
        /// </summary>
        /// <param name="entityId">the entity id.</param>
        /// <param name="userLogin">the userlogin.</param>
        /// <returns>true/false.</returns>
        public bool DeleteCustomOrgHierarchySelectedNode(int entityId)
        {
            bool success = default(bool);
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (entityId > 0)
                {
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
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return success;
        }

        /// <summary>
        /// Fetches the results of Org Hierarchy Grid View search.
        /// </summary>
        /// <param name="configJson">the config json.</param>
        /// <param name="connectionStringKeys">the connectionStringKeys.</param>
        /// <param name="objCache">the objCache.</param>
        /// <param name="userlogin">the userlogin.</param>
        /// <param name="systemSettings">the systemSettings.</param>
        /// <param name="isOracleDatabase">the IsOracleDatabase.</param>
        /// <param name="entityId">the entity id.</param>
        /// <param name="p_sLookUp">the p_sLookUp.</param>
        /// <param name="cityName">the cityName.</param>
        /// <param name="stateId">the stateId.</param>
        /// <param name="zipCode">the zipCode.</param>
        /// <param name="recordId">the recordId.</param>
        /// <param name="start">the start.</param>
        /// <param name="sortOrder">the sort order.</param>
        /// <param name="objFilterData">the objFilterData.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        public async Task<OrgHierarchyList> GetOrgHierarchyGridView(IConfiguration configJson, ConnectionStrings connectionStringKeys, LocalCache objCache, SysSettings systemSettings, bool isOracleDatabase, string nodeCat, string p_sLookUp, string cityName, long stateId, string zipCode, long recordId, int start, int sortOrder, Dictionary<string, string> objFilterData, int pageSize)
        {
            bool isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
            string connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
            bool isCaseSensitive = false;
            string operatorExpresion = "=";
            string searchCriteria = p_sLookUp;
            bool isAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList();
            objReturn.List = new List<OrganisationHierarchyListView>();
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            try
            {
                if (searchCriteria.IndexOf("*", 0) > -1)
                {
                    operatorExpresion = "LIKE";
                    searchCriteria = searchCriteria.Replace("*", "%").Replace("%%", "%");
                }

                int entityId = this.Helper.GetCodeTableId(nodeCat);
                searchCriteria = searchCriteria.Replace("'", "''");
                cityName = cityName.Replace("'", "''");
                zipCode = zipCode.Replace("'", "''");
                string currentDate = DateTime.Now.ToString("MM/dd/yyyy");
                startIndex = ((start -1) * pageSize) + 1;
                endIndex = start * pageSize;

                if (isOracleDatabase)
                {
                    isCaseSensitive = systemSettings.OracleCaseIns != default(int) ? true : false;
                }

                if (isBesEnabled)
                {
                    isAdmin = this.Helper.GetGroupSecurity(connectionString, this.userLogin.UserId) == "<ALL>";
                }
                Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
                sbsql.AppendFormat(this.Helper.GetGridViewSQL(ref queryParamenters, entityId, recordId, operatorExpresion, searchCriteria, isCaseSensitive, isBesEnabled, isAdmin, cityName, stateId, zipCode, this.userLogin.UserId));

                sbsql.AppendFormat(this.Helper.GetFilterCriteria(connectionString, this.userLogin.ClientId, isOracleDatabase, systemSettings, objFilterData));

                string finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), this.Helper.GetOrgSortingOrder(sortOrder, systemSettings), startIndex, endIndex, isOracleDatabase);
                StringBuilder countQuery = new StringBuilder();
                countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                string count = sbsql.ToString();
                if (count.IndexOf("FROM") >= 0)
                {
                    count = count.Substring(count.IndexOf("FROM"));
                }

                countQuery.Append(count);
                objReturn.Total = Convert.ToInt64(DbFactory.ExecuteScalar(connectionString, countQuery.ToString(), queryParamenters));
                using (System.Data.Common.DbDataReader reader = await DbFactory.ExecuteReaderAsync(connectionString, finalquery, queryParamenters))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        objReturn.Errortext = Globalization.GetString("OrgHierarchyNoRecords", this.userLogin.ClientId, this.userLogin.objUser.NlsCode.ToString());
                        return objReturn;
                    }
                    else
                    {
                        bool isnull = false;
                        while (await reader.ReadAsync())
                        {
                            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
                            objChild.Entityid = Convert.ToString(reader["ENTITY_ID"]);
                            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(reader["ENTITY_TABLE_ID"]));
                            objChild.Abbreviation = reader.GetString("ABBREVIATION");
                            objChild.Name = reader.GetString("ABBREVIATION") + " - " + reader.GetString("LAST_NAME");
                            objChild.LastName = Convert.ToString(reader["LAST_NAME"]);
                            objChild.Address1 = Convert.ToString(reader["ADDR1"]);
                            objChild.Address2 = Convert.ToString(reader["ADDR2"]);
                            objChild.City = Convert.ToString(reader["CITY"]);
                            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(reader["STATE_ID"]), out isnull), ref tmp, ref tmpResult);
                            if (tmp != string.Empty && tmpResult != string.Empty)
                            {
                                filler = " - ";
                            }

                            objChild.State = tmp + filler + tmpResult;
                            objChild.Zip = Convert.ToString(reader["ZIP_CODE"]);
                            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(reader["COUNTRY_CODE"]), out isnull), this.userLogin.ClientId);

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])))
                            {
                                objChild.EffectiveDate = Conversion.ToDate(reader.GetString("EFFECTIVE_DATE").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
                            {
                                objChild.ExpirationDate = Conversion.ToDate(reader.GetString("EXPIRATION_DATE").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["EFFECTIVE_DATE"])) && !string.IsNullOrEmpty(Convert.ToString(reader["EXPIRATION_DATE"])))
                            {
                                objChild.IsActive = Convert.ToString((Convert.ToDateTime(objChild.EffectiveDate) <= Convert.ToDateTime(currentDate)) && (Convert.ToDateTime(objChild.ExpirationDate) >= Convert.ToDateTime(currentDate)) ? "Yes" : "No");
                            }
                            else
                            {
                                objChild.IsActive = "Yes";
                            }

                            objChild.AddedByUser = Convert.ToString(reader["ADDED_BY_USER"]);
                            objChild.UpdatedByUser = Convert.ToString(reader["UPDATED_BY_USER"]);
                            if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_ADDED"])))
                            {
                                objChild.AddDate = Conversion.ToDate(reader.GetString("DTTM_RCD_ADDED").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys);
                            }

                            if (!string.IsNullOrEmpty(Convert.ToString(reader["DTTM_RCD_LAST_UPD"])))
                            {
                                objChild.UpdateDate = Conversion.ToDate(reader.GetString("DTTM_RCD_LAST_UPD").Substring(0, 8), this.userLogin.objUser.NlsCode.ToString(), this.userLogin.ClientId, configJson, connectionStringKeys);
                            }

                            objReturn.List.Add(objChild);
                        }
                    }
                }

                return objReturn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the org hierarchy TreeView.
        /// </summary>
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
        public OrganisationHierarchyTree GetOrgHierarchyTreeView(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, string allowedLevel, string p_sOrgCat, string p_sChkFilter, bool bLookup, long m_OrgHierarchySettings, bool p_bLoadLevel = false, string p_tableName = "", bool p_bExpand = true, long p_lLevel = 0, long nodeId = 0, long p_lRowId = 0, string sSelectedLevel = "", string nodeCategory = "", string p_sParent = "", string p_eventDate = "", string p_claimDate = "", string p_policyDate = "", long lSelectedId = default(long))
        {
            OrganisationHierarchyTree objOrg = null;
            XmlNode objNod = null;
            string p_sErrorMessage = string.Empty;
            long rootLoadToLevel = default(long);
            try
            {
                this.lLevel = p_lLevel;
                this.eventDate = p_eventDate;
                this.claimDate = p_claimDate;
                this.policyDate = p_policyDate;
                this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
                this.userId = this.userLogin.objUser.UserId;
                this.clientId = this.userLogin.ClientId;
                this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;

                if (lSelectedId > 0 && sSelectedLevel != null)
                {
                    rootLoadToLevel = this.Helper.GetRoot(this.connectionString, sSelectedLevel, lSelectedId);
                }

                this.sqlParameters.Add("m_eventDate", this.eventDate);
                this.sqlParameters.Add("m_systemDate", this.systemDate);
                this.sqlParameters.Add("m_claimDate", this.claimDate);
                this.sqlParameters.Add("m_policyDate", this.policyDate);
                this.sqlParameters.Add("nodeId", nodeId);
                this.sFilter = p_sChkFilter;
                this.table = p_tableName;
                this.rowId = p_lRowId;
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
                    using (DataSet objDataSet = this.Helper.GetTreeNode(this.connectionString, this.sFilter, p_tableName, this.sqlParameters, this.clientId, this.systemDate, this.claimDate, this.eventDate, this.policyDate))
                    {
                        objOrg = this.Helper.MakeJSON(configKeys, format, objDataSet, nodeCategory, p_sErrorMessage, bLookup, allowedLevel, urlHelper, this.isHttps, rootLoadToLevel);
                    }
                }

                // if user wants to see Org Tree for the first time
                else if (string.IsNullOrEmpty(nodeCategory) && p_bExpand)
                {
                    string nodeCat = string.Empty;
                    if (this.Helper.GetOrgPreferenceXml(p_sOrgCat, p_bLoadLevel, out nodeCat) == 1)
                    {
                        this.sNodCat = nodeCat;
                        objOrg = this.Helper.OpenToThisLevel(configKeys, format, m_OrgHierarchySettings, this.sNodCat, p_lLevel, p_tableName, p_lRowId, bLookup, allowedLevel, urlHelper, this.sFilter, this.clientId, this.sqlParameters, this.systemDate, this.isHttps,  rootLoadToLevel);
                        objOrg.Links = this.Helper.NoNavigationPage(httpContextAccessor, configKeys);
                        return objOrg;
                    }
                    else
                    {
                        objOrg = this.Helper.OpenToThisLevel(configKeys, format, m_OrgHierarchySettings, "C", 1, p_tableName, p_lRowId, bLookup, allowedLevel, urlHelper, this.sFilter, this.clientId, this.sqlParameters, this.systemDate, this.isHttps, rootLoadToLevel);
                        objOrg.Links = this.Helper.NoNavigationPage(httpContextAccessor, configKeys);
                        return objOrg;
                    }
                }

                if (objNod != null)
                {
                    objNod.InnerText = this.sFilter;
                }
            }
            catch
            {
                throw;
            }

            objOrg.Links = this.Helper.NoNavigationPage(httpContextAccessor, configKeys);
            return objOrg;
        }

        /// <summary>
        /// Gets the org hierarchy search data.
        /// </summary>
        /// <param name="configKeys"></param>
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
        /// <returns></returns>
        public async Task<OrganisationHierarchyTree> GetOrgHierarchySearchData(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, string format, IUrlHelper urlHelper, long m_OrgHierarchySettings, SysSettings sysSettings, bool isOracleDatabase, string nodeCategory, string p_searchCriteria, string cityName, long stateId, string zipCode, string p_sChkFilter, long nodeId = 0, string treeNode = "", bool isLookup = false, long entityId = 0, string p_tableName = "", long p_lRowId = 0)
        {
            OrganisationHierarchyTree objOrg = null;
            bool isCaseSensitive = false;
            string searchCriteria, sSql = string.Empty;
            string operatorExpresion = string.Empty;
            bool isAdmin = false;
            try
            {
                Dictionary<string, object> sqlParameter = new Dictionary<string, object>();
                this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
                this.clientId = this.userLogin.ClientId;
                this.languageCode = this.userLogin.objUser.NlsCode.ToString();
                this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;

                searchCriteria = p_searchCriteria.Replace("'", "''");
                cityName.Replace("'", "''");
                zipCode.Replace("'", "''");

                operatorExpresion = "=";
                if (searchCriteria.IndexOf("*", 0) > -1)
                {
                    operatorExpresion = "LIKE";
                    searchCriteria = searchCriteria.Replace("*", "%").Replace("%%", "%");
                }

                this.lLevel = this.Helper.GetLevelForSearch(nodeCategory);
                this.userId = this.userLogin.UserId;
                this.table = p_tableName;
                this.rowId = p_lRowId;

                bool effDateFilter = p_sChkFilter == "1" ? true : false;

                if (p_tableName != string.Empty & p_tableName != null & p_tableName != "nothing")
                {
                    this.Helper.SetEffectiveDate(p_tableName, p_lRowId);
                }

                if (string.IsNullOrEmpty(nodeCategory) && entityId > 0)
                {
                    nodeCategory = this.Helper.GetCodeNameByCodeId(Convert.ToString(this.Helper.GetEntityTableId(this.connectionString, entityId.ToString())));
                }

                if (this.isBesEnabled)
                {
                    isAdmin = this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>";
                }

                if (!string.IsNullOrEmpty(nodeCategory))
                {
                    // look for case sensitiveness in case of Oracle database
                    if (isOracleDatabase)
                    {
                        isCaseSensitive = sysSettings.OracleCaseIns != default(int) ? true : false;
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
                    objOrg.Links = this.Helper.NoNavigationPage(httpContextAccessor, configKeys);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objOrg;
        }

        /// <summary>
        /// Get OrgHierarchy Children.
        /// </summary>
        /// <param name="configKeys">the config keys.</param>
        /// <param name="url">the url helper.</param>
        /// <param name="userLogin">the user login.</param>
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
        public async Task<List<OrgHierarchyElement>> GetOrgHierarchyChildren(IConfiguration configKeys, IHttpContextAccessor httpContextAccessor, IUrlHelper url, bool isFromLookup, string chkFilter, int iParentID = 0, int allowedLevel = -1, long rowId = 0, string tablename = "", string claimDate = "", string eventDate = "", string policyDate = "")
        {
            string sChildCodeID = string.Empty;
            string sTempConcinnateString = string.Empty;
            bool isAdmin = false;
            int nodeCatTableId = 1012;
            int userID = this.userLogin.UserId;
            DataTable childTable = null;
            List<int> orgList = new List<int> { 1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012 };
            List<OrgHierarchyElement> rows = new List<OrgHierarchyElement>();
            try
            {
                this.sFilter = chkFilter;
                this.table = tablename;
                this.rowId = rowId;
                this.claimDate = claimDate;
                this.eventDate = eventDate;
                this.policyDate = policyDate;
                this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
                this.isBesEnabled = this.userLogin.objRiskmasterDatabase.OrgSecFlag;
                this.userId = this.userLogin.UserId;
                this.Helper.SetEffectiveDate(this.table, this.rowId);

                if (this.isBesEnabled)
                {
                    this.sqlParameters.Add("p_sUserId", this.userId);
                    isAdmin = this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>";
                }

                if (DbFactory.IsOracleDatabase(this.connectionString))
                {
                    sTempConcinnateString = "|| '-' ||";
                }
                else
                {
                    sTempConcinnateString = "+ '-' +";
                }

                // if user has clicked on one of the org tree node
                if (iParentID != 0)
                {
                    switch (this.Helper.GetCodeNameByCodeId(Convert.ToString(this.Helper.GetEntityTableIdenfier(iParentID))))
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

                if (childTable != null && childTable.Rows.Count > 0)
                {
                    nodeCatTableId = this.Helper.GetCodeTableId(sChildCodeID);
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
                        State = new NodeState { Disabled = (isFromLookup && allowedLevel != -1 && this.Helper.GetLevel(sChildCodeID) != allowedLevel) ? true : false },
                        Children = (Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) == 1012) ? false : Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId,
                        Embedded = new OrganisationHierarchyDataChildren() { Items = (Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) == 1012) ? false : Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId },
                    }).ToList();
                }

                return rows;
            }
            catch
            {
                throw;
            }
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
        /// <returns>the object of OrgHierarchyList.</returns>
        public async Task<OrgHierarchyList> GetOrgHierarchyListByLevel(LocalCache localCache, SysSettings systemSettings, bool isOracleDatabase, long entityId, string p_sLookUp, string cityName, long stateId, string zipCode, int start, Dictionary<string, string> objFilterData, string sortColumn, string sortOrder, int pageSize)
        {
            string sSQL = string.Empty;
            bool isCaseSensitive = false;
            string operatorExpresion = "=";
            string searchCriteria = p_sLookUp;
            string sSqlAdmin = string.Empty;
            bool isAdmin = false;
            OrgHierarchyList objReturn = new OrgHierarchyList();
            objReturn.List = new List<OrganisationHierarchyListView>();
            long startIndex;
            long endIndex;
            StringBuilder sbsql = new StringBuilder();
            string sTempCode = string.Empty;
            string sEntitySql = string.Empty;
            string nodeCategory = string.Empty;
            string finalquery = string.Empty;
            StringBuilder countQuery = new StringBuilder();
            int iCountFrom = 0;
            string count = string.Empty;
            string orderByClause = string.Empty;
            try
            {
                this.connectionString = this.userLogin.objRiskmasterDatabase.ConnectionString;
                this.clientId = this.userLogin.ClientId;
                this.userId = this.userLogin.UserId;
                this.languageCode = this.userLogin.objUser.NlsCode.ToString();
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
                    isCaseSensitive = systemSettings.OracleCaseIns != default(int) ? true : false;
                }

                // start: case when user comes from advance search screen.
                if (entityId > 0)
                {
                    sTempCode = Convert.ToString(this.Helper.GetEntityTableId(this.connectionString, entityId.ToString()));
                    nodeCategory = this.Helper.GetCodeNameByCodeId(sTempCode);
                }

                // end
                orderByClause = "ORDER BY CID";
                if (this.isBesEnabled)
                {
                    isAdmin = this.Helper.GetGroupSecurity(this.connectionString, this.userId) == "<ALL>";
                }

                if (!string.IsNullOrEmpty(nodeCategory))
                {
                    // look for case sensitiveness in case of Oracle database
                    if (isOracleDatabase)
                    {
                        isCaseSensitive = systemSettings.OracleCaseIns != default(int) ? true : false;
                    }

                    switch (nodeCategory.ToUpper())
                    {
                        case CLIENT:
                            sSQL = this.Helper.GetGridViewClientSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);

                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case COMPANY:
                            sSQL = this.Helper.GetGridViewCompanySQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case OPERATION:

                            sSQL = this.Helper.GetGridViewOperationSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case REGION:
                            sSQL = this.Helper.GetGridViewRegionSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("SELECT COUNT(1) AS TOTALCOUNT ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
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

                            break;

                        case DIVISION:
                            sSQL = this.Helper.GetGridViewDivisionSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case LOCATION:
                            sSQL = this.Helper.GetGridViewLocationSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case FACILITY:
                            sSQL = this.Helper.GetGridViewFacilitySQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");
                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;

                        case DEPARTMENT:
                            sSQL = this.Helper.GetGridViewDepartmentSQL(entityId, operatorExpresion, nodeCategory, searchCriteria, cityName, stateId, zipCode, isCaseSensitive, this.isBesEnabled, isAdmin, this.userId);
                            sbsql.AppendFormat(sSQL);
                            sbsql.AppendFormat(this.Helper.GetFilterCriteria(this.connectionString, this.clientId, isOracleDatabase, systemSettings, objFilterData));
                            finalquery = this.Helper.GetPagingSQL(sbsql.ToString(), orderByClause, startIndex, endIndex, isOracleDatabase);
                            countQuery = new StringBuilder();
                            countQuery.AppendFormat("Select Count(1) As TotalCount ");
                            count = sbsql.ToString();
                            iCountFrom = count.IndexOf("FROM");

                            if (iCountFrom >= 0)
                            {
                                count = count.Substring(iCountFrom);
                            }

                            countQuery.Append(count);
                            objReturn = await this.Helper.GetGridJSONbyName(finalquery, nodeCategory, entityId, localCache);
                            objReturn.Total = objReturn.List != null ? objReturn.List.Count : 0;
                            break;
                    }
                }

                return objReturn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
