// <copyright file="orghierarchycontroller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Controllers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Helpers;
    using Claims.OrganisationHierarchyAPI.Models;
    using Claims.OrganisationHierarchyAPI.OrgHierarchy;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json.Schema;
    using RMConfigurationManager = Common.RMConfigurationManager;

    /// <summary>
    /// OrgHierarchy Controller.
    /// </summary>
    [Authorize]
    [Route("organisationhierarchy")]
    [ApiController]
    public class OrgHierarchyController : ControllerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyController"/> class.
        /// </summary>
        /// <param name="orgHierarchy">The org hierarchy.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        public OrgHierarchyController(IOrganisationHierarchy orgHierarchy, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IFileProvider fileProvider)
        {
            this.organisationHierarchy = orgHierarchy;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
            this.fileProvider = fileProvider;
        }

        /// <summary>
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// The organisation hierarchy.
        /// </summary>
        private IOrganisationHierarchy organisationHierarchy;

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
        /// The org hierarchy settings
        /// </summary>
        private Hashtable orgHierarchySettings = null;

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
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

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
                    this.isOracleDatabase = this.UserLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE) ? true : false;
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
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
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
        /// Gets AuthenticationToken.
        /// </summary>
        private string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
        }

        /// <summary>
        /// Organizations the hierarchy options.
        /// </summary>
        /// <returns></returns>
        [HttpOptions]
        [Route("", Name = "OrganisationHierarchyOptions")]
        public IActionResult OrganizationHierarchyOptions()
        {
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = CommonFunctions.GetQueryStrings(this.Request);
            int start = CommonFunctions.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(CommonFunctions.GetQueryString(this.Request, "_start")) : 0;
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            int pageSize = this.Request.Query.TryGetValue("_num", out StringValues numIdentifier) ? Convert.ToInt32(numIdentifier) : 10;
            start = start == 0 ? 0 : start / pageSize;
            if (requestParams.Count > 0)
            {
                string queryStringData = pageLinkBuilder.PagingFromQueryStringNoCount(requestParams, Convert.ToInt32(start), pageSize);
                if (queryStringData.IndexOf("format=") > 0)
                {
                    link.Href = CommonFunctions.FormatHref(this.Url.Link("OrganisationHierarchy", null), this.configKeys, this.isHttps) + queryStringData;
                }
                else
                {
                    link.Href = CommonFunctions.FormatHref(this.Url.Link("OrganisationHierarchy", null), this.configKeys, this.isHttps) + queryStringData + "&format=tree";
                }
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("OrganisationHierarchy", null), this.configKeys, this.isHttps) + "?format=tree";
            }

            var schemaOrgHierarchyTree = NJsonSchema.JsonSchema.FromType<OrgHierarchyTree>();
            var schemaOrgHierarchy = NJsonSchema.JsonSchema.FromType<OrgHierarchy>();
            link.Title = "Load Organisation Hierarchy data";
            string format = string.Empty;
            format = requestParams.TryGetValue("format", out format) ? format : string.Empty;
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                link.Schema = schemaOrgHierarchyTree;
            }
            else
            {
                link.Schema = schemaOrgHierarchy;
            }

            links.Add(link);
            if (string.IsNullOrEmpty(format) || format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
            {
                return new OkObjectResult(new { links = links, properties = schemaOrgHierarchyTree.ActualProperties, title = "Organization Hierarchy" });
            }

            return new OkObjectResult(new { links = links, properties = schemaOrgHierarchy.ActualProperties, title = "Organization Hierarchy" });
        }

        /// <summary>
        /// Loads the organisation hierarchy data.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("", Name = "OrganisationHierarchy")]
        [HttpGet]
        public async Task<IActionResult> OrganisationHierarchy()
        {
            OrganisationHierarchy organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            this.orgHierarchySettings = RMConfigurationManager.GetDictionarySectionSettings("OrgHierarchy", this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.UserLogin.objUser.NlsCode, this.AuthenticationToken);
            string format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
            string defaultLevel = this.Request.Query.TryGetValue("defaultlevel", out StringValues defLevel) ? Convert.ToString(defLevel) : string.Empty;
            string allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToString(levelAllowed) : string.Empty;
            string searchLevel = this.Request.Query.TryGetValue("searchlevel", out StringValues searchlevel) ? Convert.ToString(searchlevel) : string.Empty;
            bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromLookup) ? Convert.ToBoolean(isFromLookup) : false;
            bool effectivedatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToBoolean(chkFilter) : default(bool);
            long maximumNumberItem = !string.IsNullOrEmpty(this.orgHierarchySettings["Maximum_Number_Item"].ToString()) ? Convert.ToInt64(this.orgHierarchySettings["Maximum_Number_Item"].ToString()) : 3500;
            string effdatefilter = effectivedatefilter ? "1" : "0";
            long selectedEntityId = this.Request.Query.TryGetValue("selectedentityid", out StringValues entityIdentifier) ? Convert.ToInt64(entityIdentifier) : default(long);
            long stateId = this.Request.Query.TryGetValue("stateid", out StringValues stateIdentifier) ? Convert.ToInt64(stateIdentifier) : default(long);
            string cityName = this.Request.Query.TryGetValue("cityname", out StringValues cityname) ? Convert.ToString(cityname) : string.Empty;
            string searchLookUp = this.Request.Query.TryGetValue("lookupstring", out StringValues sLookup) ? Convert.ToString(sLookup) : string.Empty;
            string zipCode = this.Request.Query.TryGetValue("zipcode", out StringValues zipcode) ? Convert.ToString(zipcode) : string.Empty;
            OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper(this.UserLogin);
            OrganisationHierarchyTree objOrganizationHierarchy = new OrganisationHierarchyTree();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = CommonFunctions.GetQueryStrings(this.Request);

            int pageSize = requestParams.ContainsKey("_num") == true ? Convert.ToInt32(requestParams["_num"]) : 10;
            int start = 0;
            string startNumber = CommonFunctions.GetQueryString(this.Request, "_start");
            if (startNumber == string.Empty)
            {
                start = (startNumber != string.Empty ? Convert.ToInt32(startNumber) : 0) + 1;
            }
            else
            {
                if (pageSize == 1)
                {
                    int startPage = Convert.ToInt32(startNumber);
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(startNumber) / pageSize == 0 ? 1 : (Convert.ToInt32(startNumber) / pageSize) + 1;
                }
            }

            string treeNode = this.Request.Query.TryGetValue("treenode", out StringValues treenode) ? Convert.ToString(treenode) : string.Empty;
            long nodeId = this.Request.Query.TryGetValue("nodeid", out StringValues nodeid) ? Convert.ToInt64(nodeid) : 0;
            this.organisationHierarchy = organisationHierarchy;
            switch (format)
            {
                case "ux":
                case "tree":
                    {
                        if (selectedEntityId > 0 || stateId > 0 || !string.IsNullOrEmpty(searchLevel) || !string.IsNullOrEmpty(cityName) || !string.IsNullOrEmpty(searchLookUp) || !string.IsNullOrEmpty(zipCode))
                        {
                            objOrganizationHierarchy = await this.organisationHierarchy.GetOrgHierarchySearchData(this.configKeys, this.httpContextAccessor, format, this.Url, maximumNumberItem, this.SystemSettings, this.IsOracleDatabase, searchLevel, searchLookUp, cityName, stateId, zipCode, effdatefilter, nodeId, treeNode, isfromlookup, selectedEntityId);
                            if (format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                            {
                                if (objOrganizationHierarchy == null)
                                {
                                    objOrganizationHierarchy = objOrgHierarchyHelper.NoDataFoundResponse(this.httpContextAccessor, this.configKeys);
                                }

                                objOrganizationHierarchy.Links = objOrgHierarchyHelper.SetLinksData(this.configKeys, this.httpContextAccessor);
                                return new OkObjectResult(objOrganizationHierarchy);
                            }
                            else
                            {
                                return new OkObjectResult(objOrgHierarchyHelper.FormatTreeData(objOrganizationHierarchy));
                            }
                        }
                        else
                        {
                            objOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyTreeView(this.configKeys, this.httpContextAccessor, format, this.Url, allowedLevel, defaultLevel, effdatefilter, isfromlookup, maximumNumberItem);
                            if (format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                            {
                                objOrganizationHierarchy.Links = objOrgHierarchyHelper.SetLinksData(this.configKeys, this.httpContextAccessor);
                                return new OkObjectResult(objOrganizationHierarchy);
                            }
                            else
                            {
                                return new OkObjectResult(objOrgHierarchyHelper.FormatTreeData(objOrganizationHierarchy));
                            }
                        }
                    }

                case "list":
                    {
                        OrgHierarchyList orgHierarchyList = new OrgHierarchyList();
                        Dictionary<string, string> filterData = new Dictionary<string, string>();
                        string sortColumn = string.Empty;
                        string sortOrder = string.Empty;
                        string filterKey = "entityid,level,abbreviation,name,address1,address2,city,addr1,addr2,state,zip,country,isactive,effectivedate,expirationdate,addedbyuser,updatedbyuser,dttmrcdadded,adddate,dttmrcdlastupd,updatedate";
                        objOrgHierarchyHelper.SetFilterData(filterKey, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, filterData, this.GridState, ref sortColumn, ref sortOrder);

                        if (selectedEntityId > 0)
                        {
                            orgHierarchyList = await this.organisationHierarchy.GetOrgHierarchyListByLevel(this.LocalCache, this.SystemSettings, this.IsOracleDatabase, selectedEntityId, searchLookUp, cityName, stateId, zipCode, start, filterData, sortColumn, sortOrder, pageSize);
                        }
                        else
                        {
                            defaultLevel = string.IsNullOrEmpty(defaultLevel) ? "C" : defaultLevel;
                            int sortingOrder = Convert.ToInt32(objOrgHierarchyHelper.MapSortOrder(sortColumn, sortOrder));
                            orgHierarchyList = await this.organisationHierarchy.GetOrgHierarchyGridView(this.configKeys, this.connectionStringKeys, this.LocalCache, this.SystemSettings, this.IsOracleDatabase, defaultLevel, searchLookUp, cityName, stateId, zipCode, 0, start, sortingOrder, filterData, pageSize);
                        }

                        OrganisationHierarchyData objOrganisationHierarchyData = new OrganisationHierarchyData();

                        start--;
                        objOrganisationHierarchyData = objOrgHierarchyHelper.FormatResponse(this.UserLogin, this.httpContextAccessor, requestParams, orgHierarchyList, start, this.configKeys, pageSize);

                        return new OkObjectResult(objOrganisationHierarchyData);
                    }

                case "custom":
                    {
                        CustomOrganizationHierarchy objCustomOrganizationHierarchy = new CustomOrganizationHierarchy();
                        int entityId = this.Request.Query.TryGetValue("entityid", out StringValues sentityId) ? Convert.ToInt32(sentityId) : default(int);
                        objCustomOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyCustomTreeView(this.configKeys, this.httpContextAccessor, this.Url, entityId, allowedLevel, effdatefilter, isfromlookup, maximumNumberItem);
                        return new OkObjectResult(objCustomOrganizationHierarchy);
                    }

                default:
                    {
                        objOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyTreeView(this.configKeys, this.httpContextAccessor, format, this.Url, allowedLevel, defaultLevel, effdatefilter, isfromlookup, maximumNumberItem);
                        objOrganizationHierarchy.Links = objOrgHierarchyHelper.SetLinksData(this.configKeys, this.httpContextAccessor);
                    }

                    break;
            }

            return new OkObjectResult(objOrganizationHierarchy);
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
            OrganisationHierarchy organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            this.organisationHierarchy = organisationHierarchy;
            List<OrgHierarchyElement> orgHierarchyChild = new List<OrgHierarchyElement>();
            int allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToInt32(levelAllowed) : default(int);
            bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromlookup) ? Convert.ToBoolean(isFromlookup) : false;
            bool effectivedatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) ? Convert.ToBoolean(chkFilter) : default(bool);
            orgHierarchyChild = await this.organisationHierarchy.GetOrgHierarchyChildren(this.configKeys, this.httpContextAccessor, this.Url, isfromlookup, effectivedatefilter ? "1" : "0", entityid, allowedLevel);
            return new OkObjectResult(orgHierarchyChild);
        }

        /// <summary>
        /// Load Custom Organisation Hierarchy.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("userorganisationhierarchy", Name = "LoadCustomOrgHierarchy")]
        [HttpGet]
        public IActionResult LoadCustomOrgHierarchy()
        {
            OrganisationHierarchy organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            this.organisationHierarchy = organisationHierarchy;
            CustomOrganizationHierarchyList objCustomOrganizationHierarchyList = this.organisationHierarchy.LoadCustomOrganizationHierarchyList();
            return new OkObjectResult(objCustomOrganizationHierarchyList);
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
            int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);
            OrganisationHierarchy organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            this.organisationHierarchy = organisationHierarchy;
            if (entityid > 0)
            {
                success = this.organisationHierarchy.UpdateCustomOrgHierarchySelectedNode(entityid);
            }

            return new OkObjectResult(success);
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
            OrganisationHierarchy organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            this.organisationHierarchy = organisationHierarchy;
            int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);

            if (entityid > 0)
            {
                success = this.organisationHierarchy.DeleteCustomOrgHierarchySelectedNode(entityid);
            }

            return new OkObjectResult(success);
        }
    }
}