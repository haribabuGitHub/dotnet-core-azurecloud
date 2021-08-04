// <copyright file="SystemAdminTablesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Utilities.Infrastructure;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.Supplements;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Microsoft.Extensions.FileProviders;

    /// <summary>
    /// SystemAdminTables Controller.
    /// </summary>
    [Route("systemadmintables")]
    [ApiController]
    public class SystemAdminTablesController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemAdminTablesController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="administrativeTrackingAdaptor">The administrativeTrackingAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="commonService">The commonService.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 9 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public SystemAdminTablesController(ITableManagerAdaptor tableManagerAdaptor,  IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.administrativeTrackingAdaptor = administrativeTrackingAdaptor ?? throw new ArgumentNullException(nameof(administrativeTrackingAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// The tableManagerAdaptor Interface.
        /// </summary>
        public ITableManagerAdaptor tableManagerAdaptor;

        /// <summary>
        /// The administrativeTrackingAdaptor Interface.
        /// </summary>
        public IAdministrativeTrackingAdaptor administrativeTrackingAdaptor;
        public int? clientId;
        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        private string userName;
        private string userDsn;

        private new int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default) : default;
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private new UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ??
                        new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        private new string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.userName = this.Request.Headers["username"].ToString();
                }

                return this.userName;
            }
        }

        private string UserDsn
        {
            get
            {
                if (string.IsNullOrEmpty(this.userDsn))
                {
                    this.userDsn = this.Request.Headers["dsnname"].ToString();
                }

                return this.userDsn;
            }
        }

        /// <summary>
        /// GetSystemAdmintables.
        /// </summary>
        /// <returns>List of SystemAdmintables.</returns>
        [Route("", Name = "systemadmintables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingTables()
        {
            SupplementalListResponse systemadminTablesListResponse = new SupplementalListResponse();
            systemadminTablesListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.administrativeTrackingAdaptor, "true");
            systemadminTablesListResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(systemadminTablesListResponse);
        }

        /// <summary>
        /// SystemAdmintrackingIndexes.
        /// </summary>
        /// <param name="tablename">System admin tracking table name.</param>
        /// <returns>The system admin tracking indexes.</returns>
        [HttpGet("{tablename}/indexes")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingIndexes(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "8";
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(systemadmintrackingFieldsResponse);
        }

        /// <summary>
        /// SystemAdmintrackingControls.
        /// </summary>
        /// <param name="tablename">System admin tracking table name.</param>
        /// <returns>SystemAdmintracking Indexes.</returns>
        [HttpGet("{tablename}/controls")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingControls(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "8";
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(systemadmintrackingFieldsResponse);
        }

        /// <summary>
        /// SystemAdmintrackingFieldsData.
        /// </summary>
        /// <param name="tablename">System admin tracking table name.</param>
        /// <param name="controlId">System admin tracking control identifier.</param>
        /// <returns>SystemAdmintracking Field Data.</returns>
        [HttpGet("{tablename}/controls/{controlId}")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingFieldData(string tablename, int controlId)
        {
            bool editMode = false;
            tablename = tablename.ToUpper();
            string tableId = "8";
            int rowId = controlId;
            if (rowId > 0)
            {
                editMode = true;
            }

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(tableId))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SupplementalsDataFieldsResponse response = SupplementalsHelper.GetSupplementalFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, rowId, tablename, tableId, editMode);
            return this.Ok(response);
        }

        /// <summary>
        /// SystemAdmintrackingFieldsData.
        /// </summary>
        /// <param name="systemadmintrackingFieldsInput">systemadminTracking Fields Input.</param>
        /// <returns>SystemAdmintrackingt Field Data.</returns>
        [Route("{tablename}/controls", Name = "systemadmintables_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSystemAdmintrackingFieldData([FromBody] SupplementalsDataFieldsResponse systemadmintrackingFieldsInput)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = 0;
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, systemadmintrackingFieldsInput);

            return this.Ok(response);
        }

        /// <summary>
        /// SystemAdmintrackingFieldsData.
        /// </summary>
        /// <param name="systemadmintrackingFieldsInput">SystemAdmintracking Fields Input.</param>
        /// <returns>SystemAdmintracking Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateSystemAdmintrackingFieldData([FromBody] SupplementalsDataFieldsResponse systemadmintrackingFieldsInput)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, systemadmintrackingFieldsInput);

            return this.Ok(response);
        }

        /// <summary>
        /// SystemAdmintracking Create Index.
        /// </summary>
        /// <param name="systemadmintrackingIndexParams">systemadmintracking Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSystemAdmintrackingIndexes([FromBody] SupplementalsIndexParams systemadmintrackingIndexParams)
        {
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = systemadmintrackingIndexParams.SelectedFieldList;
            objRequest.IndexName = systemadmintrackingIndexParams.IndexName;

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(objRequest.SelectedFieldList) || string.IsNullOrEmpty(objRequest.IndexName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse successResponse = SupplementalsHelper.SaveSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest);

            return this.Ok(successResponse);
        }

        /// <summary>
        /// SystemAdminTacking Powerview Upgrade.
        /// </summary>
        /// <returns>Boolean.</returns>
        [Route("{tablename}/powerview")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSystemAdmintrackingPowerviews()
        {
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml, this.AuthenticationToken);

            return this.Ok(response);
        }
    }
}