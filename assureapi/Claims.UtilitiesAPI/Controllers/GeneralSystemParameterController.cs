// <copyright file="GeneralSystemParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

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

    /// <summary>
    /// GeneralSystemParameter Controller.
    /// </summary>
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
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralSystemParameterController"/> class.
        /// </summary>
        /// <param name="configuration">AppSetting keys.</param>
        /// <param name="connectionStringProvider">Connection string list.</param>
        public GeneralSystemParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
            : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets GeneralSystemParameter schema.
        /// </summary>
        /// <returns>GeneralSystemParameter schema.</returns>
        [HttpOptions]
        [Route("", Name = "GSPOptions")]
        [Obsolete]
        public IActionResult GeneralSystemParameterOptions()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Schema = jsonSchemaGenerator.Generate(typeof(GeneralSystemParameter));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "GeneralSystemParameter" });
        }

        /// <summary>
        /// Gets GeneralSystemParameter schema.
        /// </summary>
        /// <returns>GeneralSystemParameter schema.</returns>
        [HttpGet]
        [Route("options", Name = "GSP")]
        [Obsolete]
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
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                GeneralSystemParameter generalSystemParameter = new GeneralSystemParameter();
                UtilitiesHelper objHelper = new UtilitiesHelper();
                string loadAction = this.Request.Query.TryGetValue("hdAction", out StringValues actionValue) ? actionValue.ToString() : string.Empty;
                if (loadAction == "SubBankAcct")
                {
                    objHelper.LoadTandEBankAcc(generalSystemParameter, this.UserLogin);
                    return new OkObjectResult(generalSystemParameter);
                }
                else
                {
                    this.CallCWS("SystemParameterAdaptor.Get", xmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                    if (this.Errors.Count > 0)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = this.Errors[0].ErrorDescription;
                        objApiMessage.Type = MessageType.ERROR;
                        return this.Ok(objApiMessage);
                    }

                    using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                    {
                        objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                    }

                    return new OkObjectResult(generalSystemParameter);
               }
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
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                List<ActivationCodeParams> licenseModules = objHelper.PreSaveValidation(generalSystemParameter);

                foreach (ActivationCodeParams activationCodeParams in licenseModules)
                {
                    string methodToCalll = objHelper.GetValidationMethod(activationCodeParams);
                    this.CallCWS(methodToCalll, xmlTemplate, out sreturnValue, true, true, activationCodeParams);
                    if (!activationCodeParams.IsValidCode)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId, this.configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                        objApiMessage.Type = MessageType.ERROR;
                        generalSystemParameter.Errors.Add(objApiMessage);
                        return new OkObjectResult(generalSystemParameter);
                    }
                }

                this.CallCWS("SystemParameterAdaptor.Save", xmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                }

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
        /// Validates the Activation Code.
        /// </summary>
        /// <param name="objActivationCodeParams">ActivationCode Params.</param>
        /// <returns>ActivationCode response along with validation result.</returns>
        [Route("authorization")]
        [HttpPost]
        public IActionResult ValidateLicense([FromBody]ActivationCodeParams objActivationCodeParams)
        {
            try
            {
                XElement xmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                this.CallCWS(objHelper.GetValidationMethod(objActivationCodeParams), xmlTemplate, out sreturnValue, true, true, objActivationCodeParams);

                if (!objActivationCodeParams.IsValidCode)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId,  this.configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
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
        /// Gets the available TPA.
        /// </summary>
        /// <returns>available TPA List.</returns>
        [Route("tpacodemappings")]
        [HttpGet]
        public IActionResult GetTPACodeMappings()
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.LoadTPACodeMappings(this.UserLogin));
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
        /// Saves the TPA entity.
        /// </summary>
        /// <param name="tpaCodeMapping">TPA Code Mapping Request.</param>
        /// <returns>Saved TPA Code Mapping Response.</returns>
        [Route("tpacodemappings")]
        [HttpPut]
        public IActionResult AddTPACodeMappings([FromBody]TPACodeMapping tpaCodeMapping)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.AddNewMapping(tpaCodeMapping, this.UserLogin, this.configKeys, this.connectionStringKeys));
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
        /// Deletes the TPA entity.
        /// </summary>
        /// <param name="tpaMappingId">TPA Id.</param>
        /// <returns>true if deleted.</returns>
        [Route("tpacodemapping/{tpaMappingId:int}")]
        [HttpDelete]
        public IActionResult DeleteTPAMapping([FromRoute]int tpaMappingId)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.DeleteMapping(tpaMappingId, this.UserLogin));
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
        /// Gets Claim Deletion Users.
        /// </summary>
        /// <returns>ClaimDeletion User List.</returns>
        [Route("claimdeletionusers")]
        [HttpGet]
        public IActionResult GetClaimDeletionUsers()
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.LoadClaimDeletionUsers(this.UserLogin, this.connectionStringKeys.RMXSecurity));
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
        /// Updates Claim Deletion User List.
        /// </summary>
        /// <param name="claimDeletion">ClaimDeletion request.</param>
        /// <returns>True if user list saved successfully.</returns>
        [Route("claimdeletionusers")]
        [HttpPost]
        public IActionResult UpdateClaimDeletionUsers([FromBody]ClaimDeletion claimDeletion)
        {
            try
            {
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                return new OkObjectResult(objSystemParameterHelper.SaveUser(claimDeletion, this.UserLogin));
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