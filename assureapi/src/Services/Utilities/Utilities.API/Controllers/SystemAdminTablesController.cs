// <copyright file="SystemAdminTablesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;

    /// <summary>
    /// SystemAdminTables Controller.
    /// </summary>
    [Route("systemadmintables")]
    [ApiController]
    public class SystemAdminTablesController : NonFdmBaseController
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
        /// Initializes a new instance of the <see cref="SystemAdminTablesController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="administrativeTrackingAdaptor">The administrativeTrackingAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public SystemAdminTablesController(ITableManagerAdaptor tableManagerAdaptor,  IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.administrativeTrackingAdaptor = administrativeTrackingAdaptor ?? throw new ArgumentNullException(nameof(administrativeTrackingAdaptor));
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
            Dictionary<string, int> paging = new Dictionary<string, int>();
            int recordPerPage = RequestParmaHelper.GetPageSize(this.UserLogin, this.Configuration, this.ConnectionStrings);
            RequestParmaHelper.ProcessQueryData(this.Request, recordPerPage, out string format, out int pageSize, out int start);
            string viewType = CommonFunctions.GetQueryString(this.Request, "view") != string.Empty ? CommonFunctions.GetQueryString(this.Request, "view") : string.Empty;
            paging.Add("pageSize", pageSize);
            paging.Add("start", start);
            SupplementalListResponse systemadminTablesListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.administrativeTrackingAdaptor, "true", paging, viewType);
            systemadminTablesListResponse.Options = this.CreateAccessLinks(string.Empty);
            if (systemadminTablesListResponse.Listrow != null)
            {
                start--;
                systemadminTablesListResponse.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, systemadminTablesListResponse.Listrow.PageSize, this.HttpContextAccessor, systemadminTablesListResponse.Listrow.TotalRecords, Configuration, format);
            }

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
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableType);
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
            SupplementalsFieldsResponse systemadmintrackingFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableType);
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

            if (string.IsNullOrEmpty(tablename))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SupplementalsDataFieldsResponse response = SupplementalsHelper.GetSupplementalFieldData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, rowId, tablename, tableId, editMode);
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
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = 0;
            string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, systemadmintrackingFieldsInput);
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
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "8";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, systemadmintrackingFieldsInput);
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
            Dictionary<string, string> requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = systemadmintrackingIndexParams.SelectedFieldList;
            objRequest.IndexName = systemadmintrackingIndexParams.IndexName;
            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(objRequest.SelectedFieldList) || string.IsNullOrEmpty(objRequest.IndexName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse successResponse = SupplementalsHelper.SaveSupplementalIndexes(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, objRequest);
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
            string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableId, supplementalXml, this.AuthenticationToken);

            return this.Ok(response);
        }
    }
}