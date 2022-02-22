// <copyright file="WorkersCompTransMappingController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.WorkersCompTrans;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// WorkersCompTransMappingController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class WorkersCompTransMappingController : NonFdmBaseController
    {
        private readonly IWorkersCompTransMappingAdaptor workersCompTransMappingAdaptor;

        /// <summary>Initializes a new instance of the <see cref="WorkersCompTransMappingController"/> class.</summary>
        /// <param name="workersCompTransMappingAdaptor">The workers comp Trans Mapping.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The Common Service.</param>
        /// <exception cref="ArgumentNullException">workLossRestrictions.</exception>
        public WorkersCompTransMappingController(
             IWorkersCompTransMappingAdaptor workersCompTransMappingAdaptor,
             ISharedServices sharedServices,
             ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.workersCompTransMappingAdaptor = workersCompTransMappingAdaptor ?? throw new ArgumentNullException(nameof(workersCompTransMappingAdaptor));
        }

        /// <summary>
        /// Gets the Workers Comp Trans Mapping.
        /// </summary>
        /// <param name="selectedJurisdiction">The Selected Jurisdiction.</param>
        /// <returns>Workers Comp Trans Mapping.</returns>
        [Route("", Name = "workerscomptransmapping_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetWorkersCompTrans([FromQuery] string selectedJurisdiction)
        {
            WorkersCompTransMapping workersCompTransMapping = WorkersCompTransMappingHelper.GetWorkersCompTransList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.workersCompTransMappingAdaptor, selectedJurisdiction);
            workersCompTransMapping.Options = this.CreateAccessLinks("WorkersCompTransMapping");
            if (workersCompTransMapping != null && workersCompTransMapping.Embedded != null && workersCompTransMapping.Embedded.BenefitsList != null)
            {
              workersCompTransMapping.Embedded.WCTransactionTypeList?.RemoveAll(item => workersCompTransMapping.Embedded.BenefitsList.Any(item2 => item.Value == item2.WCTransactionTypeID.ToString()));
            }

            return this.Ok(workersCompTransMapping);
        }

        /// <summary>
        /// Delete workers comp.
        /// </summary>
        /// <param name="rowIds">The rowId.</param>
        /// <returns>true if deleted.</returns>
        [Route("{rowIds}", Name = "workerscomptransmapping_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteWorkersComp([FromRoute] string rowIds)
        {
            bool success = WorkersCompTransMappingHelper.DeleteWorkersComp(this.UserLogin, this.Configuration, this.ConnectionStrings, this.workersCompTransMappingAdaptor, rowIds);
            return this.Ok(success);
        }

        /// <summary>
        /// Create Workers comp.
        /// </summary>
        /// <param name="newRow">WorkersCompTrans Object.</param>
        /// <returns>Save the Workers Comp.</returns>
        [Route("", Name = "workerscomptransmapping_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateWorkersComp([FromBody] WorkersCompTrans newRow)
        {
            bool success = WorkersCompTransMappingHelper.SaveWorkersComp(this.UserLogin, this.Configuration, this.ConnectionStrings, this.workersCompTransMappingAdaptor, newRow);
            return this.Ok(success);
        }
    }
}
