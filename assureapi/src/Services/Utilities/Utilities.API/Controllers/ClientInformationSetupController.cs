// <copyright file="ClientInformationSetupController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// Client Information Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ClientInformationSetupController : NonFdmBaseController
    {
        /// <summary>
        /// IClientInformationSetup.
        /// </summary>
        private readonly IClientInformationSetup clientInformationSetup;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientInformationSetupController"/> class.
        /// </summary>
        /// <param name="clientInformationSetup">Client Information Setup.</param>
        /// <param name="sharedServices">the shared services.</param>
        /// <param name="commonService">the commonservice.</param>
        public ClientInformationSetupController(IClientInformationSetup clientInformationSetup, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.clientInformationSetup = clientInformationSetup ?? throw new ArgumentNullException(nameof(clientInformationSetup));
        }

        /// <summary>
        /// GetClientInformationSetup.
        /// </summary>
        /// <returns>Client Information Setup.</returns>
        [HttpGet]
        [Route("", Name = "clientinformationsetup_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetClientInformationSetup()
        {
            ClientInformationModel clientInformation = new ClientInformationModel();
            this.CallCWS("ClientInformationAdaptor.Get", null, out _, true, true, clientInformation, "clientinformationsetup");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            new ClientInformationSetup().LoadData(this.UserLogin, this.Configuration, clientInformation, this.AuthenticationToken, this.ConnectionStrings);
            return new OkObjectResult(clientInformation);
        }

        /// <summary>
        /// Save Client Informarion Setup.
        /// </summary>
        /// <param name="clientInformation">Client Information Setup Object.</param>
        /// <returns>SaveClientInformarion.</returns>
        [HttpPut]
        [Route("", Name = "clientinformationsetup_update")]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult SaveClientInformationSetup([FromBody] ClientInformationModel clientInformation)
        {
            this.CallCWS("ClientInformationAdaptor.Save", null, out _, true, true, clientInformation, "clientinformationsetup");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(clientInformation);
        }

        /// <summary>
        /// Gets MMSEA Medicare List.
        /// </summary>
        /// <returns>MMSEA Medicare List.</returns>
        [Route("mmseamedicares")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMMSEADataList()
        {
            string format = "all";
            MmseaMedicare mmseaMedicare = new MmseaMedicare();
            List<CmmseaModel> lstMMSEAMedicare = this.clientInformationSetup.GetMMSEAMedicareList(this.UserLogin, this.Configuration, this.ConnectionStrings);
            mmseaMedicare.Embedded = new MmseaMedicareList() { MMSEAList = lstMMSEAMedicare };
            int count = lstMMSEAMedicare != null && lstMMSEAMedicare.Count > 0 ? mmseaMedicare.Embedded.MMSEAList.Count : 0;
            mmseaMedicare.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, count, this.HttpContextAccessor, count, this.Configuration, format);
            return new OkObjectResult(mmseaMedicare);
        }

        /// <summary>
        /// Create MMSEA Medicare List.
        /// </summary>
        /// <param name="cmmseaModel">Cmmsea Model class Instance.</param>
        /// <returns>MMSEA Medicare List.</returns>
        [Route("mmseamedicares")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult AddMMSEAMedicare([FromBody] CmmseaModel cmmseaModel)
        {
            this.clientInformationSetup.CheckClientRRE(cmmseaModel, this.UserLogin, this.Configuration, this.ConnectionStrings);
            bool success = this.clientInformationSetup.CreateMMSEAMedicareList(cmmseaModel, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Saves MMSEA Medicare List.
        /// </summary>
        /// <param name="cmmseaModel">Cmmsea Model class Instance.</param>
        /// <param name="rowId">MMSEA Medicare RowId.</param>
        /// <returns>MMSEA Medicare List.</returns>
        [Route("mmseamedicares/{rowId}")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateMMSEAMedicare([FromBody] CmmseaModel cmmseaModel, [FromRoute] int rowId)
        {
            cmmseaModel.EntMMSEARowID = rowId;
            bool success = this.clientInformationSetup.SaveMMSEAMedicareList(cmmseaModel, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Delete MMSEA Medicare.
        /// </summary>
        /// <param name="rowId">MMSEA Medicare RowId.</param>
        /// <returns>MMSEA Medicare List.</returns>
        [Route("mmseamedicares/{rowId}")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteMMSEAMedicare([FromRoute] int rowId)
        {
            bool success = this.clientInformationSetup.DeleteMMSEAMedicareRow(rowId, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return new OkObjectResult(success);
        }
    }
}
