// <copyright file="LOBParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// LOBParameter Controller Class.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LOBParameterController : NonFDMBaseController
    {
        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="LOBParameterController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting Keys.</param>
        /// <param name="connectionStringProvider">Connection String List.</param>
        public LOBParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
            : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                LOBParameter lobParameter = new LOBParameter();
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                lobParameter.LineOfBusiness = lobCode;
                this.CallCWS("LOBParmsAdaptor.Get", xmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                if (this.Errors.Count > 0)
                {
                    return this.Ok(this.Errors[0].ErrorDescription);
                }

                return new OkObjectResult(lobParameter);
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Saves LobParameter Setting.
        /// </summary>
        /// <param name="lobParameter">LobParameter Instance.</param>
        /// <returns>LobParameter Setting.</returns>
        [Route("")]
        [HttpPost]
        public IActionResult SaveLobParameter([FromBody]LOBParameter lobParameter)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                objLobParameterHelper.PreSaveLobParameter(lobParameter);
                this.CallCWS("LOBParmsAdaptor.Save", xmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                if (this.Errors.Count > 0)
                {
                    return this.Ok(this.Errors[0].ErrorDescription);
                }

                return new OkObjectResult(lobParameter);
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                this.CallCWS("LOBParmsAdaptor.UpdateSysClaimTypeReserve", xmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                if (this.Errors.Count > 0)
                {
                    return this.Ok(this.Errors[0].ErrorDescription);
                }

                return new OkObjectResult(lobParameter);
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Get Printer Paper Source.
        /// </summary>
        /// <param name="printerName">printer Name.</param>
        /// <returns>Printer Paper Source.</returns>
        [Route("printerPaperSource")]
        [HttpGet]
        public IActionResult GetPrinterPaperSource([FromQuery]string printerName)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                if (!string.IsNullOrEmpty(printerName))
                {
                    return new OkObjectResult(objLobParameterHelper.LoadPaperBin(printerName));
                }

                return new NotFoundObjectResult(printerName);
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDuplicateClaimCriteria(lobCode, criteriaId, noOfDays, this.UserLogin, this.configKeys, this.AuthenticationToken));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDuplicatePolicyCriteria(lobCode, criteriaId, noOfDays, this.UserLogin, this.configKeys, this.AuthenticationToken));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                return new OkObjectResult(objLobParameterHelper.GetDedResMappingDetails(lobCode, this.UserLogin, objCache));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDedReserveMapping(lobCode, objDeductibleReserveMapping, this.UserLogin));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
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
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.DeleteDedReserveMapping(lobCode, deductibleMappingId, this.UserLogin));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }
    }
}