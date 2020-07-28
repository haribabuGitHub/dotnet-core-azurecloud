// <copyright company="DXC" file="OrgHierarchyController.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Db;
    using Claims.Model;
    using Claims.OrganisationHierarchyAPI.Helpers;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json.Schema;

    /// <summary>
    /// OrgHierarchy Controller.
    /// </summary>
    [Authorize]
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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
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

        [HttpOptions]
        [Route("", Name = "OrgOptions")]
        public IActionResult OrganizationHierarchyOptions()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = objOrgHierarchyHelper.GetQueryStrings(this.Request);
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            string start = string.Empty;
            start = requestParams.TryGetValue("start", out start) ? start : "0";
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";

            if (requestParams.Count > 0)
            {
                string queryStringData = pageLinkBuilder.PagingFromQueryString(requestParams, Convert.ToInt32(start));
                if (queryStringData.IndexOf("format=list") > 0)
                {
                    link.Href = this.Url.Link("OrganisationHierarchy", null) + queryStringData;
                }
                else
                {
                    link.Href = this.Url.Link("OrganisationHierarchy", null) + queryStringData + "&format=list";
                }
            }
            else
            {
                link.Href = this.Url.Link("OrganisationHierarchy", null) + "?format=list&start=" + start;
            }

            link.Title = "Load Organisation Hierarchy data";
            link.Schema = jsonSchemaGenerator.Generate(typeof(OrgHierarchy));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "OrganizationHierarchy" });
        }

        [HttpOptions]
        [Route("options", Name = "OrgHierarchyOptions")]
        public IActionResult OrgHierarchyOptions()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = objOrgHierarchyHelper.GetQueryStrings(this.Request);
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            string start = string.Empty;
            start = requestParams.TryGetValue("start", out start) ? start : "0";
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";

            if (requestParams.Count > 0)
            {
                string queryStringData = pageLinkBuilder.PagingFromQueryString(requestParams, Convert.ToInt32(start));
                if (queryStringData.IndexOf("format=list") > 0)
                {
                    link.Href = this.Url.Link("OrganisationHierarchy", null) + pageLinkBuilder.PagingFromQueryString(requestParams, Convert.ToInt32(start));
                }
                else
                {
                    link.Href = this.Url.Link("OrganisationHierarchy", null) + pageLinkBuilder.PagingFromQueryString(requestParams, Convert.ToInt32(start)) + "&format=list";
                }
            }
            else
            {
                link.Href = this.Url.Link("OrganisationHierarchy", null) + "?format=list&start=" + start;
            }

            link.Title = "Load Organisation Hierarchy data";
            link.Schema = jsonSchemaGenerator.Generate(typeof(OrgHierarchy));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "OrganizationHierarchy" });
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
                string allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToString(levelAllowed) : string.Empty;
                bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromLookup) ? Convert.ToBoolean(isFromLookup) : false;
                string effdatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToString(chkFilter) : string.Empty;
                long maximumNumberItem = !string.IsNullOrEmpty(this.configKeys.GetValue<string>("MaximumNumberItem")) ? Convert.ToInt64(this.configKeys.GetValue<string>("MaximumNumberItem")) : 3500;

                long selectedEntityId = this.Request.Query.TryGetValue("selectedentityid", out StringValues entityIdentifier) ? Convert.ToInt64(entityIdentifier) : default(long);
                long stateId = this.Request.Query.TryGetValue("stateid", out StringValues stateIdentifier) ? Convert.ToInt64(stateIdentifier) : default(long);
                string city = this.Request.Query.TryGetValue("city", out StringValues cityName) ? Convert.ToString(cityName) : string.Empty;
                string searchLookUp = this.Request.Query.TryGetValue("searchlookup", out StringValues sLookup) ? Convert.ToString(sLookup) : string.Empty;
                string zip = this.Request.Query.TryGetValue("zip", out StringValues zipCode) ? Convert.ToString(zipCode) : string.Empty;
                int start = this.Request.Query.TryGetValue("start", out StringValues pageStart) ? Convert.ToInt32(pageStart) : 0;
                OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper();
                OrganizationHierarchy objOrganizationHierarchy = new OrganizationHierarchy();
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = objOrgHierarchyHelper.GetQueryStrings(this.Request);
                switch (format)
                {
                    case "tree":
                        {
                            if (selectedEntityId > 0 || stateId > 0 || !string.IsNullOrEmpty(city) || !string.IsNullOrEmpty(searchLookUp) || !string.IsNullOrEmpty(zip))
                            {
                                objOrganizationHierarchy = await objOrgHierarchyHelper.GetOrgHierarchySearchData(this.Url, maximumNumberItem, this.SystemSettings, this.UserLogin, this.IsOracleDatabase, allowedLevel, searchLookUp, city, stateId, zip, effdatefilter, isfromlookup, selectedEntityId);
                            }
                            else
                            {
                                objOrganizationHierarchy = objOrgHierarchyHelper.GetOrgHierarchyTreeView(this.Url, allowedLevel, defaultLevel, effdatefilter, isfromlookup, maximumNumberItem, this.UserLogin);
                            }
                        }

                        break;
                    case "list":
                        {
                            OrgHierarchyList orgHierarchyList = new OrgHierarchyList();
                            Dictionary<string, string> filterData = new Dictionary<string, string>();
                            string sortColumn = string.Empty;
                            string sortOrder = string.Empty;

                            objOrgHierarchyHelper.SetFilterData(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, filterData, this.GridState, ref sortColumn, ref sortOrder);

                            if (selectedEntityId > 0)
                            {
                                orgHierarchyList = await objOrgHierarchyHelper.GetOrgHierarchyListByLevel(this.LocalCache, this.UserLogin, this.SystemSettings, this.IsOracleDatabase, selectedEntityId, searchLookUp, city, stateId, zip, start, filterData, sortColumn, sortOrder);
                            }
                            else
                            {
                                defaultLevel = string.IsNullOrEmpty(defaultLevel) ? "C" : defaultLevel;
                                int sortingOrder = Convert.ToInt32(objOrgHierarchyHelper.MapSortOrder(sortColumn, sortOrder));
                                orgHierarchyList = await objOrgHierarchyHelper.GetOrgHierarchyGridView(this.configKeys, this.connectionStringKeys, this.LocalCache, this.UserLogin, this.SystemSettings, this.IsOracleDatabase, defaultLevel, searchLookUp, city, stateId, zip, 0, start, sortingOrder, filterData);
                            }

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