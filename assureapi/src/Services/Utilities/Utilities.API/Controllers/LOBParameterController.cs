// <copyright file="LOBParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// LOBParameter Controller Class.
    /// </summary>
    [Route("lineofbusinesses")]
    [ApiController]
    public class LOBParameterController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<LOBParameterController> logger;

        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// the httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="LOBParameterController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Keys.</param>
        /// <param name="connectionStringProvider">Connection String List.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="fileProvider">File provider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public LOBParameterController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILogger<LOBParameterController> logger,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor,
            IFileProvider fileProvider,
            ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.logger = logger;
        }

        /// <summary>
        /// Gets General Claim Parameter Settings.
        /// </summary>
        /// <returns>General Claim Parameter Settings.</returns>
        [Route("GC", Name = "generalclaimparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "generalclaimparameter")]
        public IActionResult GetGeneralClaimParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.GC;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "generalclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }


        /// <summary>
        /// Gets Health Claim Parameter Settings.
        /// </summary>
        /// <returns>Health Claim Parameter Settings.</returns>
        [Route("HC", Name = "healthclaimparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "healthclaimparameter")]
        public IActionResult GetHealthClaimParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.HC;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "healthclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Gets Life Claim Parameter Settings.
        /// </summary>
        /// <returns>Life Claim Parameter Settings.</returns>
        [Route("LC", Name = "lifeclaimparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "lifeclaimparameter")]
        public IActionResult GetLifeClaimParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.LC;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "lifeclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Get Non-Occupational Parameter.
        /// </summary>
        /// <returns>Non-Occupational Parameter.</returns>
        [Route("DI", Name = "nonoccparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "nonoccparameter")]
        public IActionResult GetNonoccupationalParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.DI;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "nonoccparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Gets Property Claim Parameter Settings.
        /// </summary>
        /// <returns>Property Claim Parameter Settings.</returns>
        [Route("PC", Name = "propertyclaimparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "propertyclaimparameter")]
        public IActionResult GetPropertyClaimParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.PC;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "propertyclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Gets Vehicle Settings.
        /// </summary>
        /// <returns>Vehicle Settings.</returns>
        [Route("VA", Name = "vehicleclaimparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "vehicleclaimparameter")]
        public IActionResult GetVehicleParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.VA;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "vehicleclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Gets Worker's Compenstation Parameter Settings.
        /// </summary>
        /// <returns>Worker's Compenstation Parameter Settings.</returns>
        [Route("WC", Name = "workercompparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "workercompparameter")]
        public IActionResult GetWorkerCompenstationParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.WC;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter, "workercompparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves General Claim Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>General Claim Parameter Setting.</returns>
        [Route("GC", Name = "generalclaimparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "generalclaimparameter")]
        public IActionResult SaveGeneralClaimParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.GC;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "generalclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Health Claim Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>Health Claim Parameter Setting.</returns>
        [Route("HC", Name = "healthclaimparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "healthclaimparameter")]
        public IActionResult SaveHealthClaimParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.HC;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "healthclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Life Claim Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>LobParameter Setting.</returns>
        [Route("LC", Name = "lifeclaimparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "lifeclaimparameter")]
        public IActionResult SaveLifeClaimParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.LC;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "lifeclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Non-Occuptional Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>LobParameter Setting.</returns>
        [Route("DI", Name = "nonoccparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "nonoccparameter")]
        public IActionResult SaveNonOccuptionalParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.DI;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "nonoccparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Property Claim Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>LobParameter Setting.</returns>
        [Route("PC", Name = "propertyclaimparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "propertyclaimparameter")]
        public IActionResult SavePropertyClaimParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.PC;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "propertyclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Worker's Compenstation Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>Worker's Compenstation Parameter Setting.</returns>
        [Route("WC", Name = "workercompparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "workercompparameter")]
        public IActionResult SaveWorkerCompenstationParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.WC;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "workercompparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves Vehicle Parameter Setting.
        /// </summary>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>Vehicle Parameter Setting.</returns>
        [Route("VA", Name = "vehicleclaimparameter_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "vehicleclaimparameter")]
        public IActionResult SaveVehicleClaimParameter([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = (int)LOBCode.VA;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter, "vehicleclaimparameter");
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves ClaimTypeReserve.
        /// </summary>
        /// <param name="lobParameter">lobParameter instance.</param>
        /// <returns>ClaimTypeReserve.</returns>
        [Route("{lobCode:int}/ClaimTypeReserve")]
        [HttpPost]
        public IActionResult SaveClaimTypeReserve([FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            this.CallCWS("LOBParmsAdaptor.UpdateSysClaimTypeReserve", xmlTemplate, out sreturnValue, true, true, lobParameter);
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Get Printer Paper Source.
        /// </summary>
        /// <param name="printerName">printer Name.</param>
        /// <returns>Printer Paper Source.</returns>
        [Route("paperbins")]
        [HttpGet]
        public IActionResult GetPrinterPaperSource([FromQuery]string printerName)
        {
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            if (string.IsNullOrEmpty(printerName))
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(objLobParameterHelper.LoadPaperBin(printerName));
        }

        /// <summary>
        /// Saves Duplicate Claim Criteria.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="criteriaId">criteria Id.</param>
        /// <param name="noOfDays">No Of Days.</param>
        /// <returns>Duplicate Claim Criteria.</returns>
        [Route("{lobCode:int}/duplicateClaimCriteria/{criteriaId}")]
        [HttpPost]
        public IActionResult UpdateDuplicateClaimCriteria([FromRoute]int lobCode, [FromRoute]int criteriaId, [FromQuery]int noOfDays)
        {
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            return new OkObjectResult(objLobParameterHelper.SaveDuplicateClaimCriteria(lobCode, criteriaId, noOfDays, this.UserLogin, this.configKeys, this.AuthenticationToken));
        }

        /// <summary>
        /// Saves Duplicate Policy Criteria.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="criteriaId">criteria Id.</param>
        /// <param name="noOfDays">No Of Days.</param>
        /// <returns>Duplicate Policy Criteria.</returns>
        [Route("{lobCode:int}/duplicatePolicyCriteria/{criteriaId}")]
        [HttpPost]
        public IActionResult UpdateDuplicatePolicyCriteria([FromRoute]int lobCode, [FromRoute]int criteriaId, [FromQuery]int noOfDays)
        {
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            return new OkObjectResult(objLobParameterHelper.SaveDuplicatePolicyCriteria(lobCode, criteriaId, noOfDays, this.UserLogin, this.configKeys, this.AuthenticationToken));
        }

        /// <summary>
        /// Gets Deductible Reserve Mappings.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <returns>Deductible Reserve Mappings.</returns>
        [Route("{lobCode:int}/deductibleReserveMappings")]
        [HttpGet]
        public IActionResult GetDeductibleReserveMappings([FromRoute]int lobCode)
        {
            string format = "all";
            ReserveMapping objReserveMapping = new ReserveMapping();
            List<DeductibleReserveMapping> lstDeductibleReserveMapping = new List<DeductibleReserveMapping>();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            lstDeductibleReserveMapping = objLobParameterHelper.GetDedResMappingDetails(lobCode, this.UserLogin, objCache);
            objReserveMapping._embedded = new ReserveMappingList() { DeductibleReserves = lstDeductibleReserveMapping };
            objReserveMapping._links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, objReserveMapping._embedded.DeductibleReserves.Count, this.httpContextAccessor, objReserveMapping._embedded.DeductibleReserves.Count, this.configKeys, format);
            return new OkObjectResult(objReserveMapping);
        }

        /// <summary>
        /// Saves Deductible Reserve Mappings.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="objDeductibleReserveMapping">Deductible Reserve Mappings Instance.</param>
        /// <returns>Deductible Reserve Mappings.</returns>
        [Route("{lobCode:int}/deductibleReserveMappings")]
        [HttpPut]
        public IActionResult AddDeductibleReserveMappings([FromRoute]int lobCode, [FromBody]DeductibleReserveMapping objDeductibleReserveMapping)
        {
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            return new OkObjectResult(objLobParameterHelper.SaveDedReserveMapping(lobCode, objDeductibleReserveMapping, this.UserLogin));
        }

        /// <summary>
        /// Deletes Deductible Reserve Mappings.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="deductibleMappingId">Deductible Reserve Mappings Id.</param>
        /// <returns>True if deleted.</returns>
        [Route("{lobCode:int}/deductibleReserveMappings/{deductibleMappingId:int}")]
        [HttpDelete]
        public IActionResult DeleteDeductibleReserveMappings([FromRoute]int lobCode, [FromRoute]int deductibleMappingId)
        {
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            return new OkObjectResult(objLobParameterHelper.DeleteDedReserveMapping(lobCode, deductibleMappingId, this.UserLogin));
        }

        /// <summary>
        /// Gets Vehicle Settings.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <param name="claimtype">claimtype</param>
        /// <param name="specifyReserveByClaimType">reservetype.</param>
        /// <returns>Reserve Types.</returns>
        [Route("{lobCode:int}/claimTypes/{claimType:int}/Reserves")]
        [HttpGet]
        public IActionResult GetReserveTypes([FromRoute] int lobCode, [FromRoute] int claimtype, [FromQuery] bool specifyReserveByClaimType)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = lobCode;
            lobParameter.ClaimType = claimtype;
            lobParameter.ReservesByClaimType = specifyReserveByClaimType;
            this.CallCWS("LOBParmsAdaptor.GetReserveType", xmlTemplate, out sreturnValue, true, true, lobParameter);
            objLobParameterHelper.LoadReserveType(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter.ReserveTypeCodeList);
        }
    }
}