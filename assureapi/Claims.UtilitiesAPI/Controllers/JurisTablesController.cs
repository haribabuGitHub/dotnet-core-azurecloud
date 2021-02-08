// <copyright file="JurisTablesController.cs" company="DXC">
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
    /// JurisTables Controller.
    /// </summary>
    [Route("juristables")]
    [ApiController]
    public class JurisTablesController : NonFDMBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JurisTablesController"/> class.
        /// </summary>
        /// <param name="tableManagerAdaptor">The TableManagerAdaptor.</param>
        /// <param name="jurisdictionalDataAdaptor">The jurisdictionalDataAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        public JurisTablesController(ITableManagerAdaptor tableManagerAdaptor, IJurisdictionalDataAdaptor jurisdictionalDataAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.tableManagerAdaptor = tableManagerAdaptor ?? throw new ArgumentNullException(nameof(tableManagerAdaptor));
            this.jurisdictionalDataAdaptor = jurisdictionalDataAdaptor ?? throw new ArgumentNullException(nameof(jurisdictionalDataAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// The tableManagerAdaptor Interface.
        /// </summary>
        public ITableManagerAdaptor tableManagerAdaptor;

        /// <summary>
        /// The jurisdictionalDataAdaptor Interface.
        /// </summary>
        public IJurisdictionalDataAdaptor jurisdictionalDataAdaptor;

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
        /// GetJuristables.
        /// </summary>
        /// <returns>List of Juristables.</returns>
        [Route("", Name = "juristables_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisTables()
        {
            SupplementalListResponse jurisListResponse = new SupplementalListResponse();
            jurisListResponse = SupplementalsHelper.GetjurisdictiontableList(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.jurisdictionalDataAdaptor);
            jurisListResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(jurisListResponse);
        }

        /// <summary>
        /// JurisIndexes.
        /// </summary>
        /// <returns>Juris Indexes.</returns>
        [Route("{tablename}/indexes")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisIndexes() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse jurisFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "9";
            jurisFieldsResponse = SupplementalsHelper.GetSupplementalIndexes(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(jurisFieldsResponse);
        }

        /// <summary>
        /// JurisControls.
        /// </summary>
        /// <returns>Juris Indexes.</returns>
        [Route("{tablename}/controls")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisControls() // p_objRequest.QueryString = Catastrophe%20Supplemental|CATASTROPHE_SUPP
        {
            SupplementalsFieldsResponse jurisFieldsResponse = new SupplementalsFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableType = "9";
            jurisFieldsResponse = SupplementalsHelper.GetSupplementalControls(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableType);

            return this.Ok(jurisFieldsResponse);
        }

        /// <summary>
        /// JurisFieldsData.
        /// </summary>
        /// <param name="jurisFieldsInput">Juris Fields Input.</param>
        /// <returns>Juris Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisFieldData()
        {
            bool editMode = false;
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "9";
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
        /// JurisFieldsData.
        /// </summary>
        /// <param name="jurisFieldsInput">Juris Fields Input.</param>
        /// <returns>Juris Field Data.</returns>
        [Route("{tablename}/controls/{controlId}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateJurisFieldData([FromBody] SupplementalsDataFieldsResponse jurisFieldsInput)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "9";
            int controlId = Conversion.ConvertStrToInteger((string)this.Request.RouteValues["controlId"]);
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            response = SupplementalsHelper.UpdateFieldData(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, controlId, tablename, tableId, supplementalXml, jurisFieldsInput);

            return this.Ok(response);
        }

        /// <summary>
        /// Juris Create Index.
        /// </summary>
        /// <param name="jurisIndexParams">juris Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("{tablename}/indexes", Name = "juristables_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveJurisIndexes([FromBody] SupplementalsIndexParams jurisIndexParams)
        {
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
            SupplementalsIndexParams objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
            string tablename = (string)this.Request.RouteValues["tablename"];
            objRequest.SysTableName = tablename;
            objRequest.SelectedFieldList = jurisIndexParams.SelectedFieldList;
            objRequest.IndexName = jurisIndexParams.IndexName;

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
        public IActionResult SaveJurisPowerviews()
        {
            string tablename = (string)this.Request.RouteValues["tablename"];
            string tableId = "9";
            string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");

            SuccessResponse response = SupplementalsHelper.SaveSupplementalPowerviews(this.UserLogin, this.ClientId, this.configKeys, this.connectionStringKeys, this.tableManagerAdaptor, tablename, tableId, supplementalXml);

            return this.Ok(response);
        }
    }
}