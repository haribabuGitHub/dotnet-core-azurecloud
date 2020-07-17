// <copyright company="DXC" file="OrgHierarchyController.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Db;
    using Claims.Model;
    using Claims.OrganisationHierarchyAPI.Helpers;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// OrgHierarchy Controller.
    /// </summary>
    [Route("organisationhierarchy")]
    [ApiController]
    public class OrgHierarchyController : ControllerBase
    {
        /// <summary>
        /// the httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// The grid state.
        /// </summary>
        private string gridState = string.Empty;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The system settings.
        /// </summary>
        private SysSettings systemSettings = default(SysSettings);

        /// <summary>
        /// The local Cache.
        /// </summary>
        private LocalCache localCache = default(LocalCache);

        /// <summary>
        /// The is oracle database.
        /// </summary>
        private bool? isOracleDatabase = default(bool?);

        /// <summary>
        /// Gets a value indicating whether this instance is oracle database.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is oracle database; otherwise, <c>false</c>.
        /// </value>
        private bool IsOracleDatabase
        {
            get
            {
                if (!this.isOracleDatabase.HasValue)
                {
                    using (DbConnection connection = DbFactory.GetDbConnection(this.UserLogin.objRiskmasterDatabase.ConnectionString))
                    {
                        connection.Open();
                        this.isOracleDatabase = connection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE;
                        connection.Close();
                    }
                }

                return this.isOracleDatabase.Value;
            }
        }

        /// <summary>
        /// Gets the system settings.
        /// </summary>
        /// <value>
        /// The system settings.
        /// </value>
        private LocalCache LocalCache
        {
            get
            {
                if (object.ReferenceEquals(this.localCache, null))
                {
                    this.localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.localCache;
            }
        }

        /// <summary>
        /// Gets the system settings.
        /// </summary>
        /// <value>
        /// The system settings.
        /// </value>
        private SysSettings SystemSettings
        {
            get
            {
                if (object.ReferenceEquals(this.systemSettings, null))
                {
                    this.systemSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.systemSettings;
            }
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = object.ReferenceEquals(this.Request.HttpContext.Items["UserLogin"] as UserLogin, null) ? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys) : this.Request.HttpContext.Items["UserLogin"] as UserLogin;
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(value) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Gets UserName.
        /// </summary>
        private string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets DSNName.
        /// </summary>
        private string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(this.dsnName))
                {
                    this.Request.Headers.TryGetValue("dsnName", out StringValues value);
                    this.dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.dsnName;
            }
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <value>
        /// The state of the grid.
        /// </value>
        private string GridState
        {
            get
            {
                if (string.IsNullOrEmpty(this.gridState))
                {
                    this.gridState = string.Empty; // TODO:

                    // this.gridState = Helper.GridState(this.GridId, UserLogin);
                }

                return this.gridState;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyController"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        public OrgHierarchyController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Loads the organisation hierarchy data.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("", Name = "OrganisationHierarchy")]
        [HttpGet]
        public async Task<IActionResult> OrganisationHierarchy()
        {
            try
            {
                string format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
                string defaultLevel = this.Request.Query.TryGetValue("defaultlevel", out StringValues defLevel) ? Convert.ToString(defLevel) : string.Empty;
                int allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToInt32(levelAllowed) : default(int);
                bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromLookup) ? Convert.ToBoolean(isFromLookup) : false;
                string effdatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToString(chkFilter) : string.Empty;
                long maximumNumberItem = !string.IsNullOrEmpty(this.configKeys.GetValue<string>("MaximumNumberItem")) ? Convert.ToInt64(this.configKeys.GetValue<string>("MaximumNumberItem")) : 3500;

                // TODO:
                OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper();
                OrganizationHierarchy objOrganizationHierarchy = new OrganizationHierarchy();
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = objOrgHierarchyHelper.GetQueryStrings(this.Request);
                switch (format)
                {
                    case "tree":
                        {
                            objOrganizationHierarchy = objOrgHierarchyHelper.GetOrgHierarchyTreeView(this.Url, allowedLevel, defaultLevel, effdatefilter, isfromlookup, maximumNumberItem, this.UserLogin);
                        }

                        break;
                    case "list":
                        {
                            OrgHierarchyList orgHierarchyList = new OrgHierarchyList();
                            Dictionary<string, string> filterData = new Dictionary<string, string>();
                            string sortColumn = string.Empty;
                            string sortOrder = string.Empty;
                            long stateId = this.Request.Query.TryGetValue("stateid", out StringValues stateIdentifier) ? Convert.ToInt64(stateIdentifier) : default(long);
                            string city = this.Request.Query.TryGetValue("city", out StringValues cityName) ? Convert.ToString(cityName) : string.Empty;
                            string searchLookUp = this.Request.Query.TryGetValue("searchstring", out StringValues sLookup) ? Convert.ToString(sLookup) : string.Empty;
                            string zip = this.Request.Query.TryGetValue("zip", out StringValues zipCode) ? Convert.ToString(zipCode) : string.Empty;
                            int start = this.Request.Query.TryGetValue("start", out StringValues pageStart) ? Convert.ToInt32(pageStart) : 0;
                            defaultLevel = string.IsNullOrEmpty(defaultLevel) ? "C" : defaultLevel;
                            objOrgHierarchyHelper.SetFilterData(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, filterData, this.GridState, ref sortColumn, ref sortOrder);
                            int sortingOrder = Convert.ToInt32(objOrgHierarchyHelper.MapSortOrder(sortColumn, sortOrder));
                            orgHierarchyList = await objOrgHierarchyHelper.GetOrgHierarchyGridView(this.configKeys, this.connectionStringKeys, this.LocalCache, this.UserLogin, this.SystemSettings, this.IsOracleDatabase, defaultLevel, searchLookUp, city, stateId, zip, 0, start, sortingOrder, filterData);
                            OrganisationHierarchyData objOrganisationHierarchyData = new OrganisationHierarchyData();
                            if (orgHierarchyList.List.Count > 0)
                            {
                                objOrganisationHierarchyData = objOrgHierarchyHelper.FormatResponse(this.UserLogin, this.httpContextAccessor, requestParams, orgHierarchyList, start);
                            }
                            else
                            {
                                objOrgHierarchyHelper.NoRecord(this.UserLogin, objOrganisationHierarchyData, start, 10);
                            }

                            return new OkObjectResult(objOrganisationHierarchyData);
                        }

                    case "custom":
                        {
                            CustomOrganizationHierarchy objCustomOrganizationHierarchy = new CustomOrganizationHierarchy();
                            int entityId = this.Request.Query.TryGetValue("entityid", out StringValues sentityId) ? Convert.ToInt32(sentityId) : default(int);
                            objCustomOrganizationHierarchy = objOrgHierarchyHelper.GetOrgHierarchyCustomTreeView(this.Url, entityId, allowedLevel, effdatefilter, isfromlookup, maximumNumberItem, this.UserLogin);
                            return new OkObjectResult(objCustomOrganizationHierarchy);
                        }

                    default:
                        {
                            objOrganizationHierarchy = objOrgHierarchyHelper.GetOrgHierarchyTreeView(this.Url, allowedLevel, defaultLevel, effdatefilter, isfromlookup, maximumNumberItem, this.UserLogin);
                        }

                        break;
                }

                return new OkObjectResult(objOrganizationHierarchy);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }

        /// <summary>
        /// Gets the organisation hierarchy child node through parent entity identifier.
        /// </summary>
        /// <param name="entityid">The entity identifier.</param>
        /// <returns>The organisation hierarchy.</returns>
        [Route("{entityid}/children", Name = "OrganisationHierarchyChildren")]
        [HttpGet]
        public async Task<IActionResult> OrganisationHierarchyChildren(int entityid)
        {
            try
            {
                List<OrgHierarchyElement> orgHierarchyChild = new List<OrgHierarchyElement>();
                int allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToInt32(levelAllowed) : default(int);
                bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromlookup) ? Convert.ToBoolean(isFromlookup) : false;
                string effdatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToString(chkFilter) : string.Empty;
                OrgHierarchyHelper objHelper = new OrgHierarchyHelper();
                orgHierarchyChild = await objHelper.GetOrgHierarchyChildren(this.Url, this.UserLogin, isfromlookup, effdatefilter, entityid, allowedLevel);
                return new OkObjectResult(orgHierarchyChild);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }

        /// <summary>
        /// The organisation hierarchy search.
        /// </summary>
        /// <returns>The organisation hierarchy search data.</returns>
        [Route("search", Name = "OrganisationHierarchySearch")]
        [HttpGet]
        public async Task<IActionResult> OrganisationHierarchySearch()
        {
            Dictionary<string, string> filterData = new Dictionary<string, string>();
            string sortColumn = string.Empty;
            string sortOrder = string.Empty;
            OrganizationHierarchy objReturn = new OrganizationHierarchy();
            try
            {
                string format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
                int allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToInt32(levelAllowed) : default(int);
                bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromlookup) ? Convert.ToBoolean(isFromlookup) : false;
                string effdatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToString(chkFilter) : string.Empty;
                long level = this.Request.Query.TryGetValue("level", out StringValues levelCount) ? Convert.ToInt64(levelCount) : default(long);
                long entityId = this.Request.Query.TryGetValue("entityid", out StringValues entityIdentifier) ? Convert.ToInt64(entityIdentifier) : default(long);
                string searchLookup = this.Request.Query.TryGetValue("searchlookup", out StringValues search) ? Convert.ToString(search) : string.Empty;
                string city = this.Request.Query.TryGetValue("city", out StringValues cityName) ? Convert.ToString(cityName) : string.Empty;
                long stateId = this.Request.Query.TryGetValue("stateid", out StringValues state) ? Convert.ToInt64(state) : default(long);
                string zip = this.Request.Query.TryGetValue("zip", out StringValues zipCode) ? Convert.ToString(zipCode) : string.Empty;

                // TODO:
                long maximumNumberItem = !string.IsNullOrEmpty(this.configKeys.GetValue<string>("MaximumNumberItem")) ? Convert.ToInt64(this.configKeys.GetValue<string>("MaximumNumberItem")) : 3500;
                OrgHierarchyHelper objHelper = new OrgHierarchyHelper();
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = objHelper.GetQueryStrings(this.Request);
                switch (format)
                {
                    case "tree":
                        {
                            objReturn = await objHelper.GetOrgHierarchySearchData(this.Url, maximumNumberItem, this.SystemSettings, this.UserLogin, this.IsOracleDatabase, level, searchLookup, city, stateId, zip, effdatefilter, isfromlookup, allowedLevel, entityId);
                        }

                        break;
                    case "list":
                        {
                            OrgHierarchyList orgHierarchyList = new OrgHierarchyList();
                            int start = this.Request.Query.TryGetValue("start", out StringValues pageStart) ? Convert.ToInt32(pageStart) : 0;
                            objHelper.SetFilterData(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, filterData, this.GridState, ref sortColumn, ref sortOrder);
                            orgHierarchyList = await objHelper.GetOrgHierarchyListByLevel(this.LocalCache, this.UserLogin, this.SystemSettings, this.IsOracleDatabase, entityId, searchLookup, city, stateId, zip, start, filterData, sortColumn, sortOrder);

                            OrganisationHierarchyData objOrganisationHierarchyData = new OrganisationHierarchyData();
                            if (orgHierarchyList.List.Count > 0)
                            {
                                objOrganisationHierarchyData = objHelper.FormatResponse(this.UserLogin, this.httpContextAccessor, requestParams, orgHierarchyList, start);
                            }
                            else
                            {
                                objHelper.NoRecord(this.UserLogin, objOrganisationHierarchyData, start, 10);
                            }

                            return new OkObjectResult(objOrganisationHierarchyData);
                        }

                    default:
                        {
                            objReturn = await objHelper.GetOrgHierarchySearchData(this.Url, maximumNumberItem, this.SystemSettings, this.UserLogin, this.IsOracleDatabase, level, searchLookup, city, stateId, zip, effdatefilter, isfromlookup, allowedLevel, entityId);
                        }

                        break;
                }

                return new OkObjectResult(objReturn);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }

        /// <summary>
        /// Load Custom Organisation Hierarchy.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("userorganisationhierarchy", Name = "LoadCustomOrgHierarchy")]
        [HttpGet]
        public IActionResult LoadCustomOrgHierarchy()
        {
            try
            {
                OrgHierarchyHelper objHelper = new OrgHierarchyHelper();
                CustomOrganizationHierarchyList objCustomOrganizationHierarchyList = objHelper.LoadCustomOrganizationHierarchyList(this.UserLogin);
                return new OkObjectResult(objCustomOrganizationHierarchyList);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }

        /// <summary>
        /// Update Custom Organisation Hierarchy data in User Preference xml.
        /// </summary>
        /// <returns>true/false.</returns>
        [Route("userentities/{entityid}", Name = "UpdateUserPreference")]
        [HttpPatch]
        public IActionResult UpdateCustomOrgHierarchy()
        {
            bool success = default(bool);
            try
            {
                int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);

                if (entityid > 0)
                {
                    OrgHierarchyHelper objHelper = new OrgHierarchyHelper();
                    success = objHelper.UpdateCustomOrgHierarchySelectedNode(entityid, this.UserLogin);
                }

                return new OkObjectResult(success);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }

        /// <summary>
        /// Delete Custom Organisation Hierarchy data from User Preference xml.
        /// </summary>
        /// <returns>true/false.</returns>
        [Route("userentities/{entityid}", Name = "DeleteUserPreference")]
        [HttpDelete]
        public IActionResult DeleteCustomOrgHierarchy()
        {
            bool success = default(bool);
            try
            {
                int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);

                if (entityid > 0)
                {
                    OrgHierarchyHelper objHelper = new OrgHierarchyHelper();
                    success = objHelper.DeleteCustomOrgHierarchySelectedNode(entityid, this.UserLogin);
                }

                return new OkObjectResult(success);
            }
            catch (Exception e)
            {
                return this.Ok(new APIMessage() { Message = e.Message, Type = MessageType.ERROR });
            }
        }
    }
}