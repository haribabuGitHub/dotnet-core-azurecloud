// <copyright file="GeneralSystemParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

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
                SystemParameterHelper objHelper = new SystemParameterHelper();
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
                SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
                ActivationCodeHelper objHelper = new ActivationCodeHelper();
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

                objSystemParameterHelper.PostSave(generalSystemParameter, this.UserLogin, this.configKeys, this.AuthenticationToken);
                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objSystemParameterHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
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
                ActivationCodeHelper objHelper = new ActivationCodeHelper();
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
        /// Clears System Settings HashTable.
        /// </summary>
        /// <returns>True if unSaved changes were saved before HashTable is Cleared; False if there is no unSaved changes.</returns>
        [Route("clearsyssettings")]
        [HttpDelete]
        public IActionResult ClearSysSettings()
        {
            try
            {
                SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                return new OkObjectResult(objSettings.SaveSystemSettings());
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
                TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
                if (objTPAHelper.GetSysSettings("USE_TPA", this.UserLogin, this.configKeys, this.connectionStringKeys))
                {
                    return new OkObjectResult(objTPAHelper.LoadTPACodeMappings(this.UserLogin));
                }
                else
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("TPACodeMapping.NoPermission", this.UserLogin.ClientId);
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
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
                TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
                if (objTPAHelper.GetSysSettings("USE_TPA", this.UserLogin, this.configKeys, this.connectionStringKeys))
                {
                    return new OkObjectResult(objTPAHelper.AddNewMapping(tpaCodeMapping, this.UserLogin, this.configKeys, this.connectionStringKeys));
                }
                else
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("TPACodeMapping.NoPermission", this.UserLogin.ClientId);
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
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
        /// Deletes the TPA entity.
        /// </summary>
        /// <param name="tpaMappingId">TPA Id.</param>
        /// <returns>true if deleted.</returns>
        [Route("tpacodemappings/{tpaMappingId:int}")]
        [HttpDelete]
        public IActionResult DeleteTPAMapping([FromRoute]int tpaMappingId)
        {
            try
            {
                TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
                if (objTPAHelper.GetSysSettings("USE_TPA", this.UserLogin, this.configKeys, this.connectionStringKeys))
                {
                    return new OkObjectResult(objTPAHelper.DeleteMapping(tpaMappingId, this.UserLogin));
                }
                else
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("TPACodeMapping.NoPermission", this.UserLogin.ClientId);
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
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
        /// Gets Claim Deletion Users.
        /// </summary>
        /// <returns>ClaimDeletion User List.</returns>
        [Route("claimdeletionusers")]
        [HttpGet]
        public IActionResult GetClaimDeletionUsers()
        {
            try
            {
                TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
                if (objTPAHelper.GetSysSettings("USE_CLAIM_DEL_TOOL", this.UserLogin, this.configKeys, this.connectionStringKeys))
                {
                    return new OkObjectResult(objTPAHelper.LoadClaimDeletionUsers(this.UserLogin, this.connectionStringKeys.RMXSecurity));
                }
                else
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("ClaimDeletionUsers.NoPermission", this.UserLogin.ClientId);
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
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
                TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
                if (objTPAHelper.GetSysSettings("USE_CLAIM_DEL_TOOL", this.UserLogin, this.configKeys, this.connectionStringKeys))
                {
                    return new OkObjectResult(objTPAHelper.SaveUser(claimDeletion, this.UserLogin));
                }
                else
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("ClaimDeletionUsers.NoPermission", this.UserLogin.ClientId);
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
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
    }
}