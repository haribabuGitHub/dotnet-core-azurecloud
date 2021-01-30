// <copyright file="SupplementalsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Claims.Application.RMUtilities;
    using Claims.BusinessAdaptor.Common;
    using Claims.BusinessAdaptor.RMUtilities;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Handlers.AccessHandler;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models.Supplements;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.CodeAnalysis.Differencing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// Supplementals Controller.
    /// </summary>
    [Route("supplementaltables")]
    [ApiController]
    public class SupplementalsController : NonFDMBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupplementalsController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="supplementalDataAdaptor">The supplementalDataAdaptor.</param>
        /// <param name="jurisdictionalDataAdaptor">The jurisdictionalDataAdaptor.</param>
        /// <param name="administrativeTrackingAdaptor">The administrativeTrackingAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        public SupplementalsController(ITableManagerAdaptor tableManagerAdaptor, ISupplementalDataAdaptor supplementalDataAdaptor, IJurisdictionalDataAdaptor jurisdictionalDataAdaptor, IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.supplementalDataAdaptor = supplementalDataAdaptor ?? throw new ArgumentNullException(nameof(supplementalDataAdaptor));
            this.administrativeTrackingAdaptor = administrativeTrackingAdaptor ?? throw new ArgumentNullException(nameof(administrativeTrackingAdaptor));
            this.jurisdictionalDataAdaptor = jurisdictionalDataAdaptor ?? throw new ArgumentNullException(nameof(jurisdictionalDataAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// The supplementalDataAdaptor Interface.
        /// </summary>
        public ISupplementalDataAdaptor supplementalDataAdaptor;

        /// <summary>
        /// The tableManagerAdaptor Interface.
        /// </summary>
        public ITableManagerAdaptor tableManagerAdaptor;

        /// <summary>
        /// The jurisdictionalDataAdaptor Interface.
        /// </summary>
        public IJurisdictionalDataAdaptor jurisdictionalDataAdaptor;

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
        /// GetSupplementals.
        /// </summary>
        /// <returns>List of Supplementals.</returns>
        [Route("", Name = "supplementals_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementals()
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            supplementalListResponse = SupplementalsHelper.GetSupplementalList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.supplementalDataAdaptor);
            return this.Ok(supplementalListResponse);
        }

        /// <summary>
        /// GetAdmintables.
        /// </summary>
        /// <returns>List of Admintables.</returns>
        [Route("admintables", Name = "admintables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAdmintrackingtables()
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            string isSysTable = this.Request.Query.TryGetValue("IsSystemTable", out StringValues isSystemTable) ? Convert.ToString(isSystemTable.ToString()) : "false";
            supplementalListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.administrativeTrackingAdaptor, isSysTable);
            return this.Ok(supplementalListResponse);
        }

        /// <summary>
        /// GetAdmintables.
        /// </summary>
        /// <returns>List of Admintables.</returns>
        [Route("systemadmintables", Name = "systemadmintables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSystemAdmintrackingtables()
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            string isSysTable = this.Request.Query.TryGetValue("IsSystemTable", out StringValues isSystemTable) ? Convert.ToString(isSystemTable.ToString()) : "false";
            supplementalListResponse = SupplementalsHelper.GetAdmintableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.administrativeTrackingAdaptor, isSysTable);
            return this.Ok(supplementalListResponse);
        }

        /// <summary>
        /// GetJurisdictiontables.
        /// </summary>
        /// <returns>List of Jurisdictiontables.</returns>
        [Route("juristables", Name = "juristables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisdictiontables()
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            supplementalListResponse = SupplementalsHelper.GetjurisdictiontableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.jurisdictionalDataAdaptor);
            return this.Ok(supplementalListResponse);
        }

        /// <summary>
        /// SupplementalIndexes.
        /// </summary>
        /// <returns>Supplemental Indexes.</returns>
        [Route("indexes")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementalIndexes() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse supplementalsFieldsResponse = new SupplementalsFieldsResponse();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SuppDataFieldsParams objRequest = CommonHelper.DictionaryToObject<SuppDataFieldsParams>(requestParams);
            string tableType = "6";
            supplementalsFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest.QueryString, tableType);

            return this.Ok(supplementalsFieldsResponse);
        }

        /// <summary>
        /// SupplementalIndexes.
        /// </summary>
        /// <returns>Supplemental Indexes.</returns>
        [Route("controls")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetSupplementalControls() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse supplementalsFieldsResponse = new SupplementalsFieldsResponse();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SuppDataFieldsParams objRequest = CommonHelper.DictionaryToObject<SuppDataFieldsParams>(requestParams);
            string tableType = "6";
            supplementalsFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest.QueryString, tableType);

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

            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SuppDataFieldsParams objRequest = CommonHelper.DictionaryToObject<SuppDataFieldsParams>(requestParams);
            bool editMode = false;
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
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
        /// SupplementalFieldsData.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">suppmentals Fields Input.</param>
        /// <returns>Supplemental Field Data.</returns>
        [Route("{tablename}/controls", Name = "supplementals_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveFieldData([FromBody] SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
            int controlId = 0;
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.SaveFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, supplementalsDataFieldsIn);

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
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "6";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, supplementalsDataFieldsIn);

            return this.Ok(response);
        }

        [Route("grid/{gridId}/fields")]
        [HttpPost]
        public IActionResult GetSupplementalGridData([FromBody] SupplementalGridInput supplementalGridInput)
        {
            SupplementalGrid response = new SupplementalGrid();
            int rowId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["gridId"]);
            response = SupplementalsHelper.GetGridfields(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, supplementalGridInput, rowId);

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
            SupplementalsIndexResponse response = new SupplementalsIndexResponse();
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            response = SupplementalsHelper.GetIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest);
            return this.Ok(response);
        }

        /// <summary>
        /// Supplemental Create Index.
        /// </summary>
        /// <param name="supplementalsIndexParams">supplementals Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("tables/{tablename}/indexes")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveSupplementalIndexes([FromBody] SupplementalsIndexParams supplementalsIndexParams)
        {
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = supplementalsIndexParams.SelectedFieldList;
            objRequest.IndexName = supplementalsIndexParams.IndexName;

            if (string.IsNullOrEmpty(tablename) || string.IsNullOrEmpty(objRequest.SelectedFieldList) || string.IsNullOrEmpty(objRequest.IndexName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse successResponse = SupplementalsHelper.SaveSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, objRequest);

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
            SuccessResponse successResponse = new SuccessResponse();

            successResponse = SupplementalsHelper.SwapFields(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, supplementalsSwap);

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
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = this.Request.RouteValues["type"].ToString();
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml);

            return this.Ok(response);
        }

        /// <summary>
        /// Create Table.
        /// </summary>
        /// <param name="tableParams">Table Params.</param>
        /// <returns>Success Response.</returns>
        [Route("tabletype/{type:int}/tables")]
        [HttpPost]
        public IActionResult CreateTable([FromBody] AdminTrackingParams tableParams)
        {
            string tableId = this.Request.RouteValues["type"].ToString();
            if (string.IsNullOrEmpty(tableId) || string.IsNullOrEmpty(tableParams.SysTableName) || string.IsNullOrEmpty(tableParams.UserTableName))
            {
                return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
            }

            SuccessResponse response = SupplementalsHelper.CreateAdmintrackingTable(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tableParams, tableId);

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
            bool chkAllFASReportable = this.Request.Query.TryGetValue("enableFas", out StringValues fasFlag) ? Conversion.ConvertStrToBool(fasFlag) : false;
            SuccessResponse response = SupplementalsHelper.UpdateAllFASFields(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, sysTableName, tableType, chkAllFASReportable);

            return this.Ok(response);
        }

        /// <summary>
        /// delete admintrackingtable
        /// </summary>
        /// <param name="tableName">Table name.</param>
        /// <param name="systemTable">System table name.</param>
        /// <returns>Table Deleted.</returns>
        [Route("admintrackingtables/{tableName}/{systemTable}")]
        [HttpDelete]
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

        /// <summary>
        /// AdministrativeTableDisplayFields.
        /// </summary>
        /// <returns>displayField.</returns>
        [Route("administrativetablefields")]
        [HttpGet]
        public IActionResult GetAdministrativeTableDisplayFields()
        {
            List<ListItem> displayField = new List<ListItem>();

            string userTableName = this.Request.Query.TryGetValue("UserTable", out StringValues usrTable) ? Convert.ToString(usrTable.ToString()) : string.Empty;
            string sysTableName = this.Request.Query.TryGetValue("AdminTables", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;

            sysTableName = sysTableName.Split('~')[1];
            displayField = SupplementalsHelper.GetAdministrativeTableDisplayFields(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, userTableName, sysTableName);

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
            string sourceListType = string.Empty;

            string sourceFieldText = this.Request.Query.TryGetValue("SourceFieldText", out StringValues usrTable) ? Convert.ToString(usrTable.ToString()) : string.Empty;
            string sourceFieldValue = this.Request.Query.TryGetValue("SourceFieldValue", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;
            sourceListType = SupplementalsHelper.GetsupplementalFieldText(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, supplementalsDataFieldsIn, sourceFieldText, sourceFieldValue);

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
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            response = SupplementalsHelper.GetFieldTypeonChangeData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, supplementalsDataFieldsIn);

            return this.Ok(response);
        }
    }
}