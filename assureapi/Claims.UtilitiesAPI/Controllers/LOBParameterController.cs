// <copyright file="LOBParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// LOBParameter Controller Class.
    /// </summary>
    [Route("lineofbusinesses")]
    [ApiController]
    public class LOBParameterController : NonFDMBaseController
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
        public LOBParameterController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILogger<LOBParameterController> logger,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.logger = logger;
        }

        /// <summary>
        /// Gets LobParameter Settings.
        /// </summary>
        /// <param name="lobCode">LOB Code.</param>
        /// <returns>LobParameter Settings.</returns>
        [Route("{lobCode:int}")]
        [HttpGet]
        public IActionResult GetLobParameter([FromRoute]int lobCode)
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            LOBParameter lobParameter = new LOBParameter();
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = lobCode;
            this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter);
            objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(lobParameter);
        }

        /// <summary>
        /// Saves LobParameter Setting.
        /// </summary>
        /// <param name="lobCode">Line of business code.</param>
        /// <param name="lobParameter">Line of business parameter instance.</param>
        /// <returns>LobParameter Setting.</returns>
        [Route("{lobCode:int}")]
        [HttpPut]
        public IActionResult SaveLobParameter(int lobCode, [FromBody]LOBParameter lobParameter)
        {
            XElement xmlTemplate = null;
            LobParameterHelper objLobParameterHelper = new LobParameterHelper();
            lobParameter.LineOfBusiness = lobCode;
            objLobParameterHelper.PreSaveLobParameter(lobParameter);
            this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out string sreturnValue, true, true, lobParameter);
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
    }
}