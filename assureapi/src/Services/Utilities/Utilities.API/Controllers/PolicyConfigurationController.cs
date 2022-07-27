// <copyright file="PolicyConfigurationController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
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
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetPolicyConfiguration()
        {
            PolicyConfigurationModel policyConfigurationModel = PolicyConfigHelper.GetPolicyConfig(this.UserLogin, this.policyConfigurationAdaptor);
            return this.Ok(policyConfigurationModel);
        }

        /// <summary>
        /// Update PolicyConfig.
        /// </summary>
        /// <param name="policyConfigurationModel">policyConfigurationModel.</param>
        /// <returns>Update Policy Config.</returns>
        [Route("", Name = "policyconfiguration_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyinterfacesettings")]
        public IActionResult UpdatePolicyConfiguration([FromBody]PolicyConfigurationModel policyConfigurationModel)
        {
            PolicyConfigHelper.Save(policyConfigurationModel, this.UserLogin, this.policyConfigurationAdaptor);
            return this.Ok(policyConfigurationModel);
        }

        /// <summary>
        /// GetPermission.
        /// </summary>
        /// <returns>Gets edit/delete permissions.</returns>
        [Route("permission", Name = "getpolicyinterfacesetting_permission")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetPolicyInterfaceSettingPermission()
        {
            UtilitiesHelper utilityHelper = new UtilitiesHelper();
            Dictionary<string, bool> objpermissions = new Dictionary<string, bool>();
            var permissionNodeName = utilityHelper.GetSecurityPrefix("policyinterfacesettings", this.RouteData, this.UserLogin);
            var parentNode = this.SecurityPermissions.Descendants().Where(e => e.Attribute("funcid") != null && e.Name == permissionNodeName.ToLower()).Select(e => e);
            var permissionNodes = parentNode.Descendants().Where(p => p.Name == "item").Select(q => q).ToDictionary(e => utilityHelper.Path(e), e => e.Attribute("funcid").Value);
            foreach (KeyValuePair<string, string> entry in permissionNodes)
            {
                if (utilityHelper.GetSecuritySettings(Convert.ToInt32(entry.Value), 0, this.ClientId, this.UserLogin))
                {
                    objpermissions.Add(entry.Key, true);
                }
            }

            return this.Ok(objpermissions);
        }
    }
}
