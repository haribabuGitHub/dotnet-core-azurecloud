// <copyright file="JurisPreparerInfoController.cs" company="PlaceholderCompany">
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
    /// Juris PreparerInfo Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class JurisPreparerInfoController : NonFdmBaseController
    {
        /// <summary>
        /// jurisPreparerInfoAdaptor.
        /// </summary>
        private readonly IJurisPreparerInfoAdaptor jurisPreparerInfoAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="JurisPreparerInfoController"/> class.
        /// </summary>
        /// <param name="jurisPreparerInfoAdaptor">The jurisPreparerInfoAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public JurisPreparerInfoController(IJurisPreparerInfoAdaptor jurisPreparerInfoAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.jurisPreparerInfoAdaptor = jurisPreparerInfoAdaptor ?? throw new ArgumentNullException(nameof(jurisPreparerInfoAdaptor));
        }

        /// <summary>
        /// Gets the Juris Preparer info.
        /// </summary>
        /// <returns>The Juris Preparer info.</returns>
        [Route("", Name = "jurispreparerinfo_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPreparerDetails()
        {
            JurisPreparerDetails jurisPreparerDetails = new JurisPreparerInfoHelper().GetJurisPreparerInfo(this.UserLogin, this.Configuration, this.ConnectionStrings, this.jurisPreparerInfoAdaptor);
            jurisPreparerDetails.Options = this.CreateAccessLinks("jurispreparerinfo");
            return new OkObjectResult(jurisPreparerDetails);
        }

        /// <summary>
        /// Save the Juris Preparer info.
        /// </summary>
        /// <param name="objPreparerdetails">objPreparerdetails.</param>
        /// <returns>The Juris Preparer info.</returns>
        [Route("", Name = "jurispreparerinfo_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SavePreparerDetails([FromBody] JurisPreparerDetails objPreparerdetails)
        {
            return new OkObjectResult(new JurisPreparerInfoHelper().SaveJurisPreparerInfo(this.UserLogin, this.jurisPreparerInfoAdaptor, objPreparerdetails));
        }
    }
}