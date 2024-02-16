// <copyright file="WebLinksSetupController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// WebLinksSetupController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class WebLinksSetupController : NonFdmBaseController
    {
        /// <summary>
        /// The weblinksetup interface.
        /// </summary>
        private readonly IWebLinksSetup iwebLinksSetup;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebLinksSetupController"/> class.
        /// </summary>
        /// <param name="weblinksetup">The weblinksetup.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The common service.</param>
        public WebLinksSetupController(IWebLinksSetup weblinksetup, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.iwebLinksSetup = weblinksetup ?? throw new ArgumentNullException(nameof(weblinksetup));
        }

        /// <summary>
        /// Gets the Web Links Setup.
        /// </summary>
        /// <returns>web links setup.</returns>
        [Route("", Name = "weblinkssetup_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetWebLinksSetup()
        {
            int recordPerPage = RequestParmaHelper.GetPageSize(this.UserLogin, this.Configuration, this.ConnectionStrings);
            RequestParmaHelper.ProcessQueryData(this.Request, recordPerPage, out string format, out int pageSize, out int start);
            WebLinksSetupMapping objMapping = WebLinksSetupHelper.GetWebLinksSetup(this.UserLogin, this.iwebLinksSetup, this.Request, this.HttpContextAccessor, start, pageSize, format);
            return this.Ok(objMapping);
        }

        /// <summary>
        /// Gets the Web Link URL Data.
        /// </summary>
        /// <param name="rowId">row Id.</param>
        /// <returns>web link url data.</returns>
        [Route("list", Name = "list_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult LoadDropDowns()
        {
            WebLinksDropdownList list = WebLinksSetupHelper.LoadDropDownLists(this.UserLogin);
            return this.Ok(list);
        }

        /// <summary>
        /// Gets the Web Links Setup permission links.
        /// </summary>
        /// <returns>Permission links.</returns>
        [Route("permissions", Name = "weblinkssetup_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetWebLinksSetupPermissions()
        {
            Options options = this.CreateAccessLinks("weblinkssetup");
            return this.Ok(options);
        }

        /// <summary>
        /// Updates the web link setup.
        /// </summary>
        /// <param name="weblinks">The Web Links Setup.</param>
        /// <returns>saves web links setup.</returns>
        [Route("", Name = "weblinkssetup_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateWebLinkSetup([FromBody] WebLinksSetup weblinks)
        {
            bool result = WebLinksSetupHelper.CreateWebLinkSetup(this.UserLogin, this.iwebLinksSetup, weblinks, 0);
            return this.Ok(result);
        }

        /// <summary>
        /// Updates the web link setup.
        /// </summary>
        /// <param name="rowId">row Id.</param>
        /// <param name="weblinks">The Web Links Setup.</param>
        /// <returns>saves web links setup.</returns>
        [Route("{rowId:int}", Name = "weblinkssetup_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateWebLinkSetup([FromRoute] int rowId, [FromBody] WebLinksSetup weblinks)
        {
            bool result = WebLinksSetupHelper.CreateWebLinkSetup(this.UserLogin, this.iwebLinksSetup, weblinks, rowId);
            return this.Ok(result);
        }

        /// <summary>
        /// Deletes the web link setup.
        /// </summary>
        /// <param name="rowId">row Id.</param>
        /// <returns>saves web links setup.</returns>
        [Route("{rowId:int}", Name = "weblinksetup_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteWebLinkSetup([FromRoute] int rowId)
        {
            bool result = WebLinksSetupHelper.DeleteWebLinkSetup(this.UserLogin, this.iwebLinksSetup, rowId);
            return this.Ok(result);
        }
    }
}