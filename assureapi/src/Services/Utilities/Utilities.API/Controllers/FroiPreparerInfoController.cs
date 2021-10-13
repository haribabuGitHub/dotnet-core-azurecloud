// <copyright file="FroiPreparerInfoController.cs" company="PlaceholderCompany">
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
    /// Froi PreparerInfo Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class FroiPreparerInfoController : NonFdmBaseController
    {
        /// <summary>
        /// froiPreparerInfoAdaptor.
        /// </summary>
        private readonly IFroiPreparerInfoAdaptor froiPreparerInfoAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="FroiPreparerInfoController"/> class.
        /// </summary>
        /// <param name="froiPreparerInfoAdaptor">The froiPreparerInfoAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public FroiPreparerInfoController(IFroiPreparerInfoAdaptor froiPreparerInfoAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.froiPreparerInfoAdaptor = froiPreparerInfoAdaptor ?? throw new ArgumentNullException(nameof(froiPreparerInfoAdaptor));
        }

        /// <summary>
        /// Gets the Froi Preparer info.
        /// </summary>
        /// <returns>The object of preparedetails.</returns>
        [Route("", Name = "froipreparerinfo_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFROIPreparerDetails()
        {
            FroiPreparerDetails froiPreparerDetails = new FroiPreparerInfoHelper().GetFROIPreparerInfo(this.UserLogin, this.froiPreparerInfoAdaptor);
            froiPreparerDetails.Options = this.CreateAccessLinks("froipreparerinfo");
            return new OkObjectResult(froiPreparerDetails);
        }

        /// <summary>
        /// Save the Froi Preparer info.
        /// </summary>
        /// <param name="objPreparerdetails">objPreparerdetails.</param>
        /// <returns>The object of preparedetails.</returns>
        [Route("", Name = "froipreparerinfo_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveFROIPreparerDetails([FromBody] FroiPreparerDetails objPreparerdetails)
        {
            return new OkObjectResult(new FroiPreparerInfoHelper().SaveFROIPreparerInfo(this.UserLogin, this.Configuration, this.ConnectionStrings, this.froiPreparerInfoAdaptor, objPreparerdetails));
        }
    }
}