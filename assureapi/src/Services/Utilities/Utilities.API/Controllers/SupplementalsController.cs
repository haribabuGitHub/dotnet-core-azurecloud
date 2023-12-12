// <copyright file="SupplementalsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Settings;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;
	using Claims.ExceptionTypes;

    /// <summary>
    /// Supplementals Controller.
    /// </summary>
    [Route("supplementaltables")]
    [ApiController]
    public class SupplementalsController : NonFdmBaseController
    {
        /// <summary>
        /// The supplementalDataAdaptor Interface.
        /// </summary>
        private readonly ISupplementalDataAdaptor supplementalDataAdaptor;

        /// <summary>
        /// The tableManagerAdaptor Interface.
        /// </summary>
        private readonly ITableManagerAdaptor tableManagerAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupplementalsController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="supplementalDataAdaptor">The supplementalDataAdaptor.</param>
        /// <param name="jurisdictionalDataAdaptor">The jurisdictionalDataAdaptor.</param>
        /// <param name="administrativeTrackingAdaptor">The administrativeTrackingAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public SupplementalsController(ITableManagerAdaptor tableManagerAdaptor, ISupplementalDataAdaptor supplementalDataAdaptor, IJurisdictionalDataAdaptor jurisdictionalDataAdaptor, IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.supplementalDataAdaptor = supplementalDataAdaptor ?? throw new ArgumentNullException(nameof(supplementalDataAdaptor));
        }

        /// <summary>
        /// GetSupplementals.
        /// </summary>
        /// <returns>List of Supplementals.</returns>
        [Route("", Name = "supplementals_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementals()
        {
            int recordPerPage = RequestParmaHelper.GetPageSize(this.UserLogin, this.Configuration, this.ConnectionStrings);
            RequestParmaHelper.ProcessQueryData(this.Request, recordPerPage, out string format, out int pageSize, out int start);
            string viewType = CommonFunctions.GetQueryString(this.Request, "view") != string.Empty ? CommonFunctions.GetQueryString(this.Request, "view") : string.Empty;
            SupplementalListResponse supplementalListResponse = SupplementalsHelper.GetSupplementalList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.supplementalDataAdaptor, pageSize, start, viewType);
            supplementalListResponse.Options = this.CreateAccessLinks(string.Empty);
            if (supplementalListResponse.Listrow != null)
            {
                start--;
                supplementalListResponse.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, supplementalListResponse.Listrow.PageSize, this.HttpContextAccessor, supplementalListResponse.Listrow.TotalRecords, this.Configuration, format);
            }

            return this.Ok(supplementalListResponse);
        }

        /// <summary>
        /// SupplementalIndexes.
        /// </summary>
        /// <param name="tablename">Suppmental table name.</param>
        /// <returns>Supplemental Indexes.</returns>
        [HttpGet("{tablename}/indexes")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementalIndexes(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "6";
            SupplementalsFieldsResponse supplementalsFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableType);
            return this.Ok(supplementalsFieldsResponse);
        }

        /// <summary>
        /// Supplemental table controls.
        /// </summary>
        /// <param name="tablename">Suppmental table name.</param>
        /// <returns>Supplemental controls for a table.</returns>
        [HttpGet("{tablename}/controls")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementalControls(string tablename)
        {
            tablename = tablename.ToUpper();
            string tableType = "6";
            SupplementalsFieldsResponse supplementalsFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableType);
            return this.Ok(supplementalsFieldsResponse);
        }

        /// <summary>
        /// SupplementalFieldsData.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">suppmentals Fields Input.</param>
        /// <returns>Supplemental Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFieldData()
        {
            bool editMode = false;
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
            int rowId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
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
        /// SupplementalFieldsData.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">suppmentals Fields Input.</param>
        /// <returns>Supplemental Field Data.</returns>
        [Route("{tablename}/controls", Name = "supplementals_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveFieldData([FromBody] SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
            int controlId = 0;
            string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, supplementalsDataFieldsIn);
            return this.Ok(response);
        }

        /// <summary>
        /// SupplementalFieldsData.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">suppmentals Fields Input.</param>
        /// <returns>Supplemental Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateFieldData([FromBody] SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");
            SupplementalsDataFieldsResponse response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, supplementalsDataFieldsIn);
            return this.Ok(response);
        }

        /// <summary>
        /// Get supplemental grid data.
        /// </summary>
        /// <param name="supplementalGridInput">Supplemental grid input.</param>
        /// <returns>Supplemental Grid.</returns>
        [Route("grids/{gridId}/fields")]
        [HttpPost]
        public IActionResult GetSupplementalGridData([FromBody] SupplementalGridInput supplementalGridInput)
        {
            int rowId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["gridId"]);
            SupplementalGrid response = SupplementalsHelper.GetGridfields(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, supplementalGridInput, rowId, this.HttpContextAccessor);
            return this.Ok(response);
        }

        /// <summary>
        /// SupplementalIndex.
        /// </summary>
        /// <returns>Supplemental Indexes List.</returns>
        [Route("tables/{tablename}/indexes", Name = "Indexes")]
        [HttpGet]
        public IActionResult GetIndexes()
        {
            Dictionary<string, string> requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string[] parsedUrl = this.Request.Path.Value.Split("/");
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            if (Array.Exists(parsedUrl, x => !SupplementalsHelper.MatchHTMLTagPattern(x)))
            {
                throw new RMAppException("Access Denied");
            }

            SupplementalsIndexResponse response = SupplementalsHelper.GetIndexes(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, objRequest);
            return this.Ok(response);
        }

        /// <summary>
        /// Supplemental Create Index.
        /// </summary>
        /// <param name="supplementalsIndexParams">supplementals Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSupplementalIndexes([FromBody] SupplementalsIndexParams supplementalsIndexParams)
        {
            Dictionary<string, string> requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = supplementalsIndexParams.SelectedFieldList;
            objRequest.IndexName = supplementalsIndexParams.IndexName;

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(objRequest.SelectedFieldList) || string.IsNullOrEmpty(objRequest.IndexName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse successResponse = SupplementalsHelper.SaveSupplementalIndexes(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, objRequest);

            return this.Ok(successResponse);
        }

        /// <summary>
        /// Swap Field.
        /// </summary>
        /// <param name="supplementalsSwap">supplementalsSwap.</param>
        /// <returns>supplementals Swap Response.</returns>
        [Route("swap")]
        [HttpPost]
        public IActionResult SwapFields([FromBody] SupplementalsSwap supplementalsSwap)
        {
            SuccessResponse successResponse = SupplementalsHelper.SwapFields(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, supplementalsSwap);
            return this.Ok(successResponse);
        }

        /// <summary>
        /// Supplemental PV Upgrade.
        /// </summary>
        /// <returns>Boolean.</returns>
        [Route("tables/{tablename}/tabletype/{type:int}/powerview")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSupplementalPowerviews()
        {
             string[] parsedUrl = this.Request.Path.Value.Split("/");
             string tablename = (string)this.Request.RouteValues["tablename"];
             string tableId = this.Request.RouteValues["type"].ToString();
             string supplementalXml = this.Configuration.GetValue<string>("FileDirectory:SupplementalXml");
             if (Array.Exists(parsedUrl, x => !SupplementalsHelper.MatchHTMLTagPattern(x)))
             {
               throw new RMAppException("Access Denied");
             }

             SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tablename, tableId, supplementalXml, this.AuthenticationToken);
             return this.Ok(response);
        }

        /// <summary>
        /// make .
        /// </summary>
        /// <param name="tableParams">Table Params.</param>
        /// <returns>Success Response.</returns>
        [Route("markFieldsFasreportable")]
        [HttpPatch]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult MarkFieldsFasreportable()
        {
            string sysTableName = this.Request.Query.TryGetValue("sysTableName", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;
            string tableType = this.Request.Query.TryGetValue("tableType", out StringValues tabletype) ? Convert.ToString(tabletype.ToString()) : string.Empty;
            bool chkAllFASReportable = this.Request.Query.TryGetValue("enableFas", out StringValues fasFlag) && Conversion.ConvertStrToBool(fasFlag);
            SuccessResponse response = SupplementalsHelper.UpdateAllFASFields(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, sysTableName, tableType, chkAllFASReportable);
            return this.Ok(response);
        }

        /// <summary>
        /// delete admintrackingtable.
        /// </summary>
        /// <param name="tableName">Table name.</param>
        /// <param name="systemTable">System table name.</param>
        /// <returns>Table Deleted.</returns>
        [Route("admintrackingtables/{tableName}/{systemTable}")]
        [HttpDelete]
        public IActionResult DeleteAdministrativeTable([FromRoute]string tableName, [FromRoute]string systemTable)
        {
            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(systemTable))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse response = SupplementalsHelper.DeleteAdmintrackingTable(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, tableName, systemTable);
            return this.Ok(response);
        }

        /// <summary>
        /// AdministrativeTableDisplayFields.
        /// </summary>
        /// <returns>displayField.</returns>
        [Route("administrativetablefields")]
        [HttpGet]
        public IActionResult GetAdministrativeTableDisplayFields()
        {
            string userTableName = this.Request.Query.TryGetValue("UserTable", out StringValues usrTable) ? Convert.ToString(usrTable.ToString()) : string.Empty;
            string sysTableName = this.Request.Query.TryGetValue("AdminTables", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;
            sysTableName = sysTableName.Split('~')[1];
            List<ListItem> displayField = SupplementalsHelper.GetAdministrativeTableDisplayFields(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, userTableName, sysTableName);
            return this.Ok(displayField);
        }

        /// <summary>
        /// Get supplementals Field Text.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">supplementalsDataFieldsIn.</param>
        /// <returns>gaListType.</returns>
        [Route("fields/fieldtext")]
        [HttpGet]
        public IActionResult GetsupplementalFieldText([FromBody] SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            string sourceFieldText = this.Request.Query.TryGetValue("SourceFieldText", out StringValues usrTable) ? Convert.ToString(usrTable.ToString()) : string.Empty;
            string sourceFieldValue = this.Request.Query.TryGetValue("SourceFieldValue", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;
            string sourceListType = SupplementalsHelper.GetsupplementalFieldText(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, supplementalsDataFieldsIn, sourceFieldText, sourceFieldValue);
            return this.Ok(sourceListType);
        }

        /// <summary>
        /// FieldTypeChangeFileCombo.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">supplementalsDataFieldsIn.</param>
        /// <returns>SupplementalsDataFieldsResponse.</returns>
        [Route("comboboxdata")]
        [HttpPost]
        public IActionResult GetFieldTypeonChangeData([FromBody] SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            SupplementalsDataFieldsResponse response = SupplementalsHelper.GetFieldTypeonChangeData(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.tableManagerAdaptor, supplementalsDataFieldsIn);
            return this.Ok(response);
        }
    }
}