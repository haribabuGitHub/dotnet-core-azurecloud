// <copyright file="LssInterfaceLogController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.LssInterfaceLog;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// LssInterfaceLog Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LssInterfaceLogController : NonFdmBaseController
    {
        /// <summary>
        /// The lssInterfaceLog adaptor.
        /// </summary>
        private readonly ILssInterfaceLogAdaptor lssInterfaceLogAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="LssInterfaceLogController"/> class.
        /// </summary>
        /// <param name="lssInterfaceLogAdaptor">The lssInterfaceLogAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public LssInterfaceLogController(ILssInterfaceLogAdaptor lssInterfaceLogAdaptor, ISharedServices sharedServices, ICommonService commonService)
               : base(sharedServices, commonService)
        {
            this.lssInterfaceLogAdaptor = lssInterfaceLogAdaptor ?? throw new ArgumentNullException(nameof(lssInterfaceLogAdaptor));
        }

        /// <summary>
        /// LoadSearchParameters.
        /// </summary>
        /// <returns>Load Search Parameters.</returns>
        [Route("parameters", Name = "lssinterfacelogparameters_view")]
        [HttpGet]

        [ModuleAuthorize(permissionType: "view")]
        public IActionResult LoadSearchParameters()
        {
            LssLogSearch lssSearchParametersResponse = LssInterfaceLogHelper.LoadSearchParameters(this.UserLogin, this.lssInterfaceLogAdaptor);
            lssSearchParametersResponse.Options = this.CreateAccessLinks("lssinterfacelog");
            return this.Ok(lssSearchParametersResponse);
        }

        /// <summary>
        /// LoadLssInterfaceLogs.
        /// </summary>
        /// <param name="lssLogSearchInput">lssLogSearchInput.</param>
        /// <returns>Load LssInterfaceLogs.</returns>
        [Route("search", Name = "lssinterfacelog_view")]
        [HttpGet]

        [ModuleAuthorize(permissionType: "view")]
        public IActionResult LoadLssInterfaceLogs([FromQuery] LssLogSearch lssLogSearchInput)
        {
            LssInterfaceList lssLogListResponse = LssInterfaceLogHelper.LoadLssInterfaceLogs(this.UserLogin, this.lssInterfaceLogAdaptor, lssLogSearchInput);
            return this.Ok(lssLogListResponse);
        }

        /// <summary>
        /// Resend LssInterfaceLogs.
        /// </summary>
        /// <param name="lssLogSearchInput">lssLogSearchInput.</param>
        /// <returns>Load LssInterfaceLogs.</returns>
        [Route("resend", Name = "lssinterfacelog_update")]
        [HttpPost]

        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SendLssInterfaceLogs([FromBody] LssLogSearch lssLogSearchInput)
        {
            bool resendLog = LssInterfaceLogHelper.SendLssInterfaceLogs(this.UserLogin, this.lssInterfaceLogAdaptor, lssLogSearchInput);
            return this.Ok(resendLog);
        }
    }
}
