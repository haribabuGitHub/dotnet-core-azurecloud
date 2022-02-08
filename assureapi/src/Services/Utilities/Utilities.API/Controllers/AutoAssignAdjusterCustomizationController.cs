// <copyright file="AutoAssignAdjusterCustomizationController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.AutoAssignAdjusterCustomization;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoAssignAdjusterCustomizationController.
    /// </summary>
    [Route("autoassignadjustercustomization")]
    [ApiController]
    public class AutoAssignAdjusterCustomizationController : NonFdmBaseController
    {
        /// <summary>
        /// The autoAssignAdjusterCustomizationAdaptor Interface.
        /// </summary>
        private readonly IAutoAssignAdjusterCustomization autoAssignAdjusterCustomizationAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoAssignAdjusterCustomizationController"/> class.
        /// </summary>
        /// <param name="autoAssignAdjusterCustomizationAdaptor">autoAssignAdjusterCustomizationAdaptor.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public AutoAssignAdjusterCustomizationController(
            IAutoAssignAdjusterCustomization autoAssignAdjusterCustomizationAdaptor,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.autoAssignAdjusterCustomizationAdaptor = autoAssignAdjusterCustomizationAdaptor ?? throw new ArgumentNullException(nameof(autoAssignAdjusterCustomizationAdaptor));
        }

        /// <summary>
        /// GetAutoAssignAdjusterCustomization.
        /// </summary>
        /// <returns>List of AutoAssignAdjusterCustomization.</returns>
        [HttpGet]
        [Route("", Name = "autoassignadjustercustomization_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetCustomization()
        {
            AutoAssignAdjusterCustomizationMapping objAutoAssignAdjusterCustomizationMapping = AutoAssignAdjusterCustomizationHelper.GetCustomizationList(this.UserLogin, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.autoAssignAdjusterCustomizationAdaptor);
            objAutoAssignAdjusterCustomizationMapping.Options = this.CreateAccessLinks("autoassignadjustercustomization");
            return this.Ok(objAutoAssignAdjusterCustomizationMapping);
        }

        /// <summary>
        /// Saves the Auto Assign Adjuster Customization.
        /// </summary>
        /// <param name="autoAssignAdjusterCustomizationSave">The auto assign adjuster customization object.</param>
        /// <returns>Newly Created funds dormancy object.</returns>
        [Route("", Name = "autoassignadjustercustomization_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveCustomization(AutoAssignAdjusterCustomization autoAssignAdjusterCustomizationSave)
        {
            bool result;
            result = AutoAssignAdjusterCustomizationHelper.SaveCustomization(this.UserLogin, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.autoAssignAdjusterCustomizationAdaptor, autoAssignAdjusterCustomizationSave);
            return this.Ok(result);
        }
    }
}
