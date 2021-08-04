// <copyright file="JurisPreparerInfoController.cs" company="PlaceholderCompany">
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
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="JurisPreparerInfoController"/> class.
        /// </summary>
        /// <param name="jurisPreparerInfoAdaptor">The jurisPreparerInfoAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="fileProvider">The fileProvider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public JurisPreparerInfoController(IJurisPreparerInfoAdaptor jurisPreparerInfoAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.jurisPreparerInfoAdaptor = jurisPreparerInfoAdaptor ?? throw new ArgumentNullException(nameof(jurisPreparerInfoAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
            JurisPreparerDetails jurisPreparerDetails = new JurisPreparerInfoHelper().GetJurisPreparerInfo(this.UserLogin, this.configKeys, this.connectionStringKeys, this.jurisPreparerInfoAdaptor);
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
