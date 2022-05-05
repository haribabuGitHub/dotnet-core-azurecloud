// <copyright file="RebuildGlossaryValuesController.cs" company="PlaceholderCompany">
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
    /// Rebuild Glossary Values Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class RebuildGlossaryValuesController : NonFdmBaseController
    {
        /// <summary>
        /// The Rebuild Values Interface.
        /// </summary>
        private readonly IRebuildGlossaryValues rebuiltvalues;

        /// <summary>
        /// Initializes a new instance of the <see cref="RebuildGlossaryValuesController"/> class.
        /// </summary>
        /// <param name="rebuildvalues">The rebuildGlossaryTable.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public RebuildGlossaryValuesController(IRebuildGlossaryValues rebuildvalues, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.rebuiltvalues = rebuildvalues ?? throw new ArgumentNullException(nameof(rebuildvalues));
        }

        /// <summary>
        /// Post the Rebuild Glossary Table Values.
        /// </summary>
        /// <returns>Rebuild Glossary Table Values.</returns>
        [Route("", Name = "rebuildglossarytable_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult RebuildGlossaryTable()
        {
            RebuildGlossaryValues rebuildglossary = RebuildGlossaryValuesHelper.RebuildGlossaryTable(this.UserLogin, this.rebuiltvalues);
            return this.Ok(rebuildglossary);
        }
    }
}