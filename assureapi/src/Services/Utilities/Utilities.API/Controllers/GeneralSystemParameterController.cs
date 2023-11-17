// <copyright file="GeneralSystemParameterController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// GeneralSystemParameter Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class GeneralSystemParameterController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<GeneralSystemParameterController> logger;

        /// <summary>
        /// The claimLetterSetup interface.
        /// </summary>
        private readonly IClaimLetterSetup claimletter;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralSystemParameterController"/> class.
        /// </summary>
        /// <param name="claimLetterSetup">The claimLetterSetup.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        /// <param name="logger">The logger.</param>
        public GeneralSystemParameterController(IClaimLetterSetup claimLetterSetup, ISharedServices sharedServices, ILogger<GeneralSystemParameterController> logger, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.claimletter = claimLetterSetup ?? throw new ArgumentNullException(nameof(claimLetterSetup));
            this.logger = logger;
        }

        /// <summary>
        /// Gets the general system parameter.
        /// </summary>
        /// <returns>The general system parameters.</returns>
        [Route("", Name = "generalsystemparameter_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetGeneralSystemParameter()
        {
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            GeneralSystemParameter generalSystemParameter = new GeneralSystemParameter();
            generalSystemParameter.ClaimLetterSetup = ClaimLetterSetupHelper.GetClaimLetterSetup(this.UserLogin, this.claimletter);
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
                    throw new RMAppException(this.Errors[0].ErrorDescription);
                }

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
                {
                    objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
                }

                return new OkObjectResult(generalSystemParameter);
            }
        }

        /// <summary>
        /// Saves the general system parameter.
        /// </summary>
        /// <param name="generalSystemParameter">The general system parameter.</param>
        /// <returns>The saved general system parameter.</returns>
        [Route("", Name = "generalsystemparameter_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveGeneralSystemParameter([FromBody]GeneralSystemParameter generalSystemParameter)
        {
            XElement xmlTemplate = null;
            string sreturnValue;
            SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
            ClaimLetterSetupHelper.SaveClaimLetterSetup(this.UserLogin, this.claimletter, generalSystemParameter.ClaimLetterSetup);
            ActivationCodeHelper objHelper = new ActivationCodeHelper();
            List<ActivationCodeParams> licenseModules = objHelper.PreSaveValidation(generalSystemParameter, this.UserLogin, this.Configuration, this.ConnectionStrings);

            foreach (ActivationCodeParams activationCodeParams in licenseModules)
            {
                string methodToCalll = objHelper.GetValidationMethod(activationCodeParams);
                this.CallCWS(methodToCalll, xmlTemplate, out sreturnValue, true, true, activationCodeParams);
                if (!activationCodeParams.IsValidCode)
                {
                    if (activationCodeParams.ActivationValue == "extendevaluationmode")
                    {
                        throw new RMAppException(Globalization.GetString("SystemParameter.IncorrectActivationCode.ExtendEvalDays", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()));
                    }
                    else
                    {
                        throw new RMAppException(string.Format(Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()), activationCodeParams.ActivationValue));
                    }
                }
            }

            this.CallCWS("SystemParameterAdaptor.Save", xmlTemplate, out sreturnValue, true, true, generalSystemParameter);
            if (this.Errors.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            objSystemParameterHelper.PostSave(generalSystemParameter, this.UserLogin, this.Configuration, this.AuthenticationToken, this.ConnectionStrings);
            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                objSystemParameterHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
            }

            return new OkObjectResult(generalSystemParameter);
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
            XElement xmlTemplate = null;
            string sreturnValue = string.Empty;
            ActivationCodeHelper objHelper = new ActivationCodeHelper();
            this.CallCWS(objHelper.GetValidationMethod(objActivationCodeParams), xmlTemplate, out sreturnValue, true, true, objActivationCodeParams);

            if (!objActivationCodeParams.IsValidCode)
            {
                if (objActivationCodeParams.ModuleName.ToLower() == "extendevaluationmode")
                {
                    throw new RMAppException(Globalization.GetString("SystemParameter.IncorrectActivationCode.ExtendEvalDays", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()));
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()), objActivationCodeParams.ActivationValue));
                }
            }

            return new OkObjectResult(objActivationCodeParams);
        }

        /// <summary>
        /// Clears System Settings HashTable.
        /// </summary>
        /// <returns>True if unSaved changes were saved before HashTable is Cleared; False if there is no unSaved changes.</returns>
        [Route("clearsyssettings")]
        [HttpDelete]
        public IActionResult ClearSysSettings()
        {
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
            return new OkObjectResult(objSettings.SaveSystemSettings());
        }

        /// <summary>
        /// Gets the available TPA.
        /// </summary>
        /// <returns>available TPA List.</returns>
        [Route("tpacodemappings")]
        [HttpGet]
        public IActionResult GetTPACodeMappings()
        {
            TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
            string format = "all";
            TPACodeList tpaCodeList = new TPACodeList();
            tpaCodeList.TPACodeMappings = objTPAHelper.LoadTPACodeMappings(this.UserLogin);
            TPACodeModel tpaCodes = new TPACodeModel
            {
                Embedded = tpaCodeList,
            };
            short start = 0;
            tpaCodes.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, tpaCodeList.TPACodeMappings.Count, this.HttpContextAccessor, tpaCodeList.TPACodeMappings.Count, this.Configuration, format);
            return new OkObjectResult(tpaCodes);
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
            TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
            objTPAHelper.AddNewMapping(tpaCodeMapping, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return new OkObjectResult(true);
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
            TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
            return new OkObjectResult(objTPAHelper.DeleteMapping(tpaMappingId, this.UserLogin));
        }

        /// <summary>
        /// Gets Claim Deletion Users.
        /// </summary>
        /// <returns>ClaimDeletion User List.</returns>
        [Route("claimdeletionusers")]
        [HttpGet]
        public IActionResult GetClaimDeletionUsers()
        {
            TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
            return new OkObjectResult(objTPAHelper.LoadClaimDeletionUsers(this.UserLogin, this.ConnectionStrings.RMXSecurity));
        }

        /// <summary>
        /// Updates Claim Deletion User List.
        /// </summary>
        /// <param name="claimDeletionUser">claimDeletionUser instance.</param>
        /// <returns>True if user list saved successfully.</returns>
        [Route("claimdeletionusers")]
        [HttpPost]
        public IActionResult UpdateClaimDeletionUsers([FromBody]List<UserGroup> claimDeletionUser)
        {
            TPACodeMappingHelper objTPAHelper = new TPACodeMappingHelper();
            return new OkObjectResult(objTPAHelper.SaveUser(claimDeletionUser, this.UserLogin));
        }

        /// <summary>
        /// Delete the groups/users permision from cache.
        /// </summary>
        /// <param name="datasourceId">The datasource identifier.</param>
        /// <param name="groupId">The groupId.</param>
        /// <returns>
        /// bool value.
        /// </returns>
        [HttpDelete]
        [Route("datasources/{datasourceId}/groups/{groupId}/clear", Name = "ClearGroupCache")]
        public IActionResult ClearGroupCache(int datasourceId, int groupId)
        {
            string key = $"FUNC_ID_{datasourceId}_{groupId}";
            this.logger.LogInformation("{key}", key);
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.Configuration, this.ConnectionStrings);
            return this.Ok(localCache.RemoveSmsKeyFromCache(key));
        }

        /// <summary>
        /// Note : test route for platform.
        /// </summary>
        /// <returns>test route.</returns>
        [HttpGet]
        [Route("testgeneralsystem")]
        [AllowAnonymous]
        public IActionResult TestGeneralSystem()
        {
            string success = "Connected With Generalsystem params from master";
            return new OkObjectResult(success);
        }
    }
}