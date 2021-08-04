// <copyright file="FroiPreparerInfoController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.API.Handlers.AccessHandler;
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
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="FroiPreparerInfoController"/> class.
        /// </summary>
        /// <param name="froiPreparerInfoAdaptor">The froiPreparerInfoAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="fileProvider">The fileProvider.</param>
        /// <param name="commonService">The commonService.</param>
        public FroiPreparerInfoController(IFroiPreparerInfoAdaptor froiPreparerInfoAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.froiPreparerInfoAdaptor = froiPreparerInfoAdaptor ?? throw new ArgumentNullException(nameof(froiPreparerInfoAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
            return new OkObjectResult(new FroiPreparerInfoHelper().SaveFROIPreparerInfo(this.UserLogin, this.configKeys, this.connectionStringKeys, this.froiPreparerInfoAdaptor, objPreparerdetails));
        }
    }
}