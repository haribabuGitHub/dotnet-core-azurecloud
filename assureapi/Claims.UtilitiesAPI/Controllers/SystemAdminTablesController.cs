// <copyright file="SystemAdminTablesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.Handlers.AccessHandler;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models.Supplements;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// SystemAdminTables Controller.
    /// </summary>
    [Route("systemadmintables")]
    [ApiController]
    public class SystemAdminTablesController : NonFDMBaseController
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
        public SystemAdminTablesController(ITableManagerAdaptor tableManagerAdaptor,  IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.administrativeTrackingAdaptor = administrativeTrackingAdaptor ?? throw new ArgumentNullException(nameof(administrativeTrackingAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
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

        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        private string userName;
        private string userDsn;

        private int ClientId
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
        private UserLogin UserLogin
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

        private string UserName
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
        /// <returns>SystemAdmintracking Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingIndexes() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "8";
            systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(systemadmintrackingFieldsResponse);
        }

        /// <summary>
        /// SystemAdmintrackingControls.
        /// </summary>
        /// <returns>SystemAdmintracking Indexes.</returns>
        [Route("{tablename}/controls")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingControls() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "8";
            systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(systemadmintrackingFieldsResponse);
        }

        /// <summary>
        /// SystemAdmintrackingFieldsData.
        /// </summary>
        /// <param name="systemadmintrackingFieldsInput">SystemAdmintracking Fields Input.</param>
        /// <returns>SystemAdmintracking Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingFieldData()
        {
            bool editMode = false;
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int rowId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            if (rowId > 0)
            {
                editMode = true;
            }

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(tableId))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            response = SupplementalsHelper.GetSupplementalFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, rowId, tablename, tableId, editMode);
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

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml);

            return this.Ok(response);
        }
    }
}