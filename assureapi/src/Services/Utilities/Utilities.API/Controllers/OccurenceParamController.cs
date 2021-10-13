// <copyright file="OccurenceParamController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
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
        /// Initializes a new instance of the <see cref="OccurenceParamController"/> class.
        /// </summary>
        /// <param name="occurenceParameter">The occurenceParameter.</param>
        /// <param name="sharedServices">The shared Services.</param>
        /// <param name="commonService">The commonService.</param>
        public OccurenceParamController(IOccurenceParameter occurenceParameter, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.occurenceParameter = occurenceParameter ?? throw new ArgumentNullException(nameof(occurenceParameter));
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

            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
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
