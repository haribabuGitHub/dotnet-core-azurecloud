namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Model;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json.Schema;

    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class GeneralSystemParameterController : NonFDMBaseController
    {
        /// <summary>
        /// AppSetting keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection string list.
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        public GeneralSystemParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider) : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        [HttpOptions]
        [Route("", Name = "GSPOptions")]
        public IActionResult GeneralSystemParameterOptions()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Schema = jsonSchemaGenerator.Generate(typeof(GeneralSystemParameter));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "GeneralSystemParameter" });
        }

        [HttpGet]
        [Route("options", Name = "GSP")]
        public IActionResult GeneralSystemParameter()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Schema = jsonSchemaGenerator.Generate(typeof(GeneralSystemParameter));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "GeneralSystemParameter" });
        }

        /// <summary>
        /// Gets the general system parameter.
        /// </summary>
        /// <returns>The general system parameters.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetGeneralSystemParameter()
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                GeneralSystemParameter generalSystemParameter = new GeneralSystemParameter();
                UtilitiesHelper objHelper = new UtilitiesHelper();
                string loadAction = this.Request.Query.TryGetValue("hdAction", out StringValues IsSSOEnable) ? IsSSOEnable.ToString() : string.Empty;
                if (loadAction == "SubBankAcct")
                {
                    objHelper.LoadTandEBankAcc(generalSystemParameter, UserLogin);
                    return new OkObjectResult(generalSystemParameter);
                }
                else
                {
                    CallCWS("SystemParameterAdaptor.Get", XmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                    if (base.Errors.Count > 0)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = base.Errors[0].ErrorDescription;
                        objApiMessage.Type = MessageType.ERROR;
                        return this.Ok(objApiMessage);
                    }

                    using (LocalCache objCache = new LocalCache(UserLogin.objRiskmasterDatabase.ConnectionString, ClientId, configKeys, ConnectionStringKeys))
                        objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, UserLogin, configKeys, ConnectionStringKeys);
                    return new OkObjectResult(generalSystemParameter);
               }
            }
            catch(Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Saves the general system parameter.
        /// </summary>
        /// <param name="generalSystemParameter">The general system parameter.</param>
        /// <returns>The saved general system parameter.</returns>
        [Route("")]
        [HttpPost]
        public IActionResult SaveGeneralSystemParameter([FromBody]GeneralSystemParameter generalSystemParameter)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                List<ActivationCodeParams> licenseModules = objHelper.PreSaveValidation(generalSystemParameter);

                foreach(ActivationCodeParams activationCodeParams in licenseModules)
                {
                    string methodToCalll = objHelper.GetValidationMethod(activationCodeParams);
                    CallCWS(methodToCalll, XmlTemplate, out sreturnValue, true, true, activationCodeParams);
                    if (!activationCodeParams.IsValidCode)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", ClientId, configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                        objApiMessage.Type = MessageType.ERROR;
                        generalSystemParameter.Errors.Add(objApiMessage);
                        return new OkObjectResult(generalSystemParameter);
                    }
                }

                CallCWS("SystemParameterAdaptor.Save", XmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                if (base.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = base.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using(LocalCache objCache = new LocalCache(UserLogin.objRiskmasterDatabase.ConnectionString, ClientId, configKeys, ConnectionStringKeys))
                    objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, UserLogin, configKeys, ConnectionStringKeys);
                return new OkObjectResult(generalSystemParameter);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Validates the Activation Code
        /// </summary>
        /// <param name="objActivationCodeParams">ActivationCode Params</param>
        /// <returns>ActivationCode response along with validation result</returns>
        [Route("authorization")]
        [HttpPost]
        public IActionResult ValidateLicense([FromBody]ActivationCodeParams objActivationCodeParams)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                CallCWS(objHelper.GetValidationMethod(objActivationCodeParams), XmlTemplate, out sreturnValue, true, true, objActivationCodeParams);

                if (!objActivationCodeParams.IsValidCode)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", ClientId,  configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                    objApiMessage.Type = MessageType.ERROR;
                    objActivationCodeParams.Errors.Add(objApiMessage);
                }
                return new OkObjectResult(objActivationCodeParams);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Gets the available TPA
        /// </summary>
        /// <returns></returns>
        [Route("tpacodemappings")]
        [HttpGet]
        public IActionResult GetTPACodeMappings()
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.LoadTPACodeMappings(UserLogin));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Saves the TPA entity
        /// </summary>
        /// <param name="tpaCodeMapping">TPA Code Mapping Request</param>
        /// <returns>Saved TPA Code Mapping Response</returns>
        [Route("tpacodemappings")]
        [HttpPut]
        public IActionResult AddTPACodeMappings([FromBody]TPACodeMapping tpaCodeMapping)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.AddNewMapping(tpaCodeMapping, UserLogin, configKeys, ConnectionStringKeys));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Deletes the TPA entity
        /// </summary>
        /// <param name="tpaMappingId">TPA Id</param>
        /// <returns>true if deleted</returns>
        [Route("tpacodemapping/{tpaMappingId:int}")]
        [HttpDelete]
        public IActionResult DeleteTPAMapping([FromRoute]int tpaMappingId)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.DeleteMapping(tpaMappingId, UserLogin));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Gets Claim Deletion Users
        /// </summary>
        /// <returns>ClaimDeletion User List</returns>
        [Route("claimdeletionusers")]
        [HttpGet]
        public IActionResult GetClaimDeletionUsers()
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.LoadClaimDeletionUsers(UserLogin, ConnectionStringKeys.RMXSecurity));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Updates Claim Deletion User List
        /// </summary>
        /// <param name="claimDeletion">ClaimDeletion request</param>
        /// <returns>True if user list saved successfully</returns>
        [Route("claimdeletionusers")]
        [HttpPost]
        public IActionResult UpdateClaimDeletionUsers([FromBody]ClaimDeletion claimDeletion)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.SaveUser(claimDeletion, UserLogin));
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }
    }
}