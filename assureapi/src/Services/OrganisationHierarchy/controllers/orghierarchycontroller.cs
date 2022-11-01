// <copyright file="orghierarchycontroller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Controllers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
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
    using Microsoft.Extensions.Primitives;
    using OrganisationHierarchy.API.models;
    using RMConfigurationManager = Claims.Common.RMConfigurationManager;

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
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// The organisation hierarchy.
        /// </summary>
        private IOrganisationHierarchy organisationHierarchy;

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
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// The system settings.
        /// </summary>
        private SysSettings systemSettings = default;

        /// <summary>
        /// The local Cache.
        /// </summary>
        private LocalCache localCache = default;

        /// <summary>
        /// The is oracle database.
        /// </summary>
        private bool? isOracleDatabase = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyController"/> class.
        /// </summary>
        /// <param name="orgHierarchy">The org hierarchy.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        public OrgHierarchyController(IOrganisationHierarchy orgHierarchy, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.organisationHierarchy = orgHierarchy;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
        }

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
                    this.isOracleDatabase = this.UserLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE);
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
                if (this.localCache is null)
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
                if (this.systemSettings is null)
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
                if (this.userLogin is null)
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets clientid.
        /// </summary>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        this.clientId = default(int);
                    }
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
                    this.gridState = string.Empty;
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
        /// <returns>The schema.</returns>
        [HttpOptions]
        [Route("", Name = "OrganisationHierarchyOptions")]
        public IActionResult OrganizationHierarchyOptions()
        {
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            int start = CommonFunctions.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(CommonFunctions.GetQueryString(this.Request, "_start")) : 0;
            List<Link> links = new List<Link>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "fetch",
            };
            int pageSize = this.Request.Query.TryGetValue("_num", out StringValues numIdentifier) ? Convert.ToInt32(numIdentifier) : 10;
            start = start == 0 ? 0 : start / pageSize;
            if (requestParams.Count > 0)
            {
                string queryStringData = pageLinkBuilder.PagingFromQueryStringNoCount(requestParams, Convert.ToInt32(start), pageSize);
                if (queryStringData.IndexOf("format=") != -1)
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
            string format = requestParams.TryGetValue("format", out format) ? format : string.Empty;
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
                return new OkObjectResult(new { links, properties = schemaOrgHierarchyTree.ActualProperties, title = "Organization Hierarchy" });
            }

            return new OkObjectResult(new { links, properties = schemaOrgHierarchy.ActualProperties, title = "Organization Hierarchy" });
        }

        /// <summary>
        /// Loads the organisation hierarchy data.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("", Name = "OrganisationHierarchy")]
        [HttpGet]
        public async Task<IActionResult> OrganisationHierarchy()
        {
            Hashtable orgHierarchySettings = RMConfigurationManager.GetDictionarySectionSettings("OrgHierarchy", this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.UserLogin.objUser.NlsCode, this.AuthenticationToken);
            OrgHierarchyQueryParams orgHierarchyQueryParams = null;
            GenericHelpers.GetQueryParameters(this.Request, orgHierarchySettings, ref orgHierarchyQueryParams);
            OrgHierarchyHelper objOrgHierarchyHelper = new OrgHierarchyHelper(this.UserLogin);
            OrganisationHierarchyTree objOrganizationHierarchy;
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            string startNumber = CommonFunctions.GetQueryString(this.Request, "_start");
            int pageSize = GenericHelpers.GetRecordStartingNumber(requestParams, startNumber, out int start);
            this.organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            switch (orgHierarchyQueryParams.Format)
            {
                case "ux":
                case "tree":
                    {
                        if (orgHierarchyQueryParams.SelectedEntityId > 0 || orgHierarchyQueryParams.StateId > 0 || !string.IsNullOrEmpty(orgHierarchyQueryParams.SearchLevel) || !string.IsNullOrEmpty(orgHierarchyQueryParams.CityName) || !string.IsNullOrEmpty(orgHierarchyQueryParams.SearchLookUp) || !string.IsNullOrEmpty(orgHierarchyQueryParams.ZipCode))
                        {
                            objOrganizationHierarchy = await this.organisationHierarchy.GetOrgHierarchySearchData(this.configKeys, this.httpContextAccessor, orgHierarchyQueryParams.Format, this.Url, orgHierarchyQueryParams.MaximumNumberItem, this.SystemSettings, this.IsOracleDatabase, orgHierarchyQueryParams.SearchLevel, orgHierarchyQueryParams.SearchLookUp, orgHierarchyQueryParams.CityName, orgHierarchyQueryParams.StateId, orgHierarchyQueryParams.ZipCode, orgHierarchyQueryParams.Effdatefilter, orgHierarchyQueryParams.NodeId, orgHierarchyQueryParams.TreeNode, orgHierarchyQueryParams.Isfromlookup, orgHierarchyQueryParams.SelectedEntityId);
                            if (orgHierarchyQueryParams.Format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
                            {
                                GenericHelpers.FormatTreeResponse(this.httpContextAccessor, this.configKeys, ref objOrgHierarchyHelper, ref objOrganizationHierarchy);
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
                            objOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyTreeView(this.configKeys, this.httpContextAccessor, orgHierarchyQueryParams.Format, this.Url, orgHierarchyQueryParams.AllowedLevel, orgHierarchyQueryParams.DefaultLevel, orgHierarchyQueryParams.Effdatefilter, orgHierarchyQueryParams.Isfromlookup, orgHierarchyQueryParams.MaximumNumberItem);
                            if (orgHierarchyQueryParams.Format.Equals("tree", StringComparison.InvariantCultureIgnoreCase))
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
                        Dictionary<string, string> filterData = new Dictionary<string, string>();
                        string sortColumn = string.Empty;
                        string sortOrder = string.Empty;
                        string filterKey = "entityid,level,abbreviation,name,address1,address2,city,addr1,addr2,state,zip,country,isactive,effectivedate,expirationdate,addedbyuser,updatedbyuser,dttmrcdadded,adddate,dttmrcdlastupd,updatedate";
                        objOrgHierarchyHelper.SetFilterData(filterKey, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, filterData, this.GridState, ref sortColumn, ref sortOrder);

                        OrgHierarchyList orgHierarchyList = await GenericHelpers.OrgHierarchyListData(orgHierarchyQueryParams, this.organisationHierarchy, this.userLogin, start, filterData, sortColumn, sortOrder, pageSize, this.configKeys, this.connectionStringKeys, this.LocalCache, this.SystemSettings, this.IsOracleDatabase);
                        start--;
                        OrganisationHierarchyData objOrganisationHierarchyData = objOrgHierarchyHelper.FormatResponse(this.UserLogin, this.httpContextAccessor, requestParams, orgHierarchyList, start, this.configKeys, pageSize);
                        return new OkObjectResult(objOrganisationHierarchyData);
                    }

                case "custom":
                    {
                        int entityId = this.Request.Query.TryGetValue("entityid", out StringValues sentityId) ? Convert.ToInt32(sentityId) : default;
                        CustomOrganizationHierarchy objCustomOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyCustomTreeView(this.configKeys, this.httpContextAccessor, this.Url, entityId, orgHierarchyQueryParams.AllowedLevel, orgHierarchyQueryParams.Effdatefilter, orgHierarchyQueryParams.Isfromlookup, orgHierarchyQueryParams.MaximumNumberItem);
                        return new OkObjectResult(objCustomOrganizationHierarchy);
                    }

                default:
                    {
                        objOrganizationHierarchy = this.organisationHierarchy.GetOrgHierarchyTreeView(this.configKeys, this.httpContextAccessor, orgHierarchyQueryParams.Format, this.Url, orgHierarchyQueryParams.AllowedLevel, orgHierarchyQueryParams.DefaultLevel, orgHierarchyQueryParams.Effdatefilter, orgHierarchyQueryParams.Isfromlookup, orgHierarchyQueryParams.MaximumNumberItem);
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
            this.organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            List<OrgHierarchyElement> orgHierarchyChild = new List<OrgHierarchyElement>();
            int allowedLevel = this.Request.Query.TryGetValue("allowedlevel", out StringValues levelAllowed) ? Convert.ToInt32(levelAllowed) : default;
            bool isfromlookup = this.Request.Query.TryGetValue("isfromlookup", out StringValues isFromlookup) && Convert.ToBoolean(isFromlookup);
            bool effectivedatefilter = this.Request.Query.TryGetValue("effdatefilter", out StringValues chkFilter) && Convert.ToBoolean(chkFilter);
            orgHierarchyChild = this.organisationHierarchy.GetOrgHierarchyChildren(this.configKeys, this.httpContextAccessor, this.Url, isfromlookup, effectivedatefilter ? "1" : "0", entityid, allowedLevel);
            return await Task.Run(() => this.Ok(orgHierarchyChild));
        }

        /// <summary>
        /// Load Custom Organisation Hierarchy.
        /// </summary>
        /// <returns>The organisation hierarchy.</returns>
        [Route("userorganisationhierarchy", Name = "LoadCustomOrgHierarchy")]
        [HttpGet]
        public IActionResult LoadCustomOrgHierarchy()
        {
            this.organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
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
            bool success = default;
            int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);
            this.organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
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
            bool success = default;
            this.organisationHierarchy = new OrganisationHierarchy(this.UserLogin, this.isHttps);
            int entityid = Convert.ToInt32(this.Request.RouteValues["entityid"]);

            if (entityid > 0)
            {
                success = this.organisationHierarchy.DeleteCustomOrgHierarchySelectedNode(entityid);
            }

            return new OkObjectResult(success);
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>route for platform test.</returns>
        [HttpGet]
        [Route("organisationhierarchytest")]
        [AllowAnonymous]
        public IActionResult OrganisationHierarchyTest()
        {
            string success = "Connected With OrganisationHierarchy Services master";
            return new OkObjectResult(success);
        }
    }
}