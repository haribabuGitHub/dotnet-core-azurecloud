// <copyright file="PolicySearchConfigController.cs" company="DXC">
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
    using Utilities.Application.Models.PolicySearch;
    using Utilities.Infrastructure;

    /// <summary>
    /// PolicySearchConfigController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class PolicySearchConfigController : NonFdmBaseController
    {
        // <summary> The IPolicySearchConfigAdaptor adaptor.// </summary>
        private readonly IPolicySearchConfigAdaptor policysearchconfigAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PolicySearchConfigController"/> class.
        /// </summary>
        /// <param name="policysearchconfigAdaptor">The policysearchconfigAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public PolicySearchConfigController(
          IPolicySearchConfigAdaptor policysearchconfigAdaptor, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.policysearchconfigAdaptor = policysearchconfigAdaptor ?? throw new ArgumentNullException(nameof(policysearchconfigAdaptor));
        }

        /// <summary>Gets the GetPolicySearchConfigSetups.</summary>
        /// <returns>
        ///  GetPolicySearchConfigSetups list.
        /// </returns>
        [Route("", Name = "policysearchconfig_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetPolicySearchConfigSetups()
        {
            PolicySearchMapping objPolicySearchMapping = PolicySearchConfigHelper.GetPolicySearchConfigSetup(this.UserLogin, this.policysearchconfigAdaptor);
            return this.Ok(objPolicySearchMapping);
        }

        /// <summary>
        /// Create PolicySearchConfig.
        /// </summary>
        /// <param name="inputpolicysearchparams">PolicySearch Object.</param>
        /// <returns>Save the PolicySearchConfig.</returns>
        [Route("", Name = "policysearchconfig_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyinterfacesettings")]
        public IActionResult SavePolicySearchConfigSetups([FromBody] PolicySearch inputpolicysearchparams)
        {
            PolicySearch inputpolicysearchparameters = PolicySearchConfigHelper.SavePolicySearchConfigSetup(this.UserLogin, this.policysearchconfigAdaptor, inputpolicysearchparams);
            return this.Ok(inputpolicysearchparameters);
        }
    }
}