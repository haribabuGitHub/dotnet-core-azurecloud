// <copyright file="RebuildOrghLookupValuesController.cs" company="PlaceholderCompany">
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
    /// Rebuild OrghLookup Values Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class RebuildOrghLookupValuesController : NonFdmBaseController
    {
        /// <summary>
        /// The Rebuild OrghLookup Values Interface.
        /// </summary>
        private readonly IRebuildOrghLookupValues rebuiltvalues;

        /// <summary>
        /// Initializes a new instance of the <see cref="RebuildOrghLookupValuesController"/> class.
        /// </summary>
        /// <param name="rebuildvalues">The rebuildGlossaryTable.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public RebuildOrghLookupValuesController(IRebuildOrghLookupValues rebuildvalues, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.rebuiltvalues = rebuildvalues ?? throw new ArgumentNullException(nameof(rebuildvalues));
        }

        /// <summary>
        /// Post the Rebuild Orgh Lookup Values.
        /// </summary>
        /// <returns>Rebuild Orgh Lookup Values.</returns>
        [Route("", Name = "rebuildorghlookup_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult RebuildOrghLookup()
        {
            RebuildOrghLookupValues rebuildOrghLookup = RebuildOrghLookupValuesHelper.RebuildOrghLookupValues(this.UserLogin, this.rebuiltvalues);
            return this.Ok(rebuildOrghLookup);
        }
    }
}