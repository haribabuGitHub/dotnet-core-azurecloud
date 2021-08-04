// <copyright file="AdminTablesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;

    /// <summary>
    /// AdminTables Controller.
    /// </summary>
    [Route("admintables")]
    [ApiController]
    public class AdminTablesController : NonFdmBaseController
    {
        /// <summary>
        /// The tableManagerAdaptor Interface.
        /// </summary>
        private readonly ITableManagerAdaptor tableManagerAdaptor;

        /// <summary>
        /// The administrativeTrackingAdaptor Interface.
        /// </summary>
        private readonly IAdministrativeTrackingAdaptor administrativeTrackingAdaptor;

        /// <summary>
        /// The configurations.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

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
        /// <param name="fileProvider">The file provider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 9 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public AdminTablesController(ITableManagerAdaptor tableManagerAdaptor, IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.administrativeTrackingAdaptor = administrativeTrackingAdaptor ?? throw new ArgumentNullException(nameof(administrativeTrackingAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
            SupplementalListResponse adminTablesListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.administrativeTrackingAdaptor, "false");
            adminTablesListResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(adminTablesListResponse);
        }

        /// <summary>
        /// Admin tracking indexes.
        /// </summary>
        /// <param name="tablename">Admin tracking table name.</param>
        /// <returns>The admin tracking indexes.</returns>
        [HttpGet("{tablename}/indexes")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingIndexes(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "8";
            SupplementalsFieldsResponse admintrackingFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(admintrackingFieldsResponse);
        }

        /// <summary>
        /// Admin tracking controls.
        /// </summary>
        /// <param name="tablename">Admin tracking table name.</param>
        /// <returns>the admin tracking controls.</returns>
        [HttpGet("{tablename}/controls")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingControls(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "8";
            SupplementalsFieldsResponse admintrackingFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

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

            if (string.IsNullOrEmpty(tablename))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SupplementalsDataFieldsResponse response = SupplementalsHelper.GetSupplementalFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, rowId, tablename, tableId, editMode);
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
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = 0;
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, admintrackingFieldsInput);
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
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, admintrackingFieldsInput);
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
            Dictionary<string, string> requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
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
            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml, this.AuthenticationToken);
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
            if (string.IsNullOrEmpty(tableParams.SysTableName) || string.IsNullOrEmpty(tableParams.UserTableName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse response = SupplementalsHelper.CreateAdmintrackingTable(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tableParams, tableId);
            return this.Ok(response);
        }

        /// <summary>
        /// delete admintrackingtable.
        /// </summary>
        /// <param name="tableName">Table name.</param>
        /// <param name="systemTable">System table name.</param>
        /// <returns>Table Deleted.</returns>
        [Route("{tableName}/{systemTable}")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteAdministrativeTable([FromRoute]string tableName, [FromRoute]string systemTable)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(systemTable))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse response = SupplementalsHelper.DeleteAdmintrackingTable(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tableName, systemTable);
            return this.Ok(response);
        }
    }
}