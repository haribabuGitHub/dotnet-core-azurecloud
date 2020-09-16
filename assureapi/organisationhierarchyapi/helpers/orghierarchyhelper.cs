// <copyright file="orghierarchyhelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.Security;
    using Claims.Settings;
    using Ganss.XSS;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;

    /// <summary>
    /// OrgHierarchy Helper class.
    /// </summary>
    public class OrgHierarchyHelper
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyHelper"/> class.
        /// </summary>
        /// <param name="userLogin"></param>
        public OrgHierarchyHelper(UserLogin userLogin)
        {
            this.connectionString = userLogin.objRiskmasterDatabase.ConnectionString;
            this.userId = userLogin.objUser.UserId;
            this.clientId = userLogin.ClientId;
            this.isBesEnabled = userLogin.objRiskmasterDatabase.OrgSecFlag;
            this.languageCode = userLogin.objUser.NlsCode.ToString();
        }

        /// <summary>
        /// The SQL parameters.
        /// </summary>
        private readonly Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

        /// <summary>
        /// The language code.
        /// </summary>
        private string languageCode = string.Empty;

        /// <summary>
        /// No entity.
        /// </summary>
        private const string NOENTITY = "no entity";

        /// <summary>
        /// is Bes Enabled.
        /// </summary>
        private bool isBesEnabled = default(bool);

        /// <summary>
        /// User id.
        /// </summary>
        private long userId = 0;

        /// <summary>
        /// The object document.
        /// </summary>
        private XmlDocument objXDoc;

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
        /// Array of entity table id.
        /// </summary>
        private string[] arrTableEntId = { "1005", "1006", "1007", "1008", "1009", "1010", "1011", "1012" };

        /// <summary>
        /// Connection object.
        /// </summary>
        private DbConnection objConn = null;

        /// <summary>
        /// Command Object.
        /// </summary>
        private DbCommand objCommand = null;

        /// <summary>
        /// Parameter object.
        /// </summary>
        private DbParameter objParam = null;

        /// <summary>
        /// Maps the sort order.
        /// </summary>
        /// <param name="sortColumn">The s sort column.</param>
        /// <param name="sortOrder">The s sort order.</param>
        /// <returns>The sort order integer.</returns>
        internal string MapSortOrder(string sortColumn, string sortOrder)
        {
            string returnValue = "0";
            if (sortOrder.Equals("ASC", StringComparison.InvariantCultureIgnoreCase))
            {
                switch (sortColumn)
                {
                    // Ascending order
                    case "entityid":
                        returnValue = "1";
                        break;
                    case "level":
                        returnValue = "2";
                        break;
                    case "abbreviation":
                        returnValue = "3";
                        break;
                    case "name":
                        returnValue = "4";
                        break;
                    case "address1":
                    case "addr1":
                        returnValue = "5";
                        break;
                    case "address2":
                    case "addr2":
                        returnValue = "6";
                        break;
                    case "city":
                        returnValue = "7";
                        break;
                    case "state":
                        returnValue = "8";
                        break;
                    case "zip":
                        returnValue = "9";
                        break;
                    case "country":
                        returnValue = "10";
                        break;
                    case "isactive":
                        returnValue = "11";
                        break;
                    case "effectivedate":
                        returnValue = "12";
                        break;
                    case "expirationdate":
                        returnValue = "13";
                        break;
                    case "addedbyuser":
                        returnValue = "14";
                        break;
                    case "updatedbyuser":
                        returnValue = "15";
                        break;
                    case "dttmrcdadded":
                    case "adddate":
                        returnValue = "16";
                        break;
                    case "dttmrcdlastupd":
                    case "updatedate":
                        returnValue = "17";
                        break;
                }
            }
            else
            {
                // Descending order
                switch (sortColumn)
                {
                    case "entityid":
                        returnValue = "18";
                        break;
                    case "level":
                        returnValue = "19";
                        break;
                    case "abbreviation":
                        returnValue = "20";
                        break;
                    case "name":
                        returnValue = "21";
                        break;
                    case "addr1":
                        returnValue = "22";
                        break;
                    case "addr2":
                        returnValue = "23";
                        break;
                    case "city":
                        returnValue = "24";
                        break;
                    case "state":
                        returnValue = "25";
                        break;
                    case "zip":
                        returnValue = "26";
                        break;
                    case "country":
                        returnValue = "27";
                        break;
                    case "isactive":
                        returnValue = "28";
                        break;
                    case "effectivedate":
                        returnValue = "29";
                        break;
                    case "expirationdate":
                        returnValue = "30";
                        break;
                    case "addedbyuser":
                        returnValue = "31";
                        break;
                    case "updatedbyuser":
                        returnValue = "32";
                        break;
                    case "dttmrcdadded":
                    case "adddate":
                        returnValue = "33";
                        break;
                    case "dttmrcdlastupd":
                    case "updatedate":
                        returnValue = "34";
                        break;
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Method to create clone of selected node.
        /// </summary>
        /// <param name="userLogin">the user login.</param>
        /// <param name="p_bCloneMultipleLevels">Is Cloning needs to be done at multiple levels?.</param>
        /// <param name="p_lDesiredCloningLevel">Desired cloning level.</param>
        /// <param name="p_lSelectedLevelId">Selected Level id.</param>
        /// <param name="p_sUserName">User Name.</param>
        /// <param name="p_sPassword">Password.</param>
        /// <param name="p_sDsnName">DSN Name.</param>
        /// <param name="p_sConnectionString">Connection String.</param>
        /// <returns>the XmlDocument.</returns>
        internal XmlDocument CreateClone(UserLogin userLogin, bool p_bCloneMultipleLevels, long p_lDesiredCloningLevel, long p_lSelectedLevelId, string p_sUserName, string p_sPassword, string p_sDsnName, string p_sConnectionString)
        {
            long lNextTableID = 0;
            long lTableID = 0;
            XmlDocument objXMLOut = null;
            string sSQL = string.Empty;
            string sConnString = string.Empty;
            try
            {
                sConnString = userLogin.objRiskmasterDatabase.ConnectionString;
                lTableID = this.GetEntityTableId(sConnString, p_lSelectedLevelId.ToString());
                if (p_bCloneMultipleLevels == false)
                {
                    p_lDesiredCloningLevel = lTableID + 1;
                }

                for (int i = 1; i <= (p_lDesiredCloningLevel - lTableID); i++)
                {
                    lNextTableID = lTableID + i;

                    objXMLOut = new XmlDocument();

                    if (p_lSelectedLevelId != 0)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objXMLOut;
        }

        /// <summary>
        /// Sets the filter data.
        /// </summary>
        /// <param name="filterString">The filter string.</param>
        /// <param name="request">The request.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <param name="filterData">The filter data.</param>
        /// <param name="gridState">State of the grid.</param>
        /// <param name="sortColumn">The sort column.</param>
        /// <param name="sortOrder">The sort order.</param>
        internal void SetFilterData(string filterString, HttpRequest request, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys, Dictionary<string, string> filterData, string gridState, ref string sortColumn, ref string sortOrder)
        {
            List<string> filterColumns = new List<string>();
            filterColumns = filterString.Split(",").ToList();
            string value = string.Empty;

            // Fill out the filter pair(filter key and filter data)
            foreach (var filterPair in filterColumns)
            {
                if (request.Query.Any(x => x.Key.ToLower() == filterPair.ToLower()))
                {
                    string key = request.Query.Where(x => x.Key.ToLower() == filterPair.ToLower()).FirstOrDefault().Key;
                    value = request.Query.Where(x => x.Key.ToLower() == filterPair.ToLower()).FirstOrDefault().Value;
                    if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                    {
                        if (key.Contains("create_Date"))
                        {
                            filterData.Add(key, Conversion.GetUIDate(value, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionStringKeys));
                        }
                        else
                        {
                            filterData.Add(key, value);
                        }
                    }
                }
            }

            // fill out the sorting pair(sort column and sort order)
            foreach (var sortPair in request.Query.Where(x => x.Key.Contains("_sort")))
            {
                if (!string.IsNullOrEmpty(sortPair.Value.ToString()))
                {
                    if (sortPair.Value.ToString().StartsWith("-"))
                    {
                        sortColumn = sortPair.Value.ToString().Substring(1, sortPair.Value.ToString().Length - 1);
                        sortOrder = "Desc";
                    }
                    else
                    {
                        sortColumn = sortPair.Value.ToString().Substring(1, sortPair.Value.ToString().Length - 1);
                        sortOrder = "Asc";
                    }
                }
            }

            if (string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(gridState))
            {
                State model = JsonConvert.DeserializeObject<State>(gridState);
                Column column = model.Columns.FirstOrDefault(x => x.Sort != null && x.Sort.Priority != null);
                if (column != null)
                {
                    sortColumn = column.Name;
                    sortOrder = column.Sort.Direction.ToString();
                }
            }
        }

        /// <summary>
        /// Gets the query strings.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="includeHtmlFragment">if set to <c>true</c> [include HTML fragment].</param>
        /// <returns></returns>
        internal Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.Cast<string>().ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() :
                objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get Query String.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="key">key.</param>
        /// <returns>string.</returns>
        internal string GetQueryString(HttpRequest request, string key)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            var queryStrings = request.Query;
            if (queryStrings == null)
            {
                return string.Empty;
            }

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
            {
                return string.Empty;
            }

            return objHtmlSanitizer.Sanitize(match.Value);
        }

        /// <summary>
        /// Formats the response.
        /// </summary>
        /// <param name="userlogin">The userlogin.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="orgHierarchyList">The org hierarchy list.</param>
        /// <param name="start">The start.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns></returns>
        internal OrganisationHierarchyData FormatResponse(UserLogin userlogin, IHttpContextAccessor urlHelper, Dictionary<string, string> requestParams, OrgHierarchyList orgHierarchyList, int start, IConfiguration configuration, int pageSize)
        {
            ListOrganisationHierarchy orgHierarchy = this.FormatResponse(orgHierarchyList);
            OrganisationHierarchyData objOrganisationHierarchyData = new OrganisationHierarchyData();
            objOrganisationHierarchyData.Embedded = orgHierarchy;
            objOrganisationHierarchyData.Errortext = orgHierarchyList.Errortext;
            if (orgHierarchyList.List.Count > 0)
            {
                objOrganisationHierarchyData.Links = this.GetNavigationLinks(requestParams, start, pageSize, urlHelper, orgHierarchyList.Total, configuration);
            }
            else
            {
                objOrganisationHierarchyData.Links = this.NoNavigationPage(urlHelper, configuration);
            }

            objOrganisationHierarchyData.OrgLevelList = this.GetOrgLevelList(userlogin.objRiskmasterDatabase.ConnectionString);

            return objOrganisationHierarchyData;
        }

        /// <summary>
        /// No record found method.
        /// </summary>
        /// <param name="userlogin"></param>
        /// <param name="objOrganisationHierarchyData"></param>
        /// <param name="orgHierarchyList"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        internal void NoRecord(UserLogin userlogin, OrganisationHierarchyData objOrganisationHierarchyData, OrgHierarchyList orgHierarchyList, int start, int pageSize, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            objOrganisationHierarchyData.Errortext = orgHierarchyList.Errortext;
            objOrganisationHierarchyData.OrgLevelList = this.GetOrgLevelList(userlogin.objRiskmasterDatabase.ConnectionString);
            objOrganisationHierarchyData.Links = this.NoNavigationPage(httpContextAccessor, configuration);
            objOrganisationHierarchyData.Embedded = new ListOrganisationHierarchy();
        }

        /// <summary>
        /// Noes the data found response.
        /// </summary>
        /// <returns></returns>
        internal OrganisationHierarchyTree NoDataFoundResponse(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            OrganisationHierarchyTree objOrganizationHierarchy = new OrganisationHierarchyTree();
            objOrganizationHierarchy.Embedded = new OrganizationHierarchy();
            objOrganizationHierarchy.Links = this.NoNavigationPage(httpContextAccessor, configuration);
            objOrganizationHierarchy.OrgLevelList = this.GetOrgLevelList(this.connectionString);
            return objOrganizationHierarchy;
        }

        /// <summary>
        /// Formats the response.
        /// </summary>
        /// <param name="orgHierarchyList">The org hierarchy list.</param>
        /// <returns></returns>
        internal ListOrganisationHierarchy FormatResponse(OrgHierarchyList orgHierarchyList)
        {
            ListOrganisationHierarchy listOrgHierarchy = new ListOrganisationHierarchy();
            listOrgHierarchy.OrgHierarchy = orgHierarchyList.List;
            return listOrgHierarchy;
        }

        /// <summary>
        /// Method to get tree node.
        /// </summary>
        /// <param name="connString">Connection String.</param>
        /// <param name="sFilter">Filter.</param>
        /// <param name="tableName">Table Name.</param>
        /// <param name="sqlParameters">SQL Parameters.</param>
        /// <param name="iClientId">Client Id.</param>
        /// <param name="systemDate">System Date.</param>
        /// <param name="claimDate">Claim Date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>The dataset.</returns>
        internal DataSet GetTreeNode(string connString, string sFilter, string tableName, Dictionary<string, object> sqlParameters, int iClientId, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            StringBuilder objBuildSQL = null;
            DataSet ds = null;
            try
            {
                objBuildSQL.Append(@"SELECT DISTINCT B.LAST_NAME,B.ABBREVIATION,B.ENTITY_ID FROM  ENTITY B WHERE B.PARENT_EID= ~nodeId~ AND B.DELETED_FLAG=0 ");
                if (string.Compare(sFilter, "1", true) == 0)
                {
                    objBuildSQL.Append(this.GetTriggerSQL("B", tableName, systemDate, claimDate, eventDate, policyDate));
                }

                objBuildSQL.Append(" ORDER BY B.LAST_NAME");
                ds = DbFactory.ExecuteDataSet(connString, objBuildSQL.ToString(), sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return user pref xml.
        /// </summary>
        /// <param name="connstring">Conn String.</param>
        /// <param name="userID">User Id Parameter.</param>
        /// <returns>returns string xml user preference.</returns>
        internal string GetUserPrefXml(string connstring, long userID)
        {
            try
            {
                this.sSQL = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + userID;
                return Convert.ToString(DbFactory.ExecuteScalar(connstring, this.sSQL));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to delete user preference xml.
        /// </summary>
        /// <param name="connstring">Connection String.</param>
        /// <param name="userID">User ID.</param>
        internal void DeleteUserPrefXML(string connstring, long userID)
        {
            try
            {
                this.sSQL = "DELETE FROM USER_PREF_XML WHERE USER_ID=" + userID;
                DbFactory.ExecuteNonQuery(connstring, this.sSQL);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to update user pref xml.
        /// </summary>
        /// <param name="connstring">Conn string.</param>
        /// <param name="userID">User id.</param>
        internal void UpdateUserPrefXML(string connstring, long userID, string xml)
        {
            try
            {
                using (this.objConn = DbFactory.GetDbConnection(connstring))
                {
                    this.objConn.Open();
                    using (this.objCommand = this.objConn.CreateCommand())
                    {
                        this.sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + userID;
                        this.objCommand.Parameters.Clear();
                        this.objParam = this.objCommand.CreateParameter();
                        this.objParam.Direction = ParameterDirection.Input;
                        this.objParam.Value = xml;
                        this.objParam.ParameterName = "PXML";
                        this.objParam.SourceColumn = "PREF_XML";
                        this.objCommand.Parameters.Add(this.objParam);
                        this.objCommand.CommandText = this.sSQL;
                        this.objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to insert user pref xml.
        /// </summary>
        /// <param name="connstring">Conn string.</param>
        /// <param name="xml">Xml.</param>
        /// <param name="userID">User ID.</param>
        internal void InsertUserPrefXML(string connstring, string xml, long userID)
        {
            try
            {
                using (this.objConn = DbFactory.GetDbConnection(connstring))
                {
                    this.objConn.Open();
                    using (this.objCommand = this.objConn.CreateCommand())
                    {
                        this.sSQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + userID + ", ~PXML~)";
                        this.objCommand.Parameters.Clear();
                        this.objParam = this.objCommand.CreateParameter();
                        this.objParam.Direction = ParameterDirection.Input;
                        this.objParam.Value = xml;
                        this.objParam.ParameterName = "PXML";
                        this.objParam.SourceColumn = "PREF_XML";
                        this.objCommand.Parameters.Add(this.objParam);
                        this.objCommand.CommandText = this.sSQL;
                        this.objCommand.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return the tree level wise data.
        /// </summary>
        /// <param name="connString">Connection string.</param>
        /// <param name="nodCat">Nod Cat.</param>
        /// <param name="isBesEnabled">Is Bes Enabled Flag.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="tableName">Table Name.</param>
        /// <param name="filter">Filter.</param>
        /// <param name="systemDate">System Date.</param>
        /// <param name="claimDate">Claim Date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy date.</param>
        /// <param name="iClientId">Client Id.</param>
        /// <param name="sqlParameters">Sql parameters.</param>
        /// <returns>datatset.</returns>
        internal DataSet GetTreeLevelWiseData(string connString, string nodCat, bool isBesEnabled, long userId, string tableName, string filter, string systemDate, string claimDate, string eventDate, string policyDate, int iClientId, Dictionary<string, object> sqlParameters)
        {
            try
            {
                this.sSQL = "SELECT ENTITY_ID, LAST_NAME LastName, ABBREVIATION , PARENT_EID ,ENTITY_TABLE_ID , SYSTEM_TABLE_NAME" +
                    " FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID" +
                    " WHERE ENTITY_ID<>0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_TABLE_ID IN (";
                int iLevel = this.GetLevel(nodCat);
                for (int count = 0; count < iLevel; count++)
                {
                    this.sSQL = this.sSQL + this.arrTableEntId[count];
                    if (count != iLevel - 1)
                    {
                        this.sSQL = this.sSQL + ",";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + ")";
                    }
                }

                if (isBesEnabled)
                {
                    string sCountEntityMap = string.Empty;
                    string sBesQuery = "SELECT COUNT(ENTITY_ID) FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND GROUP_MAP.DELETED_FLAG = 0 AND ORG_SECURITY_USER.USER_ID= " + userId;
                    sCountEntityMap = Convert.ToString(DbFactory.ExecuteScalar(connString, sBesQuery));
                    if (Conversion.ConvertStrToInteger(sCountEntityMap) > 1)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userId + ")";
                    }
                }

                if (string.Compare(filter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL(string.Empty, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                DataSet ds = DbFactory.ExecuteDataSet(connString, this.sSQL, sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the tree level wise data custom.
        /// </summary>
        /// <param name="entityTableid">The entity tableid.</param>
        /// <param name="connString">The connection string.</param>
        /// <param name="isBesEnabled">if set to <c>true</c> [is bes enabled].</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="filter">The filter.</param>
        /// <param name="systemDate">The system date.</param>
        /// <param name="claimDate">The claim date.</param>
        /// <param name="eventDate">The event date.</param>
        /// <param name="policyDate">The policy date.</param>
        /// <param name="iClientId">The i client identifier.</param>
        /// <param name="sqlParameters">The SQL parameters.</param>
        /// <returns></returns>
        internal DataSet GetTreeLevelWiseDataCustom(int entityTableid, string connString, bool isBesEnabled, long userId, string tableName, string filter, string systemDate, string claimDate, string eventDate, string policyDate, int iClientId, Dictionary<string, object> sqlParameters)
        {
            try
            {
                this.sSQL = "SELECT ENTITY_ID, LAST_NAME LastName, ABBREVIATION , PARENT_EID ,ENTITY_TABLE_ID , SYSTEM_TABLE_NAME" +
                    " FROM ENTITY JOIN GLOSSARY ON ENTITY.ENTITY_TABLE_ID = GLOSSARY.TABLE_ID" +
                    " WHERE ENTITY_ID<>0 AND ENTITY.DELETED_FLAG<>-1 AND ENTITY_TABLE_ID between " + (entityTableid + 1) + " and 1012";

                if (isBesEnabled)
                {
                    string sCountEntityMap = string.Empty;
                    string sBesQuery = "SELECT COUNT(ENTITY_ID) FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND GROUP_MAP.DELETED_FLAG = 0 AND ORG_SECURITY_USER.USER_ID= " + userId;
                    sCountEntityMap = Convert.ToString(DbFactory.ExecuteScalar(connString, sBesQuery));
                    if (Conversion.ConvertStrToInteger(sCountEntityMap) > 1)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userId + ")";
                    }
                }

                if (string.Compare(filter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL(string.Empty, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                DataSet ds = DbFactory.ExecuteDataSet(connString, this.sSQL, sqlParameters, iClientId);
                return ds;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to Fetch Group Security.
        /// </summary>
        /// <param name="connStirng">Connection String.</param>
        /// <param name="userId">UserId.</param>
        /// <returns>the string value.</returns>
        internal string GetGroupSecurity(string connStirng, long userId)
        {
            try
            {
                const string V = "SELECT GROUP_ENTITIES FROM ORG_SECURITY INNER JOIN GROUP_MAP ON ORG_SECURITY.GROUP_ID = GROUP_MAP.SUPER_GROUP_ID INNER JOIN ORG_SECURITY_USER ON GROUP_MAP.GROUP_ID = ORG_SECURITY_USER.GROUP_ID WHERE USER_ID = ";
                this.sSQL = V + userId;
                return Convert.ToString(DbFactory.ExecuteScalar(connStirng, this.sSQL, this.sqlParameters));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to fetch child nodes by parent id.
        /// </summary>
        /// <param name="connString">Connection string.</param>
        /// <param name="sFilter">Filter.</param>
        /// <param name="tableName">Table Name.</param>
        /// <param name="isBesEnabled">Bes Enabled.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userId">UserId.</param>
        /// <param name="tempConcinnateString">Temp Concatenate variable.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim Date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>data table.</returns>
        internal DataTable GetChildNodesByParent(string connString, string sFilter, string tableName, bool isBesEnabled, bool isAdmin, long userId, string tempConcinnateString, string systemDate, string claimDate, string eventDate, string policyDate, Dictionary<string, object> sqlParameters)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B.ENTITY_TABLE_ID,B.LAST_NAME LastName,B.ABBREVIATION,ABBREVIATION " + tempConcinnateString + " LAST_NAME DISPLAY,B.ENTITY_ID, PARENT_EID, ENTITY_TABLE_ID,'' SYSTEM_TABLE_NAME "
                                      + "FROM  ENTITY B WHERE B.PARENT_EID= ~p_iParentId~ "
                                      + " AND B.DELETED_FLAG=0";

                if (string.Compare(sFilter, "1", true) == 0)
                {
                    this.sSQL = this.sSQL + this.GetTriggerSQL("B", tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userId + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY B.ABBREVIATION";
                DataTable childTable = DbFactory.ExecuteDataSet(connString, this.sSQL, sqlParameters, 0).Tables[0];
                return childTable;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Method to return SQL for client level.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for client.</returns>
        internal string GetOrgClientLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY H WHERE H.ENTITY_TABLE_ID=1005 AND H.DELETED_FLAG=0 AND H.ENTITY_ID>0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (H.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR H.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(H.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(H.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for company level .
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for company.</returns>
        internal string GetOrgCompanyLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME," +
                                 "H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY G,ENTITY H WHERE G.ENTITY_TABLE_ID=1006 AND " +
                                 "G.PARENT_EID=H.ENTITY_ID AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND " +
                                 "H.DELETED_FLAG=0 AND G.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (G.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR G.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(G.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(G.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for Opeartion level .
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for opeartion.</returns>
        internal string GetOrgOpeartionLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME," +
                                 "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                 "FROM ENTITY F,ENTITY G,ENTITY H WHERE F.ENTITY_TABLE_ID=1007 AND F.PARENT_EID=G.ENTITY_ID AND " +
                                 "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND " +
                                 "F.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (F.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR F.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(F.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(F.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for Region level .
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for region.</returns>
        internal string GetOrgRegionLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB," +
                                    "F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB, " +
                                    "G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB, " +
                                    "H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                    "FROM ENTITY E,ENTITY F,ENTITY G,ENTITY H " +
                                    "WHERE E.ENTITY_TABLE_ID=1008 AND E.PARENT_EID=F.ENTITY_ID  AND " +
                                    "F.PARENT_EID=G.ENTITY_ID  AND G.PARENT_EID=H.ENTITY_ID  AND " +
                                    "H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 " +
                                    "AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                    "AND E.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (E.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR E.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(E.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(E.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for division level.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for division.</returns>
        internal string GetOrgDivisionLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME,E.ENTITY_ID RID, " +
                                  "E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID, " +
                                  "G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB " +
                                  "FROM ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                  "D.ENTITY_TABLE_ID=1009 AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                  "F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND D.ENTITY_ID>0 AND " +
                                  "E.ENTITY_ID>0 AND F.ENTITY_ID>0 AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND H.DELETED_FLAG=0 " +
                                  "AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (D.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR D.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(D.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(D.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for location level.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for location.</returns>
        internal string GetOrgLocationLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB," +
                                "E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB, G.LAST_NAME CO_NAME," +
                                "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY C,ENTITY D," +
                                "ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE C.ENTITY_TABLE_ID=1010 AND C.PARENT_EID=D.ENTITY_ID AND " +
                                "D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND " +
                                "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND " +
                                "E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND " +
                                "G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (C.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR C.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(C.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(C.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for facility level.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for facility.</returns>
        internal string GetOrgFacilityLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION C_AB," +
                               "D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME," +
                               "F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID," +
                               "H.ABBREVIATION L_AB FROM ENTITY B,ENTITY C,ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                               "B.ENTITY_TABLE_ID=1011 AND B.PARENT_EID=C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND " +
                               "E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND " +
                               "G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND H.DELETED_FLAG=0" +
                               " AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (B.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR B.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(B.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID,B.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return SQL for department level.
        /// </summary>
        /// <param name="entityId">entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Insensititve Flag.</param>
        /// <param name="nodeCategory">Nod Category.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="treeNode">Tree node.</param>
        /// <param name="nodeId">Node.</param>
        /// <param name="effDateFilter">Chk filter.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <param name="tableName">table name.</param>
        /// <param name="systemDate">System date.</param>
        /// <param name="claimDate">Claim date.</param>
        /// <param name="eventDate">Event Date.</param>
        /// <param name="policyDate">Policy Date.</param>
        /// <returns>SQL for department.</returns>
        internal string GetOrgDepartmentLevelSQL(Dictionary<string, object> sqlParameter, long entityId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, string nodeCategory, string cityName, long stateId, string zipCode, string treeNode, long nodeId, bool effDateFilter, bool isBesEnabled, bool isAdmin, long userIdentifier, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B1.LAST_NAME DT_NAME,B1.ENTITY_ID DTID,B1.ABBREVIATION DT_AB,B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB," +
                                "C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,E.LAST_NAME R_NAME," +
                                "E.ENTITY_ID RID,E.ABBREVIATION R_AB,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,G.LAST_NAME CO_NAME,G.ENTITY_ID COID," +
                                "G.ABBREVIATION CO_AB,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB FROM ENTITY B1,ENTITY B,ENTITY C," +
                                "ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE B1.ENTITY_TABLE_ID=1012 AND B1.PARENT_EID=B.ENTITY_ID AND " +
                                "B.PARENT_EID= C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                "F.PARENT_EID= G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND " +
                                "D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND B1.ENTITY_ID>0 AND  H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                "AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0 AND B1.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (B1.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR B1.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria);
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B1.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(B1.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                        sqlParameter.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(sqlParameter, cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (nodeId != 0)
                {
                    this.sSQL = this.GetSqlForLevel(this.sSQL, treeNode, nodeId);
                }

                if (effDateFilter)
                {
                    this.sSQL = this.AppendDateTriggerSql(this.sSQL, nodeCategory, tableName, systemDate, claimDate, eventDate, policyDate);
                }

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }

                this.sSQL = this.sSQL + " ORDER BY H.ENTITY_ID,G.ENTITY_ID,F.ENTITY_ID,E.ENTITY_ID,D.ENTITY_ID,C.ENTITY_ID,B.ENTITY_ID,B1.ENTITY_ID";
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return grid view sql.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="recordId">Record id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="searchCriteria">Search.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip.</param>
        /// <param name="userIdentifier">User id.</param>
        /// <returns>Returns grid view sql.</returns>
        internal string GetGridViewSQL(ref Dictionary<string, object> queryParamenters, int entityId, long recordId, string operatorExpresion, string searchCriteria, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, string cityName, long stateId, string zipCode, long userIdentifier)
        {
            try
            {
                if (entityId != 0)
                {
                    if (!string.IsNullOrEmpty(searchCriteria))
                    {
                        if (!isCaseSensitive)
                        {
                            if (entityId != 1012)
                            {
                                this.sSQL = "SELECT ENTITY_ID,ENTITY_TABLE_ID,ABBREVIATION,LAST_NAME,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + entityId + " AND DELETED_FLAG = 0  AND (ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")"; // ORDER BY ABBREVIATION";
                                if (recordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + recordId;
                                }
                            }
                            else
                            {
                                this.sSQL = "SELECT A.*,B.ENTITY_TABLE_ID,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + entityId + " AND B.DELETED_FLAG = 0  AND (B.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR B.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")"; // ORDER BY B.ABBREVIATION";

                                if (recordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + recordId;
                                }
                            }

                            queryParamenters.Add("SEARCHCRITERIA", searchCriteria);
                        }
                        else
                        {
                            if (entityId != 1012)
                            {
                                this.sSQL = "SELECT ENTITY_ID,ENTITY_TABLE_ID,ABBREVIATION,LAST_NAME,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + entityId + " AND DELETED_FLAG = 0  AND (UPPER(ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")"; // ORDER BY ABBREVIATION";
                                if (recordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + recordId;
                                }
                            }
                            else
                            {
                                this.sSQL = "SELECT A.*,B.ENTITY_TABLE_ID,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + entityId + " AND B.DELETED_FLAG = 0  AND (UPPER(B.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(B.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")"; // ORDER BY B.ABBREVIATION";
                                if (recordId > 0)
                                {
                                    this.sSQL = this.sSQL + " AND ENTITY_ID = " + recordId;
                                }
                            }

                            queryParamenters.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                        }
                    }
                    else
                    {
                        int levelId;
                        if (entityId != 1012)
                        {
                            switch (entityId)
                            {
                                case 1005:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + entityId + " AND DELETED_FLAG = 0 ";
                                    break;
                                case 1006:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG=0" + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))");
                                    }

                                    break;
                                case 1007:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT  ENTITY_ID FROM (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))";
                                    break;
                                case 1008:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))";
                                    break;
                                case 1009:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))))";
                                    break;
                                case 1010:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))))";
                                    break;
                                case 1011:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                    levelId = this.GetListLevel(entityId);
                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                    for (int count = 0; count < levelId; count++)
                                    {
                                        this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                    }

                                    this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 ))))))";
                                    break;
                                default:
                                    this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE ENTITY_TABLE_ID=" + entityId + " AND DELETED_FLAG = 0 ";
                                    break;
                            }// end switch case

                            if (recordId > 0)
                            {
                                this.sSQL = this.sSQL + " AND ENTITY_ID = " + recordId;
                            }
                        }
                        else
                        {
                            if (recordId > 0)
                            {
                                this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=" + entityId + " AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL)"; // ORDER BY B.ABBREVIATION";RMA-26345
                                this.sSQL = this.sSQL + "AND DEPARTMENT_EID=" + recordId;
                            }
                            else
                            {
                                this.sSQL = "SELECT ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 " + "AND ENTITY_TABLE_ID IN (";
                                levelId = this.GetListLevel(entityId);
                                for (int count = 0; count < levelId; count++)
                                {
                                    this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : ")) T ");
                                }

                                this.sSQL = this.sSQL + "WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (";

                                for (int count = 0; count < levelId; count++)
                                {
                                    this.sSQL = this.sSQL + this.arrTableEntId[count] + (count != levelId - 1 ? "," : "))) T1 ");
                                }

                                this.sSQL = this.sSQL + "WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010,1011)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010,1011))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009,1010))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008,1009))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM (SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008)) T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007,1008))) T1 WHERE T1.PARENT_EID IN (SELECT ENTITY_ID FROM ( SELECT PARENT_EID, ENTITY_ID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ( SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY WHERE DELETED_FLAG= 0 AND ENTITY_TABLE_ID IN (1005,1006,1007) )  T WHERE T.PARENT_EID IN (SELECT ENTITY_ID FROM ENTITY WHERE DELETED_FLAG = 0 AND ENTITY_TABLE_ID IN (1005,1006,1007))) T1  WHERE T1.PARENT_EID IN  (SELECT  ENTITY_ID FROM  (SELECT ENTITY_ID,PARENT_EID,ABBREVIATION,LAST_NAME,ENTITY_TABLE_ID,ADDR1,ADDR2,CITY,STATE_ID,COUNTRY_CODE,ZIP_CODE,DELETED_FLAG, EFFECTIVE_DATE, EXPIRATION_DATE, ADDED_BY_USER, UPDATED_BY_USER, DTTM_RCD_ADDED, DTTM_RCD_LAST_UPD FROM ENTITY  WHERE ENTITY_TABLE_ID IN (1005,1006)AND DELETED_FLAG = 0 ) t where t.PARENT_EID in  (SELECT ENTITY_ID FROM ENTITY WHERE ENTITY_TABLE_ID IN (1005,1006) AND DELETED_FLAG = 0 )))))))";
                            }
                        }
                    }
                }

                // If user has selected "ALL" option
                else
                {
                    {
                        if (!isCaseSensitive)
                        {
                            this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=1012 AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL) AND (B.ABBREVIATION " + operatorExpresion + "~SEARCHCRITERIA~" + " OR B.LAST_NAME " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                            queryParamenters.Add("SEARCHCRITERIA", searchCriteria);
                        }
                        else
                        {
                            this.sSQL = "SELECT A.*,B.ABBREVIATION,B.LAST_NAME,B.ENTITY_ID,B.ENTITY_TABLE_ID,B.ADDR1,B.ADDR2,B.CITY,B.STATE_ID,B.COUNTRY_CODE,B.ZIP_CODE,B.DELETED_FLAG, B.EFFECTIVE_DATE, B.EXPIRATION_DATE, B.ADDED_BY_USER, B.UPDATED_BY_USER, B.DTTM_RCD_ADDED, B.DTTM_RCD_LAST_UPD FROM ORG_HIERARCHY A INNER JOIN ENTITY B ON A.DEPARTMENT_EID = B.ENTITY_ID WHERE B.ENTITY_TABLE_ID=1012 AND (B.DELETED_FLAG = 0 OR B.DELETED_FLAG IS NULL) AND (UPPER(B.ABBREVIATION) " + operatorExpresion + "~SEARCHCRITERIA~" + " OR UPPER(B.LAST_NAME) " + operatorExpresion + "~SEARCHCRITERIA~" + ")";
                            queryParamenters.Add("SEARCHCRITERIA", searchCriteria.ToUpper());
                        }
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(queryParamenters, cityName, stateId, zipCode, "GRID_VIEW", isCaseSensitive);
                if (this.sSQL.Contains("B.ABBREVIATION"))
                {
                    if (isBesEnabled && !isAdmin)
                    {
                        this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                    }
                }
                else
                {
                    if (isBesEnabled && !isAdmin)
                    {
                        this.sSQL = this.sSQL + " AND ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                    }
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return client level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for client level for grid view.</returns>
        internal string GetGridViewClientSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY H WHERE H.ENTITY_TABLE_ID=1005 AND H.DELETED_FLAG=0 AND H.ENTITY_ID>0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (H.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR H.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(H.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(H.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND H.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return company level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for company level for grid view.</returns>
        internal string GetGridViewCompanySQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME," +
                                "H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY G,ENTITY H WHERE G.ENTITY_TABLE_ID=1006 AND " +
                                "G.PARENT_EID=H.ENTITY_ID AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND " +
                                "H.DELETED_FLAG=0 AND G.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (G.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR G.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(G.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(G.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND G.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return operation level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for operation level for grid view.</returns>
        internal string GetGridViewOperationSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME," +
                              "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                              "FROM ENTITY F,ENTITY G,ENTITY H WHERE F.ENTITY_TABLE_ID=1007 AND F.PARENT_EID=G.ENTITY_ID AND " +
                              "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND " +
                              "F.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (F.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR F.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(F.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(F.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND F.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return region level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for region level for grid view.</returns>
        internal string GetGridViewRegionSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE, " +
                                    "F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE, " +
                                    "G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE, " +
                                    "H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                                    "FROM ENTITY E,ENTITY F,ENTITY G,ENTITY H " +
                                    "WHERE E.ENTITY_TABLE_ID=1008 AND E.PARENT_EID=F.ENTITY_ID  AND " +
                                    "F.PARENT_EID=G.ENTITY_ID  AND G.PARENT_EID=H.ENTITY_ID  AND " +
                                    "H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 " +
                                    "AND H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                                    "AND E.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (E.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR E.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(E.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(E.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND E.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return division level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for divison level for grid view.</returns>
        internal string GetGridViewDivisionSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME,E.ENTITY_ID RID, " +
                                    "E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID, " +
                                    "G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE " +
                                    "FROM ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                    "D.ENTITY_TABLE_ID=1009 AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                                    "F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND D.ENTITY_ID>0 AND " +
                                    "E.ENTITY_ID>0 AND F.ENTITY_ID>0 AND G.ENTITY_ID>0 AND H.ENTITY_ID>0 AND H.DELETED_FLAG=0 " +
                                    "AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 ";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (D.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR D.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(D.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(D.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND D.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return location level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for location level for grid view.</returns>
        internal string GetGridViewLocationSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE, " +
                               "E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE, G.LAST_NAME CO_NAME, " +
                               "G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY C,ENTITY D, " +
                               "ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE C.ENTITY_TABLE_ID=1010 AND C.PARENT_EID=D.ENTITY_ID AND " +
                               "D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND " +
                               "G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND " +
                               "E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND H.DELETED_FLAG=0 AND " +
                               "G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (isCaseSensitive == false)
                    {
                        this.sSQL = this.sSQL + " AND (C.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR C.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(C.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(C.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND C.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return facility level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for facility level for grid view.</returns>
        internal string GetGridViewFacilitySQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,B.ENTITY_TABLE_ID F_ETBL,B.ADDR1 F_ADDR1,B.ADDR2 F_ADDR2,B.CITY F_CITY,B.STATE_ID F_STATE,B.COUNTRY_CODE F_COUNTRY,B.ZIP_CODE F_ZIP,B.DELETED_FLAG F_ACTIVE,C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE," +
                                "D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME,E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME," +
                                "F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID,G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID," +
                                "H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY B,ENTITY C,ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE " +
                                "B.ENTITY_TABLE_ID=1011 AND B.PARENT_EID=C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND " +
                                "E.PARENT_EID=F.ENTITY_ID AND F.PARENT_EID=G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND " +
                                "G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND H.DELETED_FLAG=0" +
                                " AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (B.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR B.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(B.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);
                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND B.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to return department level sql for grid view.
        /// </summary>
        /// <param name="entityId">Entity id.</param>
        /// <param name="operatorExpresion">Operator.</param>
        /// <param name="nodeCategory">Nod category.</param>
        /// <param name="searchCriteria">Search text.</param>
        /// <param name="cityName">City.</param>
        /// <param name="stateId">State.</param>
        /// <param name="zipCode">Zip Code.</param>
        /// <param name="isCaseSensitive">Case Sensitive flag.</param>
        /// <param name="isBesEnabled">Bes Enabled flag.</param>
        /// <param name="isAdmin">Admin flag.</param>
        /// <param name="userIdentifier">Userid.</param>
        /// <returns>sql for department level for grid view.</returns>
        internal string GetGridViewDepartmentSQL(long entityId, string operatorExpresion, string nodeCategory, string searchCriteria, string cityName, long stateId, string zipCode, bool isCaseSensitive, bool isBesEnabled, bool isAdmin, long userIdentifier)
        {
            try
            {
                this.sSQL = "SELECT DISTINCT B1.LAST_NAME DT_NAME,B1.ENTITY_ID DTID,B1.ABBREVIATION DT_AB,B1.ENTITY_TABLE_ID DT_ETBL,B1.ADDR1 DT_ADDR1,B1.ADDR2 DT_ADDR2,B1.CITY DT_CITY,B1.STATE_ID DT_STATE,B1.COUNTRY_CODE DT_COUNTRY,B1.ZIP_CODE DT_ZIP,B1.DELETED_FLAG DT_ACTIVE,B.LAST_NAME F_NAME,B.ENTITY_ID FID,B.ABBREVIATION F_AB,B.ENTITY_TABLE_ID F_ETBL,B.ADDR1 F_ADDR1,B.ADDR2 F_ADDR2,B.CITY F_CITY,B.STATE_ID F_STATE,B.COUNTRY_CODE F_COUNTRY,B.ZIP_CODE F_ZIP,B.DELETED_FLAG F_ACTIVE," +
                               "C.LAST_NAME L_NAME,C.ENTITY_ID LID,C.ABBREVIATION L_AB,C.ENTITY_TABLE_ID L_ETBL,C.ADDR1 L_ADDR1,C.ADDR2 L_ADDR2,C.CITY L_CITY,C.STATE_ID L_STATE,C.COUNTRY_CODE L_COUNTRY,C.ZIP_CODE L_ZIP,C.DELETED_FLAG L_ACTIVE,D.LAST_NAME D_NAME,D.ENTITY_ID DID,D.ABBREVIATION D_AB,D.ENTITY_TABLE_ID D_ETBL,D.ADDR1 D_ADDR1,D.ADDR2 D_ADDR2,D.CITY D_CITY,D.STATE_ID D_STATE,D.COUNTRY_CODE D_COUNTRY,D.ZIP_CODE D_ZIP,D.DELETED_FLAG D_ACTIVE,E.LAST_NAME R_NAME," +
                               "E.ENTITY_ID RID,E.ABBREVIATION R_AB,E.ENTITY_TABLE_ID R_ETBL,E.ADDR1 R_ADDR1,E.ADDR2 R_ADDR2,E.CITY R_CITY,E.STATE_ID R_STATE,E.COUNTRY_CODE R_COUNTRY,E.ZIP_CODE R_ZIP,E.DELETED_FLAG R_ACTIVE,F.LAST_NAME O_NAME,F.ENTITY_ID OID,F.ABBREVIATION O_AB,F.ENTITY_TABLE_ID O_ETBL,F.ADDR1 O_ADDR1,F.ADDR2 O_ADDR2,F.CITY O_CITY,F.STATE_ID O_STATE,F.COUNTRY_CODE O_COUNTRY,F.ZIP_CODE O_ZIP,F.DELETED_FLAG O_ACTIVE,G.LAST_NAME CO_NAME,G.ENTITY_ID COID," +
                               "G.ABBREVIATION CO_AB,G.ENTITY_TABLE_ID CO_ETBL,G.ADDR1 CO_ADDR1,G.ADDR2 CO_ADDR2,G.CITY CO_CITY,G.STATE_ID CO_STATE,G.COUNTRY_CODE CO_COUNTRY,G.ZIP_CODE CO_ZIP,G.DELETED_FLAG CO_ACTIVE,H.LAST_NAME C_NAME,H.ENTITY_ID CID,H.ABBREVIATION C_AB,H.ENTITY_TABLE_ID C_ETBL,H.ADDR1 C_ADDR1,H.ADDR2 C_ADDR2,H.CITY C_CITY,H.STATE_ID C_STATE,H.COUNTRY_CODE C_COUNTRY,H.ZIP_CODE C_ZIP,H.DELETED_FLAG C_ACTIVE FROM ENTITY B1,ENTITY B,ENTITY C," +
                               "ENTITY D,ENTITY E,ENTITY F,ENTITY G,ENTITY H WHERE B1.ENTITY_TABLE_ID=1012 AND B1.PARENT_EID=B.ENTITY_ID AND " +
                               "B.PARENT_EID= C.ENTITY_ID AND C.PARENT_EID=D.ENTITY_ID AND D.PARENT_EID=E.ENTITY_ID AND E.PARENT_EID=F.ENTITY_ID AND " +
                               "F.PARENT_EID= G.ENTITY_ID AND G.PARENT_EID=H.ENTITY_ID AND H.ENTITY_ID>0 AND G.ENTITY_ID>0 AND F.ENTITY_ID>0 AND E.ENTITY_ID>0 AND " +
                               "D.ENTITY_ID>0 AND C.ENTITY_ID>0 AND B.ENTITY_ID>0 AND B1.ENTITY_ID>0 AND  H.DELETED_FLAG=0 AND G.DELETED_FLAG=0 AND F.DELETED_FLAG=0 " +
                               "AND E.DELETED_FLAG=0 AND D.DELETED_FLAG=0 AND C.DELETED_FLAG=0 AND B.DELETED_FLAG=0 AND B1.DELETED_FLAG=0";

                if (entityId != 0)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID = " + entityId;
                }

                if (!string.IsNullOrEmpty(searchCriteria))
                {
                    if (!isCaseSensitive)
                    {
                        this.sSQL = this.sSQL + " AND (B1.ABBREVIATION " + operatorExpresion + " '" + searchCriteria + "' OR B1.LAST_NAME " + operatorExpresion + " '" + searchCriteria + "')";
                    }
                    else
                    {
                        this.sSQL = this.sSQL + " AND (UPPER(B1.ABBREVIATION) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "' OR UPPER(B1.LAST_NAME) " + operatorExpresion + " '" + searchCriteria.ToUpper() + "')";
                    }
                }

                this.sSQL = this.sSQL + this.AddAdditionalFilter(cityName, stateId, zipCode, nodeCategory.ToUpper(), isCaseSensitive);

                if (isBesEnabled && !isAdmin)
                {
                    this.sSQL = this.sSQL + " AND B1.ENTITY_ID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID= " + userIdentifier + ")";
                }
            }
            catch
            {
                throw;
            }

            return this.sSQL;
        }

        /// <summary>
        /// Method to fetch the client id .
        /// </summary>
        /// <param name="sConnString">Connection string.</param>
        /// <param name="p_sSelectedLevel">Selected level.</param>
        /// <param name="lSelectedId">selected id(entity id).</param>
        /// <returns>long value.</returns>
        internal long GetRoot(string sConnString, string p_sSelectedLevel, long lSelectedId)
        {
            string sSQL = string.Empty;
            long sRoot = default(long);
            try
            {
                if (p_sSelectedLevel != string.Empty)
                {
                    switch (p_sSelectedLevel.ToUpper())
                    {
                        case CLIENT:
                            sSQL = "SELECT ENTITY_ID FROM ENTITY C WHERE C.ENTITY_ID = " + lSelectedId;
                            break;

                        case COMPANY:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID = " + lSelectedId;
                            break;

                        case OPERATION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID = " + lSelectedId;
                            break;

                        case REGION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID = " + lSelectedId;
                            break;

                        case DIVISION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID = " + lSelectedId;
                            break;

                        case LOCATION:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID = " + lSelectedId;
                            break;

                        case FACILITY:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L,ENTITY F WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID=F.PARENT_EID AND F.ENTITY_ID = " + lSelectedId;
                            break;

                        case DEPARTMENT:
                            sSQL = "SELECT C.ENTITY_ID FROM ENTITY C,ENTITY CO,ENTITY OP,ENTITY R,ENTITY D,ENTITY L,ENTITY F,ENTITY DT WHERE C.ENTITY_ID=CO.PARENT_EID AND CO.ENTITY_ID=OP.PARENT_EID AND OP.ENTITY_ID=R.PARENT_EID AND R.ENTITY_ID=D.PARENT_EID AND D.ENTITY_ID=L.PARENT_EID AND L.ENTITY_ID=F.PARENT_EID AND F.ENTITY_ID=DT.PARENT_EID AND DT.ENTITY_ID = " + lSelectedId;
                            break;
                    }

                    if (!string.IsNullOrEmpty(sSQL))
                    {
                        sRoot = Conversion.ConvertObjToInt64(DbFactory.ExecuteScalar(sConnString, sSQL), 0);
                    }
                }
            }
            catch
            {
                throw;
            }

            return sRoot;
        }

        /// <summary>
        /// Method to add filter criteria.
        /// </summary>
        /// <param name="filterData">filter data.</param>
        /// <returns>the string value.</returns>
        internal string GetFilterCriteria(string m_sConnectionString, int clientId, bool isOracleDatabase, SysSettings systemSettings, Dictionary<string, string> filterData)
        {
            string sSql = string.Empty;
            string sIds = string.Empty;
            DbReader odbreader = null;
            int caseSensitive = 0;
            caseSensitive = systemSettings.OracleCaseIns;
            if (object.ReferenceEquals(filterData, null))
            {
                return string.Empty;
            }

            if (filterData.Count.Equals(default(int)))
            {
                return string.Empty;
            }

            if (isOracleDatabase && caseSensitive != 0)
            {
                return string.Format(" AND {0}", string.Join(" AND ", filterData.Select(item =>
                {
                    if (string.Compare(item.Key.ToUpper(), "ABBREVIATION", true) == 0)
                    {
                        return string.Format(" UPPER(ABBREVIATION) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "NAME", true) == 0)
                    {
                        return string.Format(" ( UPPER(ABBREVIATION) LIKE '%{0}%' OR UPPER(LAST_NAME) LIKE '%{1}%' ) ", item.Value.ToUpper(), item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "LEVEL", true) == 0)
                    {
                        odbreader = null;
                        sSql = string.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE TABLE_ID BETWEEN 1005 AND 1012 AND Upper(SYSTEM_TABLE_NAME) LIKE '{0}'", item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";
                        return string.Format(" UPPER(ENTITY_TABLE_ID) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDRESS1", true) == 0 || string.Compare(item.Key.ToUpper(), "ADDR1", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR1) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDRESS2", true) == 0 || string.Compare(item.Key.ToUpper(), "ADDR2", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR2) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "CITY", true) == 0)
                    {
                        return string.Format(" UPPER(CITY) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "STATE", true) == 0)
                    {
                        sSql = string.Format(@"SELECT STATE_ROW_ID FROM STATES WHERE UPPER(STATE_ID) LIKE '%{0}%' OR UPPER(STATE_NAME) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["STATE_ROW_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        if (!string.IsNullOrEmpty(sIds))
                        {
                            sIds = "(" + sIds + ")";
                            return string.Format(" UPPER(STATE_ID) IN {0} ", sIds.ToUpper());
                        }

                        return " UPPER(STATE_ID) = -1 ";
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ZIP", true) == 0)
                    {
                        return string.Format(" UPPER(ZIP_CODE) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "COUNTRY", true) == 0)
                    {
                        sSql = string.Format(@"SELECT CODE_ID FROM CODES_TEXT WHERE UPPER(SHORT_CODE) LIKE '%{0}%' OR UPPER(CODE_DESC) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        sIds = "(" + sIds + ")";
                        return string.Format(" UPPER(COUNTRY_CODE) IN {0} ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ISACTIVE", true) == 0)
                    {
                        if (string.Compare(item.Value.ToUpper(), "YES", true) > 0)
                        {
                            return string.Format(" (DELETED_FLAG = {0} OR DELETED_FLAG IS NULL) ", 0);
                        }
                        else
                        {
                            return string.Format(" DELETED_FLAG = {0} ", -1);
                        }
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(UPDATED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(ADDED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_LAST_UPD) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_ADDED) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else
                    {
                        return string.Format(" UPPER({0}) LIKE '%{1}%'", item.Key, item.Value.ToUpper());
                    }
                })));
            }
            else
            {
                return string.Format(" AND {0}", string.Join(" AND ", filterData.Select(item =>
                {
                    if (string.Compare(item.Key.ToUpper(), "ABBREVIATION", true) == 0)
                    {
                        return string.Format(" UPPER(ABBREVIATION) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "NAME", true) == 0)
                    {
                        return string.Format(" ( UPPER(ABBREVIATION) LIKE '%{0}%' OR UPPER(LAST_NAME) LIKE '%{1}%' ) ", item.Value.ToUpper(), item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "LEVEL", true) == 0)
                    {
                        string stableIds = string.Empty;
                        odbreader = null;
                        sSql = string.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE TABLE_ID BETWEEN 1005 AND 1012 AND Upper(SYSTEM_TABLE_NAME) LIKE '{0}'", item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        return string.Format(" UPPER(ENTITY_TABLE_ID) LIKE '%{0}%' ", stableIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDRESS1", true) == 0 || string.Compare(item.Key.ToUpper(), "ADDR1", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR1) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDRESS2", true) == 0 || string.Compare(item.Key.ToUpper(), "ADDR2", true) == 0)
                    {
                        return string.Format(" UPPER(ADDR2) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "CITY", true) == 0)
                    {
                        return string.Format(" UPPER(CITY) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "STATE", true) == 0)
                    {
                        sSql = string.Format(@"SELECT STATE_ROW_ID FROM STATES WHERE UPPER(STATE_ID) LIKE '%{0}%' OR UPPER(STATE_NAME) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["STATE_ROW_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        if (!string.IsNullOrEmpty(sIds))
                        {
                            sIds = "(" + sIds + ")";
                            return string.Format(" UPPER(STATE_ID) IN {0} ", sIds.ToUpper());
                        }

                        return " UPPER(STATE_ID) = -1 ";
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ZIP", true) == 0)
                    {
                        return string.Format(" UPPER(ZIP_CODE) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "COUNTRY", true) == 0)
                    {
                        sSql = string.Format(@"SELECT CODE_ID FROM CODES_TEXT WHERE UPPER(SHORT_CODE) LIKE '%{0}%' OR UPPER(CODE_DESC) LIKE '%{1}%'", item.Value.ToUpper(), item.Value.ToUpper());
                        odbreader = DbFactory.ExecuteReader(m_sConnectionString, sSql);
                        while (odbreader.Read())
                        {
                            sIds = sIds + odbreader["TABLE_ID"].ToString() + ",";
                        }

                        sIds = sIds.TrimEnd(',');
                        return string.Format(" UPPER(COUNTRY_CODE) LIKE '%{0}%' ", sIds.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ISACTIVE", true) == 0)
                    {
                        if (string.Compare(item.Value.ToUpper(), "YES", true) > 0)
                        {
                            return string.Format(" (DELETED_FLAG LIKE '%{0}%' OR DELETED_FLAG IS NULL)", 0);
                        }
                        else
                        {
                            return string.Format(" DELETED_FLAG LIKE '%{0}%' ", -1);
                        }
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(UPDATED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDEDBYUSER", true) == 0)
                    {
                        return string.Format(" UPPER(ADDED_BY_USER) LIKE '%{0}%' ", item.Value.ToUpper());
                    }
                    else if (string.Compare(item.Key.ToUpper(), "UPDATEDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_LAST_UPD) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else if (string.Compare(item.Key.ToUpper(), "ADDDATE", true) == 0)
                    {
                        return string.Format(" UPPER(DTTM_RCD_ADDED) LIKE '%{0}%' ", DateTime.ParseExact(item.Value, "MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyyMMdd"));
                    }
                    else
                    {
                        return string.Format("{0} LIKE '%{1}%'", item.Key, item.Value);
                    }
                })));
            }
        }

        /// <summary>
        /// Method to add query for pagination.
        /// </summary>
        /// <param name="selectClause">sleect clause.</param>
        /// <param name="orderByClause">order by clause.</param>
        /// <param name="startIndex">start index.</param>
        /// <param name="endIndex">end index.</param>
        /// <returns>the string value.</returns>
        internal string GetPagingSQL(string selectClause, string orderByClause, long startIndex, long endIndex, bool isOracleDatabase)
        {
            StringBuilder returnValue = new StringBuilder();
            if (isOracleDatabase)
            {
                returnValue.AppendFormat("SELECT * FROM ( SELECT ROWNUM RCOUNT, A.* FROM ( ")
                    .Append(selectClause)
                    .Append(orderByClause)
                    .AppendFormat(") A ) WHERE RCOUNT BETWEEN {0} AND {1}", startIndex, endIndex);
            }
            else
            {
                returnValue.AppendFormat("SELECT * FROM (SELECT ROW_NUMBER()  OVER ({0}) AS RCount,", orderByClause)
                    .Append("* FROM (")
                    .Append(selectClause)
                    .AppendFormat(") AS ROWRESULTS) A WHERE RCOUNT BETWEEN {0} AND {1}", startIndex, endIndex);
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Get Grid Json for all level.
        /// </summary>
        /// <param name="s_sql">sql string.</param>
        /// <param name="p_sNodcat">Node Category.</param>
        /// <param name="entityId">entity id.</param>
        /// <param name="objCache">the objCache.</param>
        /// <returns>the object of OrgHierarchyList.</returns>
        internal async Task<OrgHierarchyList> GetGridJSONbyName(string s_sql, string p_sNodcat, long entityId, LocalCache objCache)
        {
            OrgHierarchyList objReturn = new OrgHierarchyList();
            try
            {
                using (System.Data.Common.DbDataReader oDbReader = await DbFactory.ExecuteReaderAsync(this.connectionString, s_sql))
                {
                    if (oDbReader == null || !oDbReader.HasRows)
                    {
                        // to show the error message, no data found
                        p_sNodcat = string.Empty; // to get records by saved selected node in user pref xml
                        this.sNodCat = p_sNodcat;
                        int iResult = this.GetOrgPreferenceXml(p_sNodcat, false);
                        objReturn.Errortext = Globalization.GetString("OrgHierarchyNoSearch", this.clientId, this.languageCode);
                        return objReturn;
                    }
                    else
                    {
                        while (await oDbReader.ReadAsync())
                        {
                            switch (p_sNodcat)
                            {
                                case CLIENT:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                    }

                                    break;
                                case COMPANY:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                    }

                                    break;
                                case OPERATION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                    }

                                    break;
                                case REGION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                    }

                                    break;
                                case DIVISION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                    }

                                    break;
                                case LOCATION:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                    }

                                    break;
                                case FACILITY:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddFacilityData(oDbReader, objCache));
                                    }

                                    break;
                                case DEPARTMENT:
                                case ALL:
                                    {
                                        objReturn.List = new List<OrganisationHierarchyListView>();
                                        objReturn.List.Add(this.AddClientData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddCompanyData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddOperationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddRegionData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDivisonData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddLocationData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddFacilityData(oDbReader, objCache));
                                        objReturn.List.Add(this.AddDepartmentData(oDbReader, objCache));
                                    }

                                    break;
                            }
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
        /// Fetches the level of the Org Hierarchy.
        /// </summary>
        /// <param name="nodeCategory">Level.</param>
        /// <returns>Level depending upon the given parameter.</returns>
        internal int GetLevel(string nodeCategory)
        {
            switch (nodeCategory.ToUpper())
            {
                case CLIENT:
                    return 1;
                case COMPANY:
                    return 2;
                case OPERATION:
                    return 3;
                case REGION:
                    return 4;
                case DIVISION:
                    return 5;
                case LOCATION:
                    return 6;
                case FACILITY:
                    return 7;
                case DEPARTMENT:
                    return 8;
                default:
                    return 1;
            }
        }
        internal int GetLevelForSearch(string nodeCategory)
        {
            switch (nodeCategory.ToUpper())
            {
                case CLIENT:
                    return 0;
                case COMPANY:
                    return 1;
                case OPERATION:
                    return 2;
                case REGION:
                    return 3;
                case DIVISION:
                    return 4;
                case LOCATION:
                    return 5;
                case FACILITY:
                    return 6;
                case DEPARTMENT:
                    return 7;
                default:
                    return 0;
            }
        }
        /// <summary>
        /// Method to fetch organisation sorting order.
        /// </summary>
        /// <param name="sortId">sort id.</param>
        /// <param name="systemSettings">the SystemSettings.</param>
        /// <returns>the string value.</returns>
        internal string GetOrgSortingOrder(int sortId, SysSettings systemSettings)
        {
            string returnValue = string.Empty;

            switch (sortId)
            {
                case 1:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ENTITY_ID) ASC"
                        : " ORDER BY ENTITY_ID ASC";
                    break;
                case 2:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ENTITY_TABLE_ID) ASC"
                        : " ORDER BY ENTITY_TABLE_ID ASC";
                    break;
                case 3:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                        ? " ORDER BY UPPER(ABBREVIATION) ASC"
                        : " ORDER BY ABBREVIATION ASC";
                    break;
                case 4:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) ASC, UPPER(LAST_NAME) ASC"
                      : " ORDER BY ABBREVIATION ASC, LAST_NAME ASC";
                    break;
                case 5:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                       ? " ORDER BY UPPER(ADDR1) ASC"
                       : " ORDER BY ADDR1 ASC";
                    break;
                case 6:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                       ? " ORDER BY UPPER(ADDR2) ASC"
                       : " ORDER BY ADDR2 ASC";
                    break;
                case 7:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(CITY) ASC"
                      : " ORDER BY CITY ASC";
                    break;
                case 8:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(STATE_ID) ASC"
                      : " ORDER BY STATE_ID ASC";
                    break;
                case 9:

                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ZIP_CODE) ASC"
                      : " ORDER BY ZIP_CODE ASC";
                    break;
                case 10:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(COUNTRY_CODE) ASC"
                      : " ORDER BY COUNTRY_CODE ASC";
                    break;
                case 11:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DELETED_FLAG) ASC"
                      : " ORDER BY DELETED_FLAG ASC";
                    break;
                case 12:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EFFECTIVE_DATE) ASC"
                      : " ORDER BY EFFECTIVE_DATE ASC";
                    break;
                case 13:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EXPIRATION_DATE) ASC"
                      : " ORDER BY EXPIRATION_DATE ASC";
                    break;
                case 14:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDED_BY_USER) ASC"
                      : " ORDER BY ADDED_BY_USER ASC";
                    break;
                case 15:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(UPDATED_BY_USER) ASC"
                      : " ORDER BY UPDATED_BY_USER ASC";
                    break;
                case 16:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_ADDED) ASC"
                      : " ORDER BY DTTM_RCD_ADDED ASC";
                    break;
                case 17:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_LAST_UPD) ASC"
                      : " ORDER BY DTTM_RCD_LAST_UPD ASC";
                    break;
                case 18:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ENTITY_ID) DESC"
                      : " ORDER BY ENTITY_ID DESC";
                    break;
                case 19:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ENTITY_TABLE_ID) DESC"
                      : " ORDER BY ENTITY_TABLE_ID DESC";
                    break;
                case 20:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) DESC"
                      : " ORDER BY ABBREVIATION DESC";
                    break;
                case 21:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ABBREVIATION) DESC, UPPER(LAST_NAME) DESC"
                      : " ORDER BY ABBREVIATION DESC, LAST_NAME DESC";
                    break;
                case 22:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDR1) DESC"
                      : " ORDER BY ADDR1 DESC";
                    break;
                case 23:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDR2) DESC"
                      : " ORDER BY ADDR2 DESC";
                    break;
                case 24:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(CITY) DESC"
                      : " ORDER BY CITY DESC";
                    break;
                case 25:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(STATE_ID) DESC"
                      : " ORDER BY STATE_ID DESC";
                    break;
                case 26:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ZIP_CODE) DESC"
                      : " ORDER BY ZIP_CODE DESC";
                    break;
                case 27:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(COUNTRY_CODE) DESC"
                      : " ORDER BY COUNTRY_CODE DESC";
                    break;
                case 28:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DELETED_FLAG) DESC"
                      : " ORDER BY DELETED_FLAG DESC";
                    break;
                case 29:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EFFECTIVE_DATE) DESC"
                      : " ORDER BY EFFECTIVE_DATE DESC";
                    break;
                case 30:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(EXPIRATION_DATE) DESC"
                      : " ORDER BY EXPIRATION_DATE DESC";
                    break;
                case 31:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(ADDED_BY_USER) DESC"
                      : " ORDER BY ADDED_BY_USER DESC";
                    break;
                case 32:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(UPDATED_BY_USER) DESC"
                      : " ORDER BY UPDATED_BY_USER DESC";
                    break;
                case 33:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_ADDED) DESC"
                      : " ORDER BY DTTM_RCD_ADDED DESC";
                    break;
                case 34:
                    returnValue = systemSettings.OracleCaseIns != default(int)
                      ? " ORDER BY UPPER(DTTM_RCD_LAST_UPD) DESC"
                      : " ORDER BY DTTM_RCD_LAST_UPD DESC";
                    break;
                default:
                    returnValue = " ORDER BY ABBREVIATION ASC ";
                    break;
            }

            return returnValue;
        }

        /// <summary>
        /// Used to Set Effective Date.
        /// </summary>
        /// <param name="p_tableName">the p_tableName.</param>
        /// <param name="p_lRowId">the p_lRowId.</param>
        internal void SetEffectiveDate(string p_tableName, long p_lRowId)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                DbReader objReader;
                string sSql;
                switch (p_tableName.ToUpper())
                {
                    case EVENT:
                        sSql = "SELECT DATE_OF_EVENT FROM EVENT WHERE EVENT_ID= ~p_lRowId1~";

                        if (string.IsNullOrEmpty(this.eventDate))
                        {
                            dictParams.Add("p_lRowId1", p_lRowId);
                            using (objReader = DbFactory.ExecuteReader(this.connectionString, sSql, dictParams))
                            {
                                dictParams.Clear();

                                if (objReader != null)
                                {
                                    if (objReader.Read())
                                    {
                                        this.eventDate = Convert.ToString(objReader.GetValue("date_of_event"));
                                    }
                                }
                            }
                        }

                        break;

                    case POLICYENH:
                        if (string.IsNullOrEmpty(this.policyDate))
                        {
                            sSql = "SELECT EFFECTIVE_DATE FROM POLICY_X_TERM_ENH WHERE POLICY_ID= ~p_lRowId2~ ORDER BY TERM_ID DESC";
                            dictParams.Add("p_lRowId2", p_lRowId);
                            using (objReader = DbFactory.ExecuteReader(this.connectionString, sSql, dictParams))
                            {
                                dictParams.Clear();

                                if (objReader != null)
                                {
                                    if (objReader.Read())
                                    {
                                        this.policyDate = Convert.ToString(objReader.GetValue("EFFECTIVE_DATE"));
                                    }
                                }
                            }
                        }

                        break;
                    case POLICY:
                        if (string.IsNullOrEmpty(this.policyDate))
                        {
                            sSql = "SELECT EFFECTIVE_DATE FROM POLICY WHERE POLICY_ID= ~p_lRowId3~";
                            dictParams.Add("p_lRowId3", p_lRowId);
                            using (objReader = DbFactory.ExecuteReader(this.connectionString, sSql, dictParams))
                            {
                                dictParams.Clear();

                                if (objReader != null)
                                {
                                    if (objReader.Read())
                                    {
                                        this.policyDate = Convert.ToString(objReader.GetValue("EFFECTIVE_DATE"));
                                    }
                                }
                            }
                        }

                        break;

                    case CLAIM:
                    case "CLAIMGC":
                    case "CLAIMWC":
                    case "CLAIMVA":
                    case "CLAIMDI":
                    case "CLAIMHC":
                    case "CLAIMLC":
                        sSql = "SELECT A.DATE_OF_CLAIM,B.DATE_OF_EVENT FROM CLAIM A,EVENT B WHERE A.EVENT_ID=B.EVENT_ID AND A.CLAIM_ID= ~p_lRowId4~";

                        if (string.IsNullOrEmpty(this.eventDate) && string.IsNullOrEmpty(this.claimDate))
                        {
                            dictParams.Add("p_lRowId4", p_lRowId);
                            using (objReader = DbFactory.ExecuteReader(this.connectionString, sSql, dictParams))
                            {
                                dictParams.Clear();

                                if (objReader != null)
                                {
                                    if (objReader.Read())
                                    {
                                        this.claimDate = Convert.ToString(objReader.GetValue("DATE_OF_CLAIM"));
                                        this.eventDate = Convert.ToString(objReader.GetValue("DATE_OF_EVENT"));
                                    }
                                }
                            }
                        }

                        break;
                }

                this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Method to return Entity Table Id.
        /// </summary>
        /// <param name="sConnString">Connection String.</param>
        /// <param name="entityId">entity Identifier.</param>
        /// <returns>entity table id.</returns>
        internal int GetEntityTableId(string sConnString, string entityId)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                this.sSQL = "SELECT ENTITY_TABLE_ID FROM ENTITY WHERE DELETED_FLAG=0 AND ENTITY_ID = ~entity_id~";
                dictParams.Add("entity_id", entityId);
                return Convert.ToInt32(DbFactory.ExecuteScalar(sConnString, this.sSQL, dictParams));
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Used to Set Effective Date.
        /// </summary>
        /// <param name="entity_id">the entity_id.</param>
        /// <returns>0 or 1.</returns>
        internal int GetEntityTableIdenfier(int entity_id)
        {
            string sSql = string.Empty;
            int tableID = default(int);
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sSql = "SELECT ENTITY_TABLE_ID FROM ENTITY WHERE DELETED_FLAG=0 AND ENTITY_ID= ~entity_id~";

                dictParams.Add("entity_id", entity_id);
                using (DbReader reader = DbFactory.ExecuteReader(this.connectionString, sSql, dictParams))
                {
                    dictParams.Clear();
                    if (reader != null)
                    {
                        if (reader.Read())
                        {
                            tableID = reader.GetInt32("ENTITY_TABLE_ID");
                        }
                    }
                }

                return tableID;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Makes the json.
        /// </summary>
        /// <param name="format">the format.</param>
        /// <param name="p_objDtSet">The p object dt set.</param>
        /// <param name="p_nodeCategory">The p node category.</param>
        /// <param name="p_sErrorMessage">The p s error message.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <returns>object of OrganisationHierarchyTree model class.</returns>
        internal OrganisationHierarchyTree MakeJSON(IConfiguration configKeys, string format, DataSet p_objDtSet, string p_nodeCategory, string p_sErrorMessage, bool isLookup, string allowedLevel, IUrlHelper urlHelper, bool isHttps, long rootLoadToLevel = -1)
        {
            IEnumerable<OrgHierarchyElement> root = new List<OrgHierarchyElement>();
            OrganisationHierarchyTree orghStructure = new OrganisationHierarchyTree();
            orghStructure.Embedded = new OrganizationHierarchy();
            int nodeCatTableId = default(int);
            try
            {
                if (p_objDtSet.Tables[0].Rows.Count > 0)
                {
                    long rootClientId = default(long);
                    nodeCatTableId = this.GetCodeTableId(p_nodeCategory);
                    DataTable table = p_objDtSet.Tables[0];
                    List<OrgHierarchyElement> rows = table.AsEnumerable().Select(row => new OrgHierarchyElement
                    {
                        Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.clientId),
                        LastName = Conversion.ConvertObjToStr(row["LastName"]),
                        Text = string.Format("{0}{1}", string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]) + " - ", Conversion.ConvertObjToStr(row["LastName"])),
                        Abbreviation = string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]),
                        ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.clientId),
                        EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId),
                        SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                        Code = this.GetCode(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId)),
                        Level = this.GetLevel(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId)),
                        Children = Conversion.ConvertObjToInt64(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId,
                        Embedded = new OrganisationHierarchyDataChildren() { Items = Conversion.ConvertObjToInt64(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId },
                    }).ToList();

                    orghStructure.Embedded = new OrganizationHierarchy() { OrgHierarchy = rows.GenerateTree(c => c.Id, c => c.ParentId, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId, urlHelper, configKeys, format, isHttps) };
                    orghStructure.Selectedlevel = p_nodeCategory;
                    orghStructure.FilterSelected = this.sFilter;
                }
                else
                {
                    orghStructure.ErrorText = p_sErrorMessage;
                }

                orghStructure.OrgLevelList = this.GetOrgLevelList(this.connectionString);
                return orghStructure;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Formats the tree data.
        /// </summary>
        /// <param name="objOrganizationHierarchy">The object organization hierarchy.</param>
        /// <returns>object of OrganisationHierarchyUX model class.</returns>
        internal OrganisationHierarchyUX FormatTreeData(OrganisationHierarchyTree objOrganizationHierarchy)
        {
            OrganisationHierarchyUX objOrganisationHierarchyUX = new OrganisationHierarchyUX();
            objOrganisationHierarchyUX.Client = objOrganizationHierarchy.Embedded.OrgHierarchy;
            objOrganisationHierarchyUX.ErrorText = objOrganizationHierarchy.ErrorText;
            objOrganisationHierarchyUX.Selectedlevel = objOrganizationHierarchy.Selectedlevel;
            objOrganisationHierarchyUX.FilterSelected = objOrganizationHierarchy.FilterSelected;
            objOrganisationHierarchyUX.OrgLevelList = objOrganizationHierarchy.OrgLevelList;
            return objOrganisationHierarchyUX;
        }

        /// <summary>
        /// Makes the json custom.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="entityTableId">The entity table identifier.</param>
        /// <param name="p_objDtSet">The p object dt set.</param>
        /// <param name="p_sErrorMessage">The p s error message.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <returns>the object of CustomOrganizationHierarchy model class.</returns>
        internal CustomOrganizationHierarchy MakeJSONCustom(IConfiguration configKeys, IUrlHelper url, long entityid, int entityTableId, DataSet p_objDtSet, string p_sErrorMessage, bool isLookup,
            string allowedLevel, bool isHttps, long rootLoadToLevel = -1)
        {
            IEnumerable<OrgHierarchyElement> root = new List<OrgHierarchyElement>();
            CustomOrganizationHierarchy orghStructure = new CustomOrganizationHierarchy();
            orghStructure.Data = new List<OrgHierarchyElement>();
            int nodeCatTableId = default(int);
            try
            {
                if (p_objDtSet.Tables[0].Rows.Count > 0)
                {
                    long rootClientId = default(long);
                    nodeCatTableId = entityTableId;
                    DataTable table = p_objDtSet.Tables[0];
                    List<OrgHierarchyElement> rows = table.AsEnumerable().Select(row => new OrgHierarchyElement
                    {
                        Id = Conversion.ConvertObjToInt64(row["ENTITY_ID"], this.clientId),
                        LastName = Conversion.ConvertObjToStr(row["LastName"]),
                        Abbreviation = string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]),
                        Text = string.Format("{0}{1}", string.IsNullOrEmpty(Conversion.ConvertObjToStr(row["ABBREVIATION"])) ? string.Empty : Conversion.ConvertObjToStr(row["ABBREVIATION"]) + " - ", Conversion.ConvertObjToStr(row["LastName"])),
                        ParentId = Conversion.ConvertObjToInt64(row["PARENT_EID"], this.clientId),
                        EntityTableId = Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId),
                        SystemTableName = Conversion.ConvertObjToStr(row["SYSTEM_TABLE_NAME"]),
                        Code = this.GetCode(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId)),
                        Level = this.GetLevel(Conversion.ConvertObjToInt(row["ENTITY_TABLE_ID"], this.clientId)),
                        Embedded = new OrganisationHierarchyDataChildren() { Items = Conversion.ConvertObjToInt64(row["ENTITY_TABLE_ID"], this.clientId) >= nodeCatTableId },
                    }).ToList();

                    orghStructure.Data = rows.GenerateUserTree(c => c.Id, c => c.ParentId, nodeCatTableId, isLookup, allowedLevel, rootLoadToLevel, rootClientId, entityid, url, configKeys, isHttps);
                    orghStructure.FilterSelected = this.sFilter;
                }
                else
                {
                    orghStructure.ErrorText = p_sErrorMessage;
                }

                orghStructure.OrgLevelList = this.GetOrgLevelList(this.connectionString);
                return orghStructure;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the code table identifier.
        /// </summary>
        /// <param name="nodeCat">The node cat.</param>
        /// <returns>the integer value.</returns>
        internal int GetCodeTableId(string nodeCat)
        {
            int returnValue = 1012;
            switch (nodeCat)
            {
                case "C":
                    returnValue = 1005;
                    break;
                case "CO":
                    returnValue = 1006;
                    break;
                case "O":
                    returnValue = 1007;
                    break;
                case "R":
                    returnValue = 1008;
                    break;
                case "D":
                    returnValue = 1009;
                    break;
                case "L":
                    returnValue = 1010;
                    break;
                case "F":
                    returnValue = 1011;
                    break;
                case "DT":
                    returnValue = 1012;
                    break;
            }

            return returnValue;
        }

        internal OrganisationHierarchyTree OpenToThisLevel(IConfiguration configKeys, string format, long iMax_Number_Item, string nodeCategory, long p_lLevel, string p_tableName, long p_lRowId, bool isLookup, string allowedLevel, IUrlHelper urlHelper, string sFilterKey, int clientId, Dictionary<string, object> sqlParameters, string sysDate, bool isHttps, long rootLoadToLevel = -1)
        {
            OrganisationHierarchyTree objOrg = null;
            DataSet objDataSet = null;
            bool bFirstTime = true;
            string p_sErrorMessage = string.Empty;
            int iCount = 0;
            try
            {
                this.lLevel = p_lLevel;
                this.sNodCat = nodeCategory;
                this.table = p_tableName;
                this.rowId = p_lRowId;
                this.sFilter = sFilterKey;
                this.clientId = clientId;
                this.systemDate = sysDate;
                while (bFirstTime)
                {
                    if (!string.IsNullOrEmpty(p_tableName) && string.Compare(p_tableName, "nothing", true) != 0)
                    {
                        if (p_lRowId != 0)
                        {
                            this.SetEffectiveDate(p_tableName, p_lRowId);
                        }
                        else
                        {
                            this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                        }
                    }

                    if (!string.IsNullOrEmpty(this.sNodCat))
                    {
                        objDataSet = this.GetTreeLevelWiseData(this.connectionString, this.sNodCat, this.isBesEnabled, this.userId, p_tableName, this.sFilter, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.clientId, sqlParameters);
                        iCount = objDataSet.Tables[0].Rows.Count;

                        if (iCount > iMax_Number_Item)
                        {
                            if (bFirstTime)
                            {
                                p_sErrorMessage = Globalization.GetString("OrgHierarchy.TooManyNodes", this.clientId);
                                this.isError = true;
                            }

                            objDataSet.Clear();
                            this.GetOrgPreferenceXml(nodeCategory, false);
                        }

                        bFirstTime = false;
                    }
                }

                objOrg = this.MakeJSON(configKeys, format, objDataSet, this.sNodCat, p_sErrorMessage, isLookup, allowedLevel, urlHelper, isHttps, rootLoadToLevel);
                objOrg.OrgLevelList = this.GetOrgLevelList(this.connectionString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objDataSet != null)
                {
                    objDataSet.Dispose();
                }
            }

            return objOrg;
        }

        /// <summary>
        /// Opens to this level.
        /// </summary>
        /// <param name="iMax_Number_Item">The i maximum number item.</param>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <returns></returns>
        internal OrganisationHierarchyTree OpenToThisLevel(IConfiguration configKeys, string format, long iMax_Number_Item, string nodeCategory, long p_lLevel, string p_tableName, long p_lRowId, bool isLookup, string allowedLevel, IUrlHelper urlHelper, bool isHttps, long rootLoadToLevel = -1)
        {
            OrganisationHierarchyTree objOrg = null;
            DataSet objDataSet = null;
            bool bFirstTime = true;
            string p_sErrorMessage = string.Empty;
            int iCount = 0;
            try
            {
                this.lLevel = p_lLevel;
                this.sNodCat = nodeCategory;
                this.table = p_tableName;
                this.rowId = p_lRowId;

                while (bFirstTime)
                {
                    if (!string.IsNullOrEmpty(p_tableName) && string.Compare(p_tableName, "nothing", true) != 0)
                    {
                        if (p_lRowId != 0)
                        {
                            this.SetEffectiveDate(p_tableName, p_lRowId);
                        }
                        else
                        {
                            this.systemDate = Conversion.GetDate(DateTime.Now.ToShortDateString());
                        }
                    }

                    if (!string.IsNullOrEmpty(this.sNodCat))
                    {
                        objDataSet = this.GetTreeLevelWiseData(this.connectionString, this.sNodCat, this.isBesEnabled, this.userId, p_tableName, this.sFilter, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.clientId, this.sqlParameters);
                        iCount = objDataSet.Tables[0].Rows.Count;

                        if (iCount > iMax_Number_Item)
                        {
                            if (bFirstTime)
                            {
                                p_sErrorMessage = Globalization.GetString("OrgHierarchy.TooManyNodes", this.clientId);
                                this.isError = true;
                            }

                            objDataSet.Clear();
                            this.GetOrgPreferenceXml(nodeCategory, false);
                        }

                        bFirstTime = false;
                    }
                }

                objOrg = this.MakeJSON(configKeys, format, objDataSet, this.sNodCat, p_sErrorMessage, isLookup, allowedLevel, urlHelper, isHttps, rootLoadToLevel);
                objOrg.OrgLevelList = this.GetOrgLevelList(this.connectionString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (objDataSet != null)
                {
                    objDataSet.Dispose();
                }
            }

            return objOrg;
        }

        /// <summary>
        /// Gets the org level list.
        /// </summary>
        /// <param name="connString">The connection string.</param>
        /// <returns>list of object of OrganisationLevelData model class.</returns>
        internal List<OrganisationLevelData> GetOrgLevelList(string connString)
        {
            List<OrganisationLevelData> lstOrganisationLevelData = new List<OrganisationLevelData>();

            try
            {
                string sSQL = "SELECT G.TABLE_ID,GT.TABLE_NAME FROM GLOSSARY G JOIN GLOSSARY_TEXT GT ON G.TABLE_ID = GT.TABLE_ID WHERE G.TABLE_ID IN (1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012)";
                using (DbReader objDbReader = DbFactory.GetDbReader(connString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        OrganisationLevelData objBindList = new OrganisationLevelData() { Label = objDbReader.GetString("TABLE_NAME"), Value = objDbReader.GetInt32("TABLE_ID") };
                        lstOrganisationLevelData.Add(objBindList);
                    }
                }
            }
            catch
            {
                throw;
            }

            return lstOrganisationLevelData;
        }

        /// <summary>
        /// Opens to this level custom.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="entityid">The entityid.</param>
        /// <param name="p_lLevel">The p l level.</param>
        /// <param name="p_tableName">Name of the p table.</param>
        /// <param name="p_lRowId">The p l row identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="allowedLevel">The allowed level.</param>
        /// <param name="maximumNumberItem">The maximum number item.</param>
        /// <param name="rootLoadToLevel">The root load to level.</param>
        /// <returns></returns>
        internal CustomOrganizationHierarchy OpenToThisLevelCustom(IConfiguration configKeys, IUrlHelper url, int entityid, long p_lLevel, string p_tableName, long p_lRowId, bool isLookup,
            string allowedLevel, long maximumNumberItem, bool isHttps, long rootLoadToLevel = -1)
        {
            CustomOrganizationHierarchy objOrg = null;
            bool bFirstTime = true;
            string p_sErrorMessage = string.Empty;
            int entityTableId = 0;
            try
            {
                this.lLevel = p_lLevel;
                this.table = p_tableName;
                this.rowId = p_lRowId;
                entityTableId = this.GetEntityTableIdenfier(entityid);
                using (DataSet objDataSet = this.GetTreeLevelWiseDataCustom(entityTableId, this.connectionString, this.isBesEnabled, this.userId, p_tableName, this.sFilter, this.systemDate, this.claimDate, this.eventDate, this.policyDate, this.clientId, this.sqlParameters))
                {
                    if (objDataSet.Tables[0].Rows.Count > maximumNumberItem)
                    {
                        if (bFirstTime)
                        {
                            p_sErrorMessage = Globalization.GetString("OrgHierarchy.TooManyNodes", this.clientId);
                            this.isError = true;
                        }

                        objDataSet.Clear();
                    }

                    objOrg = this.MakeJSONCustom(configKeys, url, Convert.ToInt64(entityid), entityTableId, objDataSet, p_sErrorMessage, isLookup, allowedLevel, isHttps, rootLoadToLevel);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objOrg;
        }

        /// <summary>
        /// Gets the org preference XML.
        /// </summary>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="bLoadLevel">if set to <c>true</c> [b load level].</param>
        /// <param name="nodeCat">The node cat.</param>
        /// <returns></returns>
        internal int GetOrgPreferenceXml(string nodeCategory, bool bLoadLevel, out string nodeCat)
        {
            int iPrefXml = 0;
            string sSql = string.Empty;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            XmlElement objNewElem = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (this.isError == false)
                {
                    nodeCat = this.sNodCat = nodeCategory;
                }

                sXml = this.GetUserPrefXml(this.connectionString, this.userId);
                if (!string.IsNullOrEmpty(sXml))
                {
                    try
                    {
                        objPrefXml.LoadXml(sXml);
                    }
                    catch
                    {
                        this.DeleteUserPrefXML(this.connectionString, this.userId);

                        sXml = string.Empty;
                    }
                }

                if (string.IsNullOrEmpty(this.sNodCat))
                {
                    // coming from database
                    if (!string.IsNullOrEmpty(sXml))
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            nodeCat = this.sNodCat = objElem.GetAttribute("vid");
                            if (string.IsNullOrWhiteSpace(this.sFilter) || string.Compare(this.sFilter, "0", true) == 0)
                            {
                                this.sFilter = objElem.GetAttribute("filter");
                            }

                            iPrefXml = 1;
                        }

                        if (!string.IsNullOrEmpty(this.sFilter))
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                            if (objElem != null)
                            {
                                objElem.SetAttribute("filter", this.sFilter);
                            }
                            else
                            {
                                objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                                objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                                objNewElem.SetAttribute("vid", this.sNodCat);
                                objNewElem.SetAttribute("filter", this.sFilter);
                                objElem.AppendChild(objNewElem);
                            }

                            sXml = objPrefXml.InnerXml;
                            if (!bLoadLevel)
                            {
                                this.UpdateUserPrefXML(this.connectionString, this.userId, sXml);
                            }
                        }

                        if (string.IsNullOrEmpty(this.sNodCat))
                        {
                            nodeCat = this.sNodCat = "C";
                        }
                    }
                }
                else
                {
                    nodeCat = this.sNodCat;
                    iPrefXml = 1;
                    if (sXml != string.Empty)
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            if (this.sFilter == string.Empty)
                            {
                                this.sFilter = objElem.GetAttribute("filter");
                            }

                            objElem.SetAttribute("vid", this.sNodCat);
                            objElem.SetAttribute("filter", this.sFilter);
                        }
                        else
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                            objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                            objNewElem.SetAttribute("vid", this.sNodCat);
                            objNewElem.SetAttribute("filter", this.sFilter);
                            objElem.AppendChild(objNewElem);
                        }

                        sXml = objPrefXml.InnerXml;
                        if (!bLoadLevel)
                        {
                            this.UpdateUserPrefXML(this.connectionString, this.userId, sXml);
                        }
                    }
                    else
                    {
                        if (!bLoadLevel)
                        {
                            this.InsertUserPrefXML(this.connectionString, sXml, this.userId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            nodeCat = this.sNodCat;
            return iPrefXml;
        }

        /// <summary>
        /// Gets the org preference XML.
        /// </summary>
        /// <param name="nodeCategory">The node category.</param>
        /// <param name="bLoadLevel">if set to <c>true</c> [b load level].</param>
        /// <returns></returns>
        internal int GetOrgPreferenceXml(string nodeCategory, bool bLoadLevel)
        {
            int iPrefXml = 0;
            string sSql = string.Empty;
            string sXml = string.Empty;
            XmlElement objElem = null;
            XmlDocument objPrefXml = null;
            XmlElement objNewElem = null;
            try
            {
                objPrefXml = new XmlDocument();
                if (this.isError == false)
                {
                    this.sNodCat = nodeCategory;
                }

                sXml = this.GetUserPrefXml(this.connectionString, this.userId);
                if (!string.IsNullOrEmpty(sXml))
                {
                    try
                    {
                        objPrefXml.LoadXml(sXml);
                    }
                    catch
                    {
                        this.DeleteUserPrefXML(this.connectionString, this.userId);

                        sXml = string.Empty;
                    }
                }

                if (string.IsNullOrEmpty(this.sNodCat))
                {
                    // coming from database
                    if (!string.IsNullOrEmpty(sXml))
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            this.sNodCat = objElem.GetAttribute("vid");
                            if (string.IsNullOrWhiteSpace(this.sFilter) || string.Compare(this.sFilter, "0", true) == 0)
                            {
                                this.sFilter = objElem.GetAttribute("filter");
                            }

                            iPrefXml = 1;
                        }

                        if (!string.IsNullOrEmpty(this.sFilter))
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                            if (objElem != null)
                            {
                                objElem.SetAttribute("filter", this.sFilter);
                            }
                            else
                            {
                                objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                                objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                                objNewElem.SetAttribute("vid", this.sNodCat);
                                objNewElem.SetAttribute("filter", this.sFilter);
                                objElem.AppendChild(objNewElem);
                            }

                            sXml = objPrefXml.InnerXml;
                            if (!bLoadLevel)
                            {
                                this.UpdateUserPrefXML(this.connectionString, this.userId, sXml);
                            }
                        }

                        if (string.IsNullOrEmpty(this.sNodCat))
                        {
                            this.sNodCat = "C";
                        }
                    }
                }
                else
                {
                    iPrefXml = 1;
                    if (sXml != string.Empty)
                    {
                        objElem = (XmlElement)objPrefXml.SelectSingleNode("//OrgViewNet");
                        if (objElem != null)
                        {
                            if (this.sFilter == string.Empty)
                            {
                                this.sFilter = objElem.GetAttribute("filter");
                            }

                            objElem.SetAttribute("vid", this.sNodCat);
                            objElem.SetAttribute("filter", this.sFilter);
                        }
                        else
                        {
                            objElem = (XmlElement)objPrefXml.SelectSingleNode("setting");
                            objNewElem = (XmlElement)objPrefXml.ImportNode(this.GetNewElement("OrgViewNet"), true);
                            objNewElem.SetAttribute("vid", this.sNodCat);
                            objNewElem.SetAttribute("filter", this.sFilter);
                            objElem.AppendChild(objNewElem);
                        }

                        sXml = objPrefXml.InnerXml;
                        if (!bLoadLevel)
                        {
                            this.UpdateUserPrefXML(this.connectionString, this.userId, sXml);
                        }
                    }
                    else
                    {
                        if (!bLoadLevel)
                        {
                            this.InsertUserPrefXML(this.connectionString, sXml, this.userId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return iPrefXml;
        }

        /// <summary>
        /// Creats a new XMLElement with the nodename passed as parameter.
        /// </summary>
        /// <param name="p_sNodeName">Node Name.</param>
        /// <returns>XML element to be added in the DOM.</returns>
        internal XmlElement GetNewElement(string p_sNodeName)
        {
            this.objXDoc = new XmlDocument();
            return this.objXDoc.CreateElement(p_sNodeName);
        }

        /// <summary>
        /// Gets the name of the jso nby.
        /// </summary>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="format">The format.</param>
        /// <param name="iMax_Number_Item">The i maximum number item.</param>
        /// <param name="s_sql">The s SQL.</param>
        /// <param name="p_sNodcat">The p s nodcat.</param>
        /// <param name="entityId">The entity identifier.</param>
        /// <param name="isLookup">if set to <c>true</c> [is lookup].</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="isHttps">if set to <c>true</c> [is HTTPS].</param>
        /// <returns></returns>
        internal async Task<OrganisationHierarchyTree> GetJSONbyName(Dictionary<string, object> sqlParameter, IConfiguration configKeys, string format, long iMax_Number_Item, string s_sql, string p_sNodcat, long entityId, bool isLookup, IUrlHelper urlHelper, bool isHttps)
        {
            int iNodeCount = 0;
            long lDepartment = 0;
            long lClientId = 0;
            long lCompanyId = 0;
            long lOperationId = 0;
            long lRegionId = 0;
            long lDivisionId = 0;
            long lLocationId = 0;
            long lFacilityId = 0;
            long lDepartmentId = 0;
            string sClientName = string.Empty;
            string allowedLevel = p_sNodcat.ToUpper();
            OrganisationHierarchyTree objOrg = null;
            try
            {
                objOrg = new OrganisationHierarchyTree();
                objOrg.Embedded = new OrganizationHierarchy();
                this.lLevel = this.GetLevelForSearch(p_sNodcat);
                this.isError = false;
                using (System.Data.Common.DbDataReader oDbReader = await DbFactory.ExecuteReaderAsync(this.connectionString, s_sql, sqlParameter))
                {
                    if (oDbReader == null || !oDbReader.HasRows)
                    {
                        p_sNodcat = string.Empty;
                        this.sNodCat = p_sNodcat;
                        int iResult = this.GetOrgPreferenceXml(p_sNodcat, false);
                        objOrg = this.OpenToThisLevel(configKeys, format, iMax_Number_Item, this.sNodCat, this.lLevel, this.table, this.rowId, isLookup, p_sNodcat, urlHelper, isHttps);
                        objOrg.ErrorText = Globalization.GetString("OrgHierarchyNoSearch", this.clientId, this.languageCode);
                        return objOrg;
                    }
                    else
                    {
                        while (await oDbReader.ReadAsync())
                        {
                            switch (p_sNodcat)
                            {
                                case CLIENT:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId, false);
                                        objClient.Children = true;
                                        objClient.Embedded.Items = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case COMPANY:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);
                                        objClient.Embedded.Items = new List<OrgHierarchyElement>();
                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId, false);
                                        objCompany.Children = true;
                                        objCompany.Embedded.Items = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case OPERATION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId, false);
                                        objOperation.Embedded.Items = true;
                                        objOperation.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case REGION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.clientId, false);
                                        objRegion.Embedded.Items = true;
                                        objRegion.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case DIVISION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.clientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.clientId, false);
                                        objDivision.Embedded.Items = true;
                                        objDivision.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case LOCATION:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.clientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.clientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.clientId, false);
                                        objLocation.Embedded.Items = true;
                                        objLocation.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case FACILITY:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.clientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.clientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.clientId);

                                        lFacilityId = Convert.ToInt64(oDbReader["FID"]);
                                        OrgHierarchyElement objFacility = this.GetFacilityJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lFacilityId, oDbReader, objLocation, isLookup, allowedLevel, this.clientId, false);
                                        objFacility.Embedded.Items = true;
                                        objFacility.Children = true;
                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                                case DEPARTMENT:
                                case ALL:
                                    {
                                        lClientId = Convert.ToInt64(oDbReader["CID"]);
                                        OrgHierarchyElement objClient = this.GetClientJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lClientId, ref sClientName, objOrg, oDbReader, isLookup, allowedLevel, this.clientId);

                                        lCompanyId = Convert.ToInt64(oDbReader["COID"]);
                                        OrgHierarchyElement objCompany = this.GetCompanyJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lCompanyId, oDbReader, objClient, isLookup, allowedLevel, this.clientId);

                                        lOperationId = Convert.ToInt64(oDbReader["OID"]);
                                        OrgHierarchyElement objOperation = this.GetOperationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lOperationId, oDbReader, objCompany, isLookup, allowedLevel, this.clientId);

                                        lRegionId = Convert.ToInt64(oDbReader["RID"]);
                                        OrgHierarchyElement objRegion = this.GetRegionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lRegionId, oDbReader, objOperation, isLookup, allowedLevel, this.clientId);

                                        lDivisionId = Convert.ToInt64(oDbReader["DID"]);
                                        OrgHierarchyElement objDivision = this.GetDivisionJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lDivisionId, oDbReader, objRegion, isLookup, allowedLevel, this.clientId);

                                        lLocationId = Convert.ToInt64(oDbReader["LID"]);
                                        OrgHierarchyElement objLocation = this.GetLocationJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lLocationId, oDbReader, objDivision, isLookup, allowedLevel, this.clientId);

                                        lFacilityId = Convert.ToInt64(oDbReader["FID"]);
                                        OrgHierarchyElement objFacility = this.GetFacilityJSON(format, configKeys, urlHelper, isHttps, ref iNodeCount, lFacilityId, oDbReader, objLocation, isLookup, allowedLevel, this.clientId);

                                        lDepartmentId = Convert.ToInt64(oDbReader["DTID"]);
                                        if (lDepartmentId != lDepartment || lDepartmentId == 0)
                                        {
                                            OrgHierarchyElement objDepartment = new OrgHierarchyElement();
                                            objDepartment.Text = (oDbReader["DT_NAME"].ToString() != string.Empty && oDbReader["DT_NAME"].ToString() != null) ?
                                                                      oDbReader["DT_AB"].ToString() + "-" + oDbReader["DT_NAME"].ToString() : NOENTITY;
                                            objFacility.LastName = string.IsNullOrEmpty(oDbReader["DT_NAME"].ToString()) ? string.Empty : oDbReader["DT_NAME"].ToString();
                                            objFacility.Abbreviation = string.IsNullOrEmpty(oDbReader["DT_AB"].ToString()) ? string.Empty : oDbReader["DT_AB"].ToString();
                                            objDepartment.Code = "DT";
                                            objDepartment.Id = Conversion.ConvertObjToInt64(oDbReader["DTID"].ToString(), this.clientId);
                                            objDepartment.Embedded.Items = null;
                                            objDepartment.State = new NodeState();
                                            objDepartment.Children = null;
                                            iNodeCount = iNodeCount + 1;
                                            objFacility.Children.Add(objDepartment);
                                            objFacility.Embedded.Items.Add(objDepartment);
                                        }

                                        objOrg.Selectedlevel = p_sNodcat;
                                    }

                                    break;
                            }

                            // if Org tree contains node more than 3500 then add result too large attribute
                            if (iNodeCount > iMax_Number_Item)
                            {
                                this.sNodCat = "C";
                                int iResult = this.GetOrgPreferenceXml(this.sNodCat, false);
                                objOrg = this.OpenToThisLevel(configKeys, format, iMax_Number_Item, "C", this.lLevel, string.Empty, 0, isLookup, allowedLevel, urlHelper, isHttps);
                                objOrg.ErrorText = Globalization.GetString("OrgHierarchy.TooManyItems", this.clientId);
                                return objOrg;
                            }
                        }
                    }
                }

                objOrg.OrgLevelList = this.GetOrgLevelList(this.connectionString);
                return objOrg;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the code by search level.
        /// </summary>
        /// <param name="level">The level.</param>
        /// <returns></returns>
        internal string GetCodeBySearchLevel(long level)
        {
            switch (level)
            {
                case 0:
                    return "C";
                case 1:
                    return "CO";
                case 2:
                    return "O";
                case 3:
                    return "R";
                case 4:
                    return "D";
                case 5:
                    return "L";
                case 6:
                    return "F";
                case 7:
                    return "DT";
                default:
                    return "DT";
            }
        }

        /// <summary>
        /// Fetches the code Name of the Org Hierarchy by Code ID.
        /// </summary>
        /// <param name="p_sCatId">Level.</param>
        /// <returns>Code name depending upon the given parameter.</returns>
        internal string GetCodeNameByCodeId(string p_sCatId)
        {
            switch (p_sCatId)
            {
                case "1005":
                    return "C";
                case "1006":
                    return "CO";
                case "1007":
                    return "O";
                case "1008":
                    return "R";
                case "1009":
                    return "D";
                case "1010":
                    return "L";
                case "1011":
                    return "F";
                case "1012":
                    return "DT";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Gets the code.
        /// </summary>
        /// <param name="tableId">The table identifier.</param>
        /// <returns></returns>
        private string GetCode(int tableId)
        {
            string code = string.Empty;
            switch (tableId)
            {
                case 1005:
                    code = "C";
                    break;
                case 1006:
                    code = "CO";
                    break;
                case 1007:
                    code = "O";
                    break;
                case 1008:
                    code = "R";
                    break;
                case 1009:
                    code = "D";
                    break;
                case 1010:
                    code = "L";
                    break;
                case 1011:
                    code = "F";
                    break;
                case 1012:
                    code = "DT";
                    break;
                default:
                    code = "DT";
                    break;
            }

            return code;
        }

        /// <summary>
        /// Gets the level.
        /// </summary>
        /// <param name="tableId">The table identifier.</param>
        /// <returns></returns>
        private string GetLevel(int tableId)
        {
            string level = string.Empty;
            switch (tableId)
            {
                case 1005:
                    level = "1";
                    break;
                case 1006:
                    level = "2";
                    break;
                case 1007:
                    level = "3";
                    break;
                case 1008:
                    level = "4";
                    break;
                case 1009:
                    level = "5";
                    break;
                case 1010:
                    level = "6";
                    break;
                case 1011:
                    level = "7";
                    break;
                case 1012:
                    level = "8";
                    break;
                default:
                    level = "8";
                    break;
            }

            return level;
        }

        /// <summary>
        /// Gets the facility json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lFacilityId">The facility identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objLocation">The object location.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetFacilityJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lFacilityId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objLocation, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objLocation.Embedded.Items;
            }
            else
            {
                topAgents = objLocation.Children;
            }

            OrgHierarchyElement objFacility = topAgents.FirstOrDefault(x => x.Id.Equals(lFacilityId)) ?? new OrgHierarchyElement();
            if (objFacility.Id == 0)
            {
                objFacility.Text = !string.IsNullOrEmpty(oDbReader["F_NAME"].ToString()) ?
                                          oDbReader["F_AB"].ToString() + "-" + oDbReader["F_NAME"].ToString() : NOENTITY;
                objFacility.LastName = string.IsNullOrEmpty(oDbReader["F_NAME"].ToString()) ? string.Empty : oDbReader["F_NAME"].ToString();
                objFacility.Abbreviation = string.IsNullOrEmpty(oDbReader["F_AB"].ToString()) ? string.Empty : oDbReader["F_AB"].ToString();
                objFacility.Id = Conversion.ConvertObjToInt64(oDbReader["FID"], clientId);
                objFacility.Code = "F";
                objFacility.Embedded.Items = new List<OrgHierarchyElement>();
                objFacility.Children = new List<OrgHierarchyElement>();
                objFacility.State = new NodeState();
                objFacility.State.Opened = isChild;
                objFacility.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objFacility.Id), isHttps);
                objFacility.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("F")) ? true : false;
                iNodeCount = iNodeCount + 1;
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objFacility.Format = DataFormat.TREE.ToString();
                    objLocation.Embedded.Items.Add(objFacility);
                }
                else
                {
                    objFacility.Format = DataFormat.UX.ToString();
                    objLocation.Children.Add(objFacility);
                }
            }

            return objFacility;
        }

        /// <summary>
        /// Gets the location json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lLocationId">The location identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objDivision">The object division.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetLocationJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lLocationId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objDivision, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objDivision.Embedded.Items;
            }
            else
            {
                topAgents = objDivision.Children;
            }

            OrgHierarchyElement objLocation = topAgents.FirstOrDefault(x => x.Id.Equals(lLocationId)) ?? new OrgHierarchyElement();
            if (objLocation.Id == 0)
            {
                objLocation.Text = !string.IsNullOrEmpty(oDbReader["L_NAME"].ToString()) ?
                                          oDbReader["L_AB"].ToString() + "-" + oDbReader["L_NAME"].ToString() : NOENTITY;
                objLocation.LastName = string.IsNullOrEmpty(oDbReader["L_NAME"].ToString()) ? string.Empty : oDbReader["L_NAME"].ToString();
                objLocation.Abbreviation = string.IsNullOrEmpty(oDbReader["L_AB"].ToString()) ? string.Empty : oDbReader["L_AB"].ToString();
                objLocation.Code = "L";
                objLocation.Id = Conversion.ConvertObjToInt64(oDbReader["LID"], clientId);
                objLocation.Embedded.Items = new List<OrgHierarchyElement>();
                objLocation.Children = new List<OrgHierarchyElement>();
                objLocation.State = new NodeState();
                objLocation.State.Opened = isChild;
                objLocation.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objLocation.Id), isHttps);
                objLocation.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("L")) ? true : false;
                iNodeCount = iNodeCount + 1;
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objLocation.Format = DataFormat.TREE.ToString();
                    objDivision.Embedded.Items.Add(objLocation);
                }
                else
                {
                    objLocation.Format = DataFormat.UX.ToString();
                    objDivision.Children.Add(objLocation);
                }
            }

            return objLocation;
        }

        /// <summary>
        /// Gets the division json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lDivisionId">The division identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objRegion">The object region.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetDivisionJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lDivisionId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objRegion, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objRegion.Embedded.Items;
            }
            else
            {
                topAgents = objRegion.Children;
            }

            OrgHierarchyElement objDivision = topAgents.FirstOrDefault(x => x.Id.Equals(lDivisionId)) ?? new OrgHierarchyElement();
            if (objDivision.Id == 0)
            {
                objDivision.Text = !string.IsNullOrEmpty(oDbReader["D_NAME"].ToString()) ?
                                          oDbReader["D_AB"].ToString() + "-" + oDbReader["D_NAME"].ToString() : NOENTITY;
                objDivision.LastName = string.IsNullOrEmpty(oDbReader["D_NAME"].ToString()) ? string.Empty : oDbReader["D_NAME"].ToString();
                objDivision.Abbreviation = string.IsNullOrEmpty(oDbReader["D_AB"].ToString()) ? string.Empty : oDbReader["D_AB"].ToString();
                objDivision.Code = "D";
                objDivision.Id = Conversion.ConvertObjToInt64(oDbReader["DID"], clientId);
                objDivision.Embedded.Items = new List<OrgHierarchyElement>();
                objDivision.Children = new List<OrgHierarchyElement>();
                objDivision.State = new NodeState();
                objDivision.State.Opened = isChild;
                objDivision.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objDivision.Id), isHttps);
                objDivision.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("D")) ? true : false;
                iNodeCount = iNodeCount + 1;
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objDivision.Format = DataFormat.TREE.ToString();
                    objRegion.Embedded.Items.Add(objDivision);
                }
                else
                {
                    objDivision.Format = DataFormat.UX.ToString();
                    objRegion.Children.Add(objDivision);
                }
            }

            return objDivision;
        }

        /// <summary>
        /// Gets the region json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lRegionId">The region identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objOperation">The object operation.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetRegionJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lRegionId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objOperation, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objOperation.Embedded.Items;
            }
            else
            {
                topAgents = objOperation.Children;
            }

            OrgHierarchyElement objRegion = topAgents.FirstOrDefault(x => x.Id.Equals(lRegionId)) ?? new OrgHierarchyElement();
            if (objRegion.Id == 0)
            {
                objRegion.Text = !string.IsNullOrEmpty(oDbReader["R_NAME"].ToString()) ?
                                          oDbReader["R_AB"].ToString() + "-" + oDbReader["R_NAME"].ToString() : NOENTITY;
                objRegion.LastName = string.IsNullOrEmpty(oDbReader["R_NAME"].ToString()) ? string.Empty : oDbReader["R_NAME"].ToString();
                objRegion.Abbreviation = string.IsNullOrEmpty(oDbReader["R_AB"].ToString()) ? string.Empty : oDbReader["R_AB"].ToString();
                objRegion.Code = "R";
                objRegion.Id = Conversion.ConvertObjToInt64(oDbReader["RID"], clientId);
                objRegion.Embedded.Items = new List<OrgHierarchyElement>();
                objRegion.Children = new List<OrgHierarchyElement>();
                objRegion.State = new NodeState();
                objRegion.State.Opened = isChild;
                objRegion.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("R")) ? true : false;
                iNodeCount = iNodeCount + 1;
                objRegion.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objRegion.Id), isHttps);
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objRegion.Format = DataFormat.TREE.ToString();
                    objOperation.Embedded.Items.Add(objRegion);
                }
                else
                {
                    objRegion.Format = DataFormat.UX.ToString();
                    objOperation.Children.Add(objRegion);
                }
            }

            return objRegion;
        }

        /// <summary>
        /// Gets the operation json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lOperationId">The operation identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objCompany">The object company.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetOperationJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lOperationId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objCompany, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objCompany.Embedded.Items;
            }
            else
            {
                topAgents = objCompany.Children;
            }

            OrgHierarchyElement objOperation = topAgents.FirstOrDefault(x => x.Id.Equals(lOperationId)) ?? new OrgHierarchyElement();
            if (objOperation.Id == 0)
            {
                objOperation.Text = !string.IsNullOrEmpty(oDbReader["O_NAME"].ToString()) ?
                                          oDbReader["O_AB"].ToString() + "-" + oDbReader["O_NAME"].ToString() : NOENTITY;

                objOperation.LastName = string.IsNullOrEmpty(oDbReader["O_NAME"].ToString()) ? string.Empty : oDbReader["O_NAME"].ToString();
                objOperation.Abbreviation = string.IsNullOrEmpty(oDbReader["O_AB"].ToString()) ? string.Empty : oDbReader["O_AB"].ToString();
                objOperation.Code = "O";
                objOperation.Id = Conversion.ConvertObjToInt64(oDbReader["OID"], clientId);
                objOperation.State = new NodeState();
                objOperation.State.Opened = isChild;
                objOperation.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("O")) ? true : false;
                objOperation.Embedded.Items = new List<OrgHierarchyElement>();
                objOperation.Children = new List<OrgHierarchyElement>();
                objOperation.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objOperation.Id), isHttps);
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objOperation.Format = DataFormat.TREE.ToString();
                    objCompany.Embedded.Items.Add(objOperation);
                }
                else
                {
                    objOperation.Format = DataFormat.UX.ToString();
                    objCompany.Children.Add(objOperation);
                }
            }

            return objOperation;
        }

        /// <summary>
        /// Gets the company json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lCompanyId">The company identifier.</param>
        /// <param name="oDbReader">The database reader.</param>
        /// <param name="objClient">The object client.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetCompanyJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lCompanyId, System.Data.Common.DbDataReader oDbReader, OrgHierarchyElement objClient, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            IEnumerable<dynamic> topAgents;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                topAgents = objClient.Embedded.Items;
            }
            else
            {
                topAgents = objClient.Children;
            }

            OrgHierarchyElement objCompany = topAgents.FirstOrDefault(x => x.Id.Equals(lCompanyId)) ?? new OrgHierarchyElement();
            if (objCompany.Id == 0)
            {
                objCompany.Text = !string.IsNullOrEmpty(oDbReader["CO_NAME"].ToString()) ?
                                          oDbReader["CO_AB"].ToString() + "-" + oDbReader["CO_NAME"].ToString() : NOENTITY;
                objCompany.LastName = string.IsNullOrEmpty(oDbReader["CO_NAME"].ToString()) ? string.Empty : oDbReader["CO_NAME"].ToString();
                objCompany.Abbreviation = string.IsNullOrEmpty(oDbReader["CO_AB"].ToString()) ? string.Empty : oDbReader["CO_AB"].ToString();
                objCompany.Code = "CO";
                objCompany.Id = Conversion.ConvertObjToInt64(oDbReader["COID"], clientId);
                objCompany.State = new NodeState();
                objCompany.State.Opened = isChild;
                objCompany.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("CO")) ? true : false;
                objCompany.Embedded.Items = new List<OrgHierarchyElement>();
                objCompany.Children = new List<OrgHierarchyElement>();
                objCompany.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objCompany.Id), isHttps);
                iNodeCount = iNodeCount + 1;
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objCompany.Format = DataFormat.TREE.ToString();
                    objClient.Embedded.Items.Add(objCompany);
                }
                else
                {
                    objCompany.Format = DataFormat.UX.ToString();
                    objClient.Children.Add(objCompany);
                }
            }

            return objCompany;
        }

        /// <summary>
        /// Fetches the code of the Org Hierarchy.
        /// </summary>
        /// <param name="nodeCategory">Level.</param>
        /// <returns>Code depending upon the given parameter.</returns>
        private string GetCode(string nodeCategory)
        {
            switch (nodeCategory.ToUpper())
            {
                case "CLIENT":
                    return "C";
                case "COMPANY":
                    return "CO";
                case "OPERATION":
                    return "O";
                case "REGION":
                    return "R";
                case "DIVISION":
                    return "D";
                case "LOCATION":
                    return "L";
                case "FACILITY":
                    return "F";
                case "DEPARTMENT":
                    return "DT";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Gets the client json.
        /// </summary>
        /// <param name="iNodeCount">The node count.</param>
        /// <param name="lClientId">The client identifier.</param>
        /// <param name="sClientName">Name of the client.</param>
        /// <param name="objOrg">The object org.</param>
        /// <param name="oDbReader">The o database reader.</param>
        /// <param name="isChild">if set to <c>true</c> [is child].</param>
        /// <returns>the object of OrgHierarchyElement.</returns>
        private OrgHierarchyElement GetClientJSON(string format, IConfiguration configKeys, IUrlHelper urlHelper, bool isHttps, ref int iNodeCount, long lClientId, ref string sClientName, OrganisationHierarchyTree objOrg, System.Data.Common.DbDataReader oDbReader, bool isLookup, string allowedLevel, int clientId, bool isChild = true)
        {
            OrgHierarchyElement objClient = objOrg.Embedded.OrgHierarchy.FirstOrDefault(x => x.Id.Equals(lClientId)) ?? new OrgHierarchyElement();
            if (objClient.Id == 0)
            {
                if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                {
                    objClient.Format = DataFormat.TREE.ToString();
                }
                else
                {
                    objClient.Format = DataFormat.UX.ToString();
                }

                sClientName = oDbReader["C_NAME"].ToString();
                objClient.Text = !string.IsNullOrEmpty(sClientName) ? oDbReader["C_AB"].ToString() + "-" + sClientName : NOENTITY;
                objClient.LastName = string.IsNullOrEmpty(sClientName) ? string.Empty : sClientName;
                objClient.Abbreviation = string.IsNullOrEmpty(oDbReader["C_AB"].ToString()) ? string.Empty : oDbReader["C_AB"].ToString();
                objClient.Code = this.GetCode("CLIENT");
                objClient.Id = lClientId;
                objClient.State = new NodeState();
                objClient.State.Opened = isChild;
                objClient.State.Disabled = (isLookup && !string.IsNullOrEmpty(allowedLevel) && !allowedLevel.Equals("C")) ? true : false;
                objClient.Embedded.Items = new List<OrgHierarchyElement>();
                objClient.Children = new List<OrgHierarchyElement>();
                objClient.Links = GenericHelpers.GetChildLink(configKeys, urlHelper, Convert.ToInt32(objClient.Id), isHttps);
                iNodeCount = iNodeCount + 1;
                IList<OrgHierarchyElement> clientList = objOrg.Embedded.OrgHierarchy.ToList();
                clientList.Add(objClient);
                objOrg.Embedded.OrgHierarchy = clientList;
            }

            return objClient;
        }

        /// <summary>
        /// Method to add client data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of client.</returns>
        private OrganisationHierarchyListView AddClientData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["CID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["C_ETBL"]));
            objChild.Abbreviation = oDbReader["C_AB"].ToString();
            objChild.LastName = oDbReader["C_NAME"].ToString();
            objChild.Name = oDbReader["C_AB"].ToString() + " - " + oDbReader["C_NAME"].ToString();
            objChild.Address1 = oDbReader["C_ADDR1"].ToString();
            objChild.Address2 = oDbReader["C_ADDR2"].ToString();
            objChild.City = oDbReader["C_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["C_STATE"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["C_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["C_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["C_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add company data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of company.</returns>
        private OrganisationHierarchyListView AddCompanyData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["COID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["CO_ETBL"]));
            objChild.Abbreviation = oDbReader["CO_AB"].ToString();
            objChild.LastName = oDbReader["CO_NAME"].ToString();
            objChild.Name = oDbReader["CO_AB"].ToString() + " - " + oDbReader["CO_NAME"].ToString();
            objChild.Address1 = oDbReader["CO_ADDR1"].ToString();
            objChild.Address2 = oDbReader["CO_ADDR2"].ToString();
            objChild.City = oDbReader["CO_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["CO_STATE"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["CO_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["CO_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["CO_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add Opeartion data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of Opeartion.</returns>
        private OrganisationHierarchyListView AddOperationData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isNull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["OID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["O_ETBL"]));
            objChild.Abbreviation = oDbReader["O_AB"].ToString();
            objChild.LastName = oDbReader["O_NAME"].ToString();
            objChild.Name = oDbReader["O_AB"].ToString() + " - " + oDbReader["O_NAME"].ToString();
            objChild.Address1 = oDbReader["O_ADDR1"].ToString();
            objChild.Address2 = oDbReader["O_ADDR2"].ToString();
            objChild.City = oDbReader["O_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["O_COUNTRY"]), out isNull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["O_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["O_COUNTRY"]), out isNull), this.clientId);
            objChild.IsActive = oDbReader["O_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add region data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of region.</returns>
        private OrganisationHierarchyListView AddRegionData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool isnull = false;
            objChild.Entityid = oDbReader["RID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["R_ETBL"]));
            objChild.Abbreviation = oDbReader["R_AB"].ToString();
            objChild.LastName = oDbReader["R_NAME"].ToString();
            objChild.Name = oDbReader["R_AB"].ToString() + " - " + oDbReader["R_NAME"].ToString();
            objChild.Address1 = oDbReader["R_ADDR1"].ToString();
            objChild.Address2 = oDbReader["R_ADDR2"].ToString();
            objChild.City = oDbReader["R_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["R_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["R_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["R_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["R_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add division data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of divison.</returns>
        private OrganisationHierarchyListView AddDivisonData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool isnull = false;
            objChild.Entityid = oDbReader["DID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["D_ETBL"]));
            objChild.Abbreviation = oDbReader["D_AB"].ToString();
            objChild.LastName = oDbReader["D_NAME"].ToString();
            objChild.Name = oDbReader["D_AB"].ToString() + " - " + oDbReader["D_NAME"].ToString();
            objChild.Address1 = oDbReader["D_ADDR1"].ToString();
            objChild.Address2 = oDbReader["D_ADDR2"].ToString();
            objChild.City = oDbReader["D_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["D_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            objChild.State = tmp + filler + tmpResult;
            objChild.Zip = oDbReader["D_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["D_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["D_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add location data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of location.</returns>
        private OrganisationHierarchyListView AddLocationData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["LID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["L_ETBL"]));
            objChild.Abbreviation = oDbReader["L_AB"].ToString();
            objChild.LastName = oDbReader["L_NAME"].ToString();
            objChild.Name = oDbReader["L_AB"].ToString() + " - " + oDbReader["L_NAME"].ToString();
            objChild.Address1 = oDbReader["L_ADDR1"].ToString();
            objChild.Address2 = oDbReader["L_ADDR2"].ToString();
            objChild.City = oDbReader["L_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["L_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["L_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["L_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["L_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add facility data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of facility.</returns>
        private OrganisationHierarchyListView AddFacilityData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["FID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["F_ETBL"]));
            objChild.Abbreviation = oDbReader["F_AB"].ToString();
            objChild.LastName = oDbReader["F_NAME"].ToString();
            objChild.Name = oDbReader["F_AB"].ToString() + " - " + oDbReader["F_NAME"].ToString();
            objChild.Address1 = oDbReader["F_ADDR1"].ToString();
            objChild.Address2 = oDbReader["F_ADDR2"].ToString();
            objChild.City = oDbReader["F_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["F_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["F_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["F_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["F_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Method to add department data in grid view list.
        /// </summary>
        /// <param name="oDbReader">Data reader.</param>
        /// <param name="objCache">Local Cache object.</param>
        /// <returns>List of department.</returns>
        private OrganisationHierarchyListView AddDepartmentData(System.Data.Common.DbDataReader oDbReader, LocalCache objCache)
        {
            bool isnull = false;
            OrganisationHierarchyListView objChild = new OrganisationHierarchyListView();
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objChild.Entityid = oDbReader["DTID"].ToString();
            objChild.Level = objCache.GetUserTableName(Convert.ToInt64(oDbReader["DT_ETBL"]));
            objChild.Abbreviation = oDbReader["DT_AB"].ToString();
            objChild.LastName = oDbReader["DT_NAME"].ToString();
            objChild.Name = oDbReader["DT_AB"].ToString() + " - " + oDbReader["DT_NAME"].ToString();
            objChild.Address1 = oDbReader["DT_ADDR1"].ToString();
            objChild.Address2 = oDbReader["DT_ADDR2"].ToString();
            objChild.City = oDbReader["DT_CITY"].ToString();
            objCache.GetStateInfo(Conversion.CastToType<int>(Convert.ToString(oDbReader["DT_STATE"]), out isnull), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            objChild.State = result;
            objChild.Zip = oDbReader["DT_ZIP"].ToString();
            objChild.Country = objCache.GetCodeDesc(Conversion.CastToType<int>(Convert.ToString(oDbReader["DT_COUNTRY"]), out isnull), this.clientId);
            objChild.IsActive = oDbReader["DT_ACTIVE"].ToString() == "0" ? "Yes" : "No";
            return objChild;
        }

        /// <summary>
        /// Fetches the level of the Org Hierarchy according to ID.
        /// </summary>
        /// <param name="nodeCategory">Level.</param>
        /// <returns>Level depending upon the given parameter.</returns>
        private int GetListLevel(long nodeCategory)
        {
            switch (nodeCategory)
            {
                case 1005:
                    return 1;
                case 1006:
                    return 2;
                case 1007:
                    return 3;
                case 1008:
                    return 4;
                case 1009:
                    return 5;
                case 1010:
                    return 6;
                case 1011:
                    return 7;
                case 1012:
                    return 8;
                default:
                    return 1;
            }
        }
        private string AddAdditionalFilter(Dictionary<string, object> queryParamenters, string cityName, long stateId, string zipCode, string p_sLevel, bool p_isCaseSensitive)
        {
            string sSQL = string.Empty;
            string operatorExpresion = "=";
            try
            {
                if (cityName.Trim() != string.Empty)
                {
                    if (cityName.IndexOf("*", 0) > -1)
                    {
                        operatorExpresion = "LIKE ";
                        cityName = cityName.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        operatorExpresion = "=";
                    }

                    if (p_isCaseSensitive == false)
                    {
                        sSQL = " AND *.CITY " + operatorExpresion + "~CITYNAME~";
                        queryParamenters.Add("CITYNAME", cityName);
                    }
                    else
                    {
                        sSQL = " AND UPPER(*.CITY) " + operatorExpresion + "~CITYNAME~";
                        queryParamenters.Add("CITYNAME", cityName.ToUpper());
                    }
                }

                if (zipCode.Trim() != string.Empty)
                {
                    if (zipCode.IndexOf("*", 0) > -1)
                    {
                        operatorExpresion = "LIKE ";
                        zipCode = zipCode.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        operatorExpresion = "=";
                    }

                    if (p_isCaseSensitive == false)
                    {
                        sSQL = sSQL + " AND *.ZIP_CODE " + operatorExpresion + "~ZIPCODE~";
                        queryParamenters.Add("ZIPCODE", zipCode);
                    }
                    else
                    {
                        sSQL = sSQL + " AND UPPER(*.ZIP_CODE) " + operatorExpresion + "~ZIPCODE~";
                        queryParamenters.Add("ZIPCODE", zipCode.ToUpper());
                    }
                }

                if (stateId > 0)
                {
                    sSQL = sSQL + " AND *.STATE_ID =" + stateId;
                }

                switch (p_sLevel)
                {
                    case "GRID_VIEW":
                        sSQL = sSQL.Replace("*.", string.Empty);
                        break;
                    case CLIENT:
                        sSQL = sSQL.Replace("*", "H");
                        break;
                    case COMPANY:
                        sSQL = sSQL.Replace("*", "G");
                        break;
                    case OPERATION:
                        sSQL = sSQL.Replace("*", "F");
                        break;
                    case REGION:
                        sSQL = sSQL.Replace("*", "E");
                        break;
                    case DIVISION:
                        sSQL = sSQL.Replace("*", "D");
                        break;
                    case LOCATION:
                        sSQL = sSQL.Replace("*", "C");
                        break;
                    case FACILITY:
                        sSQL = sSQL.Replace("*", "B");
                        break;
                    case DEPARTMENT:
                        sSQL = sSQL.Replace("*", "B1");
                        break;
                }
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }

            return sSQL;
        }

        /// <summary>
        /// Adds filter clause to the main search query.
        /// </summary>
        /// <param name="cityName">City Filter.</param>
        /// <param name="stateId">State Filter.</param>
        /// <param name="zipCode">Zip Filter.</param>
        /// <param name="p_sLevel">Level.</param>
        /// <param name="p_isCaseSensitive">Case Ins.</param>
        /// <returns>Filter clause.</returns>
        private string AddAdditionalFilter(string cityName, long stateId, string zipCode, string p_sLevel, bool p_isCaseSensitive)
        {
            string sSQL = string.Empty;
            string operatorExpresion = "=";
            try
            {
                if (cityName.Trim() != string.Empty)
                {
                    if (cityName.IndexOf("*", 0) > -1)
                    {
                        operatorExpresion = "LIKE ";
                        cityName = cityName.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        operatorExpresion = "=";
                    }

                    if (p_isCaseSensitive == false)
                    {
                        sSQL = " AND *.CITY " + operatorExpresion + "'" + cityName + "'";
                    }
                    else
                    {
                        sSQL = " AND UPPER(*.CITY) " + operatorExpresion + "'" + cityName.ToUpper() + "'";
                    }
                }

                if (zipCode.Trim() != string.Empty)
                {
                    if (zipCode.IndexOf("*", 0) > -1)
                    {
                        operatorExpresion = "LIKE ";
                        zipCode = zipCode.Replace("*", "%").Replace("%%", "%");
                    }
                    else
                    {
                        operatorExpresion = "=";
                    }

                    if (p_isCaseSensitive == false)
                    {
                        sSQL = sSQL + " AND *.ZIP_CODE " + operatorExpresion + "'" + zipCode + "'";
                    }
                    else
                    {
                        sSQL = sSQL + " AND UPPER(*.ZIP_CODE) " + operatorExpresion + "'" + zipCode.ToUpper() + "'";
                    }
                }

                if (stateId > 0)
                {
                    sSQL = sSQL + " AND *.STATE_ID =" + stateId;
                }

                switch (p_sLevel)
                {
                    case "GRID_VIEW":
                        sSQL = sSQL.Replace("*.", string.Empty);
                        break;
                    case CLIENT:
                        sSQL = sSQL.Replace("*", "H");
                        break;
                    case COMPANY:
                        sSQL = sSQL.Replace("*", "G");
                        break;
                    case OPERATION:
                        sSQL = sSQL.Replace("*", "F");
                        break;
                    case REGION:
                        sSQL = sSQL.Replace("*", "E");
                        break;
                    case DIVISION:
                        sSQL = sSQL.Replace("*", "D");
                        break;
                    case LOCATION:
                        sSQL = sSQL.Replace("*", "C");
                        break;
                    case FACILITY:
                        sSQL = sSQL.Replace("*", "B");
                        break;
                    case DEPARTMENT:
                        sSQL = sSQL.Replace("*", "B1");
                        break;
                }
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }

            return sSQL;
        }

        /// <summary>
        /// Gets the SQL for level.
        /// </summary>
        /// <param name="p_sSql">The SQL.</param>
        /// <param name="treeNode">The tree node.</param>
        /// <param name="nodeId">The node.</param>
        /// <returns>the string value.</returns>
        private string GetSqlForLevel(string p_sSql, string treeNode, long nodeId)
        {
            return this.GetSqlForLevel(p_sSql, treeNode, nodeId, string.Empty);
        }

        /// <summary>
        /// Gets the SQL for level overloaded method.
        /// </summary>
        /// <param name="p_sSql">The SQL.</param>
        /// <param name="treeNode">The tree node.</param>
        /// <param name="nodeId">The node.</param>
        /// <param name="p_sAliasName">Name of the alias.</param>
        /// <returns>the string value.</returns>
        private string GetSqlForLevel(string p_sSql, string treeNode, long nodeId, string p_sAliasName)
        {
            string tableName = string.Empty;

            try
            {
                if (p_sAliasName == string.Empty)
                {
                    tableName = "A";
                }
                else
                {
                    tableName = p_sAliasName;
                }

                switch (treeNode)
                {
                    case CLIENT:
                        p_sSql = p_sSql + " AND H.ENTITY_ID=" + nodeId;
                        break;
                    case COMPANY:
                        p_sSql = p_sSql + " AND G.ENTITY_ID=" + nodeId;
                        break;
                    case OPERATION:
                        p_sSql = p_sSql + " AND F.ENTITY_ID=" + nodeId;
                        break;
                    case REGION:
                        p_sSql = p_sSql + " AND E.ENTITY_ID=" + nodeId;
                        break;
                    case DIVISION:
                        p_sSql = p_sSql + " AND D.ENTITY_ID=" + nodeId;
                        break;
                    case LOCATION:
                        p_sSql = p_sSql + " AND C.ENTITY_ID=" + nodeId;
                        break;
                    case FACILITY:
                        p_sSql = p_sSql + " AND B.ENTITY_ID=" + nodeId;
                        break;
                    case DEPARTMENT:
                        p_sSql = p_sSql + " AND B1.ENTITY_ID=" + nodeId;
                        break;
                }
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }

            return p_sSql;
        }

        /// <summary>
        ///  used to get appended SQL query.
        /// </summary>
        /// <param name="p_sCode">the p_sCode.</param>
        /// <param name="p_sTname">the p_sTname.</param>
        /// <param name="systemDate">the systemDate.</param>
        /// <param name="claimDate">the claimDate.</param>
        /// <param name="eventDate">the eventDate.</param>
        /// <param name="policyDate">the policyDate.</param>
        /// <returns>the string value.</returns>
        private string GetTriggerSQL(string p_sCode, string p_sTname, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            string sSQL = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(p_sCode))
                {
                    p_sCode = p_sCode + ".";
                }

                switch (p_sTname.ToUpper())
                {
                    case "":
                    case "NOTHING":
                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "') "
                            + " OR " + p_sCode + "TRIGGER_DATE_FIELD NOT IN ('SYSTEM_DATE'))";
                        break;
                    case CLAIM:
                    case "CLAIMGC":
                    case "CLAIMWC":
                    case "CLAIMVA":
                    case "CLAIMDI":
                    case "CLAIMHC":
                    case "CLAIMLC":
                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + eventDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + eventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + eventDate + "' AND " + p_sCode + "EFF_END_DATE>='" + eventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE<='" + claimDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + claimDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND " + p_sCode + "EFF_START_DATE<='" + claimDate + "' AND " + p_sCode + "EFF_END_DATE>='" + claimDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "'))";
                        break;
                    case EVENT:

                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + eventDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + eventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND " + p_sCode + "EFF_START_DATE<='" + eventDate + "' AND " + p_sCode + "EFF_END_DATE>='" + eventDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "'))";
                        break;
                    case POLICYENH:
                    case POLICY:

                        sSQL = " AND ((" + p_sCode + "TRIGGER_DATE_FIELD IS NULL OR " + p_sCode + "TRIGGER_DATE_FIELD = 'NULL') "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE<='" + policyDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL) "
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + policyDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD LIKE '%POLICY.EFFECTIVE_DATE%' AND " + p_sCode + "EFF_START_DATE<='" + policyDate + "' AND " + p_sCode + "EFF_END_DATE>='" + policyDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE IS NULL)"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE IS NULL AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "')"
                            + " OR (" + p_sCode + "TRIGGER_DATE_FIELD='SYSTEM_DATE' AND " + p_sCode + "EFF_START_DATE<='" + systemDate + "' AND " + p_sCode + "EFF_END_DATE>='" + systemDate + "'))";
                        break;
                }
            }
            catch
            {
                throw;
            }

            return sSQL;
        }

        /// <summary>
        /// Appends the date trigger SQL.
        /// </summary>
        /// <param name="p_sSql">SQL to be modified.</param>
        /// <param name="p_sNodcat">Node category.</param>
        /// <returns>Updated SQL string.</returns>
        private string AppendDateTriggerSql(string p_sSql, string p_sNodcat, string tableName, string systemDate, string claimDate, string eventDate, string policyDate)
        {
            string sSql = string.Empty;
            try
            {
                switch (p_sNodcat)
                {
                    case CLIENT:
                        sSql = sSql + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case COMPANY:
                        sSql = this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case OPERATION:
                        sSql = this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case REGION:
                        sSql = this.GetTriggerSQL("E", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case DIVISION:
                        sSql = this.GetTriggerSQL("D", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("E", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case LOCATION:
                        sSql = this.GetTriggerSQL("C", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("D", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("E", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case FACILITY:
                        sSql = this.GetTriggerSQL("B", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("C", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("D", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("E", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                         + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                    case DEPARTMENT:
                    case ALL:
                        sSql = this.GetTriggerSQL("B1", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("B", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("C", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("D", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("E", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("F", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("G", tableName, systemDate, claimDate, eventDate, policyDate)
                            + this.GetTriggerSQL("H", tableName, systemDate, claimDate, eventDate, policyDate);
                        break;
                }

                p_sSql = p_sSql + sSql;
            }
            catch (Exception p_objException)
            {
                throw p_objException;
            }

            return p_sSql;
        }

        /// <summary>
        /// Noes the navigation page.
        /// </summary>
        /// <param name="httpcontextaccessor"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        internal NavigationLinks NoNavigationPage(IHttpContextAccessor httpcontextaccessor, IConfiguration configuration, int pageSize = 0)
        {
            string self = string.Empty;
            try
            {
                PageLinkBuilder paging = new PageLinkBuilder();
                var request = httpcontextaccessor.HttpContext;
                bool isHttps = request.Request.IsHttps;
                var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
                string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
                self = !request.Request.QueryString.HasValue ? baseRequestUrl + "?_count=0&_num=10" : string.Concat(baseRequestUrl, request.Request.QueryString) + "&_count=0";
            }
            catch { }
            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = string.Empty };
            navigationLinks.Last = new Last() { Href = string.Empty };
            navigationLinks.Next = new Next() { Href = string.Empty };
            navigationLinks.Prev = new Prev() { Href = string.Empty };
            navigationLinks.Self = new Self() { Href = self};
            return navigationLinks;
        }

        /// <summary>
        /// Gets the navigation links.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="urlHelper">The URL helper.</param>
        /// <param name="total">The total.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>object of NavigationLinks class.</returns>
        private NavigationLinks GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize, IHttpContextAccessor urlHelper, long total, IConfiguration configuration)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, urlHelper, total, configuration);
            NavigationLinks navigationLinks = new NavigationLinks();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self};
            return navigationLinks;
        }

        /// <summary>
        /// Noes the navigation page.
        /// </summary>
        /// <returns></returns>
        internal NavigationLinks SetLinksData(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            var request = httpContextAccessor.HttpContext;
            NavigationLinks navigationLinks = new NavigationLinks();
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            navigationLinks.Self = new Self() { Href = !request.Request.QueryString.HasValue ? baseRequestUrl : string.Concat(baseRequestUrl, request.Request.QueryString) };
            return navigationLinks;
        }
    }
}
