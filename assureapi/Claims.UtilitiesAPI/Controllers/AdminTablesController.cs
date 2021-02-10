// <copyright file="AdminTablesController.cs" company="DXC">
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
    /// AdminTables Controller.
    /// </summary>
    [Route("admintables")]
    [ApiController]
    public class AdminTablesController : NonFDMBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdminTablesController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="administrativeTrackingAdaptor">The administrativeTrackingAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        public AdminTablesController(ITableManagerAdaptor tableManagerAdaptor,  IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider)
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
        /// GetAdmintables.
        /// </summary>
        /// <returns>List of Admintables.</returns>
        [Route("", Name = "admintables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingTables()
        {
            SupplementalListResponse adminTablesListResponse = new SupplementalListResponse();
            adminTablesListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.administrativeTrackingAdaptor, "false");
            adminTablesListResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(adminTablesListResponse);
        }

        /// <summary>
        /// AdmintrackingIndexes.
        /// </summary>
        /// <returns>Admintracking Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingIndexes() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse admintrackingFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "8";
            admintrackingFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(admintrackingFieldsResponse);
        }

        /// <summary>
        /// AdmintrackingControls.
        /// </summary>
        /// <returns>Admintracking Indexes.</returns>
        [Route("{tablename}/controls")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingControls() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse admintrackingFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "8";
            admintrackingFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(admintrackingFieldsResponse);
        }

        /// <summary>
        /// AdmintrackingFieldsData.
        /// </summary>
        /// <param name="admintrackingFieldsInput">Admintracking Fields Input.</param>
        /// <returns>Admintracking Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingFieldData()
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
        /// AdmintrackingFieldsData.
        /// </summary>
        /// <param name="admintrackingFieldsInput">suppmentals Fields Input.</param>
        /// <returns>Admintrackingt Field Data.</returns>
        [Route("{tablename}/controls")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAdmintrackingFieldData([FromBody] SupplementalsDataFieldsResponse admintrackingFieldsInput)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = 0;
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, admintrackingFieldsInput);

            return this.Ok(response);
        }

        /// <summary>
        /// AdmintrackingFieldsData.
        /// </summary>
        /// <param name="admintrackingFieldsInput">Admintracking Fields Input.</param>
        /// <returns>Admintracking Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateAdmintrackingFieldData([FromBody] SupplementalsDataFieldsResponse admintrackingFieldsInput)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, admintrackingFieldsInput);

            return this.Ok(response);
        }

        /// <summary>
        /// Admintracking Create Index.
        /// </summary>
        /// <param name="admintrackingIndexParams">admintracking Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAdmintrackingIndexes([FromBody] SupplementalsIndexParams admintrackingIndexParams)
        {
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = admintrackingIndexParams.SelectedFieldList;
            objRequest.IndexName = admintrackingIndexParams.IndexName;

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(objRequest.SelectedFieldList) || string.IsNullOrEmpty(objRequest.IndexName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse successResponse = SupplementalsHelper.SaveSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest);

            return this.Ok(successResponse);
        }

        /// <summary>
        /// Supplemental PV Upgrade.
        /// </summary>
        /// <returns>Boolean.</returns>
        [Route("{tablename}/powerview")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAdmintrackingPowerviews()
        {
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml);

            return this.Ok(response);
        }

        /// <summary>
        /// Create Table.
        /// </summary>
        /// <param name="tableParams">Table Params.</param>
        /// <returns>Success Response.</returns>
        [Route("", Name = "admintables_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateTable([FromBody] AdminTrackingParams tableParams)
        {
            string tableId = "8";
            if (string.IsNullOrEmpty(tableId) || string.IsNullOrEmpty(tableParams.SysTableName) || string.IsNullOrEmpty(tableParams.UserTableName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse response = SupplementalsHelper.CreateAdmintrackingTable(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tableParams, tableId);

            return this.Ok(response);
        }

        /// <summary>
        /// delete admintrackingtable
        /// </summary>
        /// <param name="tableName">Table name.</param>
        /// <param name="systemTable">System table name.</param>
        /// <returns>Table Deleted.</returns>
        [Route("{tableName}/{systemTable}")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteAdministrativeTable([FromRoute]string tableName, [FromRoute]string systemTable)
        {
            SuccessResponse response = new SuccessResponse();
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(systemTable))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            response = SupplementalsHelper.DeleteAdmintrackingTable(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tableName, systemTable);

            return this.Ok(response);
        }
    }
}