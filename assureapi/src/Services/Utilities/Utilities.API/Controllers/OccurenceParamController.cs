// <copyright file="OccurenceParamController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// OccurenceParameter  Controller.
    /// </summary>
    [Route("occurenceparameter")]
    [ApiController]
    public class OccurenceParamController : NonFdmBaseController
    {
        /// <summary>
        /// The occurenceParameterAdaptor Interface.
        /// </summary>
        private readonly IOccurenceParameter occurenceParameter;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="OccurenceParamController"/> class.
        /// </summary>
        /// <param name="occurenceParameter">The occurenceParameter.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="fileProvider">The fileProvider.</param>
        /// <param name="commonService">The commonService.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public OccurenceParamController(IOccurenceParameter occurenceParameter, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.occurenceParameter = occurenceParameter ?? throw new ArgumentNullException(nameof(occurenceParameter));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// GetOccurenceEvent Configuration.
        /// </summary>
        /// <returns>List of Event Configuration.</re turns>
        [Route("", Name = "occurenceparam_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetOccurenceParameter()
        {
            XElement xmlTemplate = null;
            OccurenceParameter objOccurenceParameter = new OccurenceParameter();
            this.CallCWS("OccurrenceParmsAdaptor.Get", xmlTemplate, out _, true, true, objOccurenceParameter, "occurenceparam");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            this.occurenceParameter.LoadEventConfiguartion(objCache, objOccurenceParameter);
            return new OkObjectResult(objOccurenceParameter);
        }

        /// <summary>
        /// Create Event Configuration.
        /// </summary>
        /// <param name="occurenceparm">occurenceparms.</param>
        /// <returns>Success Response.</returns>
        [Route("", Name = "occurenceparam_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveOccurenceParam([FromBody] OccurenceParameter occurenceparm)
        {
            XElement xmlTemplate = null;
            this.occurenceParameter.PreSaveOccurenceParameter(occurenceparm);
            this.CallCWS("OccurrenceParmsAdaptor.Save", xmlTemplate, out _, true, true, occurenceparm, "occurenceparam");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(occurenceparm);
        }
    }
}
