using System;
using System.Xml.Linq;
using Claims.Common;
using Claims.Model;
using Claims.UtilitiesAPI.Helpers;
using Claims.UtilitiesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace Claims.UtilitiesAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LOBParameterController : NonFDMBaseController
    {
        /// <summary>
        /// AppSetting Keys
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        public LOBParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider) : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        [Route("{lobCode:int}")]
        [HttpGet]
        public IActionResult GetLobParameter([FromRoute]int lobCode = 0)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                LOBParameter lobParameter = new LOBParameter();
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                lobParameter.LineOfBusiness = lobCode;
                CallCWS("LOBParmsAdaptor.Get", XmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, UserLogin, configKeys, ConnectionStringKeys);
                if (base.Errors.Count > 0)
                {
                    return this.Ok(base.Errors[0].ErrorDescription);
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

        [Route("")]
        [HttpPost]
        public IActionResult SaveLobParameter([FromBody]LOBParameter lobParameter)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                objLobParameterHelper.PreSaveLobParameter(lobParameter);
                CallCWS("LOBParmsAdaptor.Save", XmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, UserLogin, configKeys, ConnectionStringKeys);
                if (base.Errors.Count > 0)
                {
                    return this.Ok(base.Errors[0].ErrorDescription);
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

        [Route("{lobCode:int}/ClaimTypeReserve")]
        [HttpPost]
        public IActionResult SaveClaimTypeReserve([FromBody]LOBParameter lobParameter)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                CallCWS("LOBParmsAdaptor.UpdateSysClaimTypeReserve", XmlTemplate, out sreturnValue, true, true, lobParameter);
                objLobParameterHelper.LoadLobParameter(lobParameter, UserLogin, configKeys, ConnectionStringKeys);
                if (base.Errors.Count > 0)
                {
                    return this.Ok(base.Errors[0].ErrorDescription);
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

        [Route("{lobCode:int}/duplicateClaimCriteria/{criteriaId}")]
        [HttpPost]
        public IActionResult UpdateDuplicateClaimCriteria([FromRoute]int lobCode, [FromRoute]int criteriaId, [FromQuery]int noOfDays)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDuplicateClaimCriteria(lobCode, criteriaId, noOfDays , UserLogin, configKeys, ConnectionStringKeys));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        [Route("{lobCode:int}/duplicatePolicyCriteria/{criteriaId}")]
        [HttpPost]
        public IActionResult UpdateDuplicatePolicyCriteria([FromRoute]int lobCode, [FromRoute]int criteriaId, [FromQuery]int noOfDays)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDuplicatePolicyCriteria(lobCode, criteriaId, noOfDays, UserLogin, configKeys, ConnectionStringKeys));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        [Route("{lobCode:int}/deductibleReserveMappings")]
        [HttpGet]
        public IActionResult GetDeductibleReserveMappings([FromRoute]int lobCode)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                LocalCache objCache = new LocalCache(UserLogin.objRiskmasterDatabase.ConnectionString, ClientId, configKeys, ConnectionStringKeys);
                return new OkObjectResult(objLobParameterHelper.GetDedResMappingDetails(lobCode, UserLogin, objCache));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        [Route("{lobCode:int}/deductibleReserveMappings")]
        [HttpPut]
        public IActionResult AddDeductibleReserveMappings([FromRoute]int lobCode, [FromBody]DeductibleReserveMapping objDeductibleReserveMapping)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.SaveDedReserveMapping(lobCode, objDeductibleReserveMapping, UserLogin));
            }
            catch (Exception ex)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = ex.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        [Route("{lobCode:int}/deductibleReserveMappings/{deductibleMappingId:int}")]
        [HttpDelete]
        public IActionResult DeleteDeductibleReserveMappings([FromRoute]int lobCode, [FromRoute]int deductibleMappingId)
        {
            try
            {
                LobParameterHelper objLobParameterHelper = new LobParameterHelper();
                return new OkObjectResult(objLobParameterHelper.DeleteDedReserveMapping(lobCode, deductibleMappingId, UserLogin));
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