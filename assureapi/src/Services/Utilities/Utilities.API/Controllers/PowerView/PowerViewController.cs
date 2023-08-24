// <copyright file="PowerViewController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application.Models.PowerView;
    using Utilities.Infrastructure.PowerView;

    /// <summary>
    /// PowerViewController.
    /// </summary>
    [Route("powerview")]
    [ApiController]
    public class PowerViewController : NonFdmBaseController
    {
        /// <summary>The automatic power view.</summary>
        private readonly IPowerView powerview;

        /// <summary>
        /// Initializes a new instance of the <see cref="PowerViewController"/> class.
        /// The PowerView Controller.
        /// </summary>
        /// <param name="powerview">The powerview.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public PowerViewController(IPowerView powerview, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.powerview = powerview;
        }

        /// <summary>
        /// Gets the list of powerviews.
        /// </summary>
        /// <returns>List of views.</returns>
        [HttpGet]
        [Route("views", Name = "powerview_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPowerViews()
        {
            Views lstPowerView = this.powerview.GetViewsList(this.UserLogin);
            lstPowerView.Options = this.CreateAccessLinks("powerview");
            return this.Ok(lstPowerView);
        }

        /// <summary>
        /// Gets the home page.
        /// </summary>
        /// <returns>Templates Dropdown List.</returns>
        [Route("templates", Name = "powerview_view1")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetDataCollectionTemplates()
        {
            List<Template> templatelist = this.powerview.GetTemplates(this.UserLogin);
            return this.Ok(templatelist);
        }

        /// <summary>
        /// Gets the power view language.
        /// </summary>
        /// <returns>Language Dropdown List.</returns>
        [Route("languages", Name = "powerview_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPowerViewLanguage()
        {
            List<Language> lstPVlanguage = this.powerview.GetLanguage(this.UserLogin.ConnectionStrings.RMXSecurity);
            return this.Ok(lstPVlanguage);
        }

        /// <summary>
        /// Gets the power view language.
        /// </summary>
        /// <param name="viewId">viewId.</param>
        /// <returns>Language Dropdown List.</returns>
        [Route("{viewId}/viewname", Name = "powerview_view3")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPowerViewName(int viewId)
        {
            PowerViewFormEdit viewFrmEdit = this.powerview.GetViewName(this.UserLogin, this.UserLogin.ConnectionStrings.ViewDataSource, viewId);
            return this.Ok(viewFrmEdit);
        }

        /// <summary>
        /// Gets the power view language.
        /// </summary>
        /// <param name="viewId">viewId.</param>
        /// <returns>Language Dropdown List.</returns>
        [Route("definition/{viewId}", Name = "powerview_view4")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPowerViewDefinition(int viewId)
        {
            PVDefinition pvDefinition = this.powerview.GetPVDefinition(viewId, this.UserLogin, this.UserLogin.ConnectionStrings.ViewDataSource, this.ClientId, this.AuthenticationToken, this.HostEnvironment);
            return this.Ok(pvDefinition);
        }
    }
}