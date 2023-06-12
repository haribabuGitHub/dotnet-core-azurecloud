// <copyright file="PolicyConfigurationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// Policy Configuration Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class PolicyConfigurationController : NonFdmBaseController
    {
        /// <summary>
        /// The policyConfigurationAdaptor Interface.
        /// </summary>
        private readonly IPolicyConfiguration policyConfigurationAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PolicyConfigurationController"/> class.
        /// </summary>
        /// <param name="policyConfigAdaptor">The policyConfigAdaptor.</param>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="commonService">The commonService.</param>
        public PolicyConfigurationController(IPolicyConfiguration policyConfigAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.policyConfigurationAdaptor = policyConfigAdaptor ?? throw new ArgumentNullException(nameof(policyConfigAdaptor));
        }

        /// <summary>
        /// GetPolicyConfig.
        /// </summary>
        /// <returns>Get Policy Config.</returns>
        [Route("", Name = "policyconfiguration_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyconfiguration")]
        public IActionResult GetPolicyConfiguration()
        {
            PolicyConfigurationModel policyConfigurationModel = PolicyConfigHelper.GetPolicyConfig(this.UserLogin, this.policyConfigurationAdaptor);
            if (policyConfigurationModel != null)
            {
                policyConfigurationModel.Options = this.CreateAccessLinks("policyconfiguration");
            }

            return this.Ok(policyConfigurationModel);
        }

        /// <summary>
        /// Update PolicyConfig.
        /// </summary>
        /// <param name="policyConfigurationModel">policyConfigurationModel.</param>
        /// <returns>Update Policy Config.</returns>
        [Route("", Name = "policyconfiguration_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyconfiguration")]
        public IActionResult UpdatePolicyConfiguration([FromBody]PolicyConfigurationModel policyConfigurationModel)
        {
            PolicyConfigHelper.Save(policyConfigurationModel, this.UserLogin, this.policyConfigurationAdaptor);
            PolicyConfigHelper.PostSave(policyConfigurationModel, this.UserLogin, this.AuthenticationToken);
            return this.Ok(policyConfigurationModel);
        }
    }
}
