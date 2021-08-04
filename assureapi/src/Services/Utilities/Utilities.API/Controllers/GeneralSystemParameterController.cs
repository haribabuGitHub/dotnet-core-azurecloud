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
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;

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
        /// Connection String List.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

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
        /// <param name="logger">Logger.</param>
        /// <param name="hostingEnv">Hosting Env.</param>
        /// <param name="actionDescriptorProvider">Action Descriptor Provider.</param>j
        /// <param name="httpContextAccessor">Http Context Accessor.</param>
        /// <param name="fileProvider">File provider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public GeneralSystemParameterController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILogger<GeneralSystemParameterController> logger,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor,
            IFileProvider fileProvider,
            ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
            this.httpContextAccessor = httpContextAccessor;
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

                using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
                {
                    objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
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
            string sreturnValue = string.Empty;
            SystemParameterHelper objSystemParameterHelper = new SystemParameterHelper();
            ActivationCodeHelper objHelper = new ActivationCodeHelper();
            List<ActivationCodeParams> licenseModules = objHelper.PreSaveValidation(generalSystemParameter, this.UserLogin, this.configKeys, this.connectionStringKeys);

            foreach (ActivationCodeParams activationCodeParams in licenseModules)
            {
                string methodToCalll = objHelper.GetValidationMethod(activationCodeParams);
                this.CallCWS(methodToCalll, xmlTemplate, out sreturnValue, true, true, activationCodeParams);
                if (!activationCodeParams.IsValidCode)
                {
                    if (activationCodeParams.ActivationValue == "extendevaluationmode")
                    {
                        throw new Exception(Globalization.GetString("SystemParameter.IncorrectActivationCode.ExtendEvalDays", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()));
                    }
                    else
                    {
                        throw new Exception(string.Format(Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()), activationCodeParams.ActivationValue));
                    }
                }
            }

            this.CallCWS("SystemParameterAdaptor.Save", xmlTemplate, out sreturnValue, true, true, generalSystemParameter);
            if (this.Errors.Count > 0)
            {
                throw new Exception(this.Errors[0].ErrorDescription);
            }

            objSystemParameterHelper.PostSave(generalSystemParameter, this.UserLogin, this.configKeys, this.AuthenticationToken, this.logger, this.connectionStringKeys);
            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys))
            {
                objSystemParameterHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, this.UserLogin, this.configKeys, this.connectionStringKeys, this.AuthenticationToken, this.logger);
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
                    throw new Exception(Globalization.GetString("SystemParameter.IncorrectActivationCode.ExtendEvalDays", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()));
                }
                else
                {
                    throw new Exception(string.Format(Globalization.GetString("SystemParameter.IncorrectActivationCode", this.ClientId, this.UserLogin.objUser.NlsCode.ToString()), objActivationCodeParams.ActivationValue));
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
            SysSettings objSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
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
            tpaCodes.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, tpaCodeList.TPACodeMappings.Count, this.httpContextAccessor, tpaCodeList.TPACodeMappings.Count, this.configKeys, format);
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
            objTPAHelper.AddNewMapping(tpaCodeMapping, this.UserLogin, this.configKeys, this.connectionStringKeys);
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
            return new OkObjectResult(objTPAHelper.LoadClaimDeletionUsers(this.UserLogin, this.connectionStringKeys.RMXSecurity));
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
        /// Delete the groups/users.
        /// </summary>
        /// <param name="groupId">The groupId.</param>
        /// <returns>bool value.</returns>
        [HttpDelete]
        [Route("groups/{groupId}/clear", Name = "ClearGroupCache")]
        public IActionResult ClearGroupCache(int groupId)
        {
            string key = string.Format("FUNC_ID_{0}", groupId);
            bool success = default(bool);
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.configKeys, this.connectionStringKeys);
            localCache.RemoveAnyKeyFromCache(key);
            success = true;
            return new OkObjectResult(success);
        }
    }
}