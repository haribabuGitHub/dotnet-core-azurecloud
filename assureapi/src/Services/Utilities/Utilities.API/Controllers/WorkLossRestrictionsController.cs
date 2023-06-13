// <copyright file="WorkLossRestrictionsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Cache;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// WorkLossRestrictionsMappingController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class WorkLossRestrictionsController : NonFdmBaseController
    {
        /// <summary>The  IWorkLossRestrictions interface.</summary>
        private readonly IWorkLossRestrictions workLoss;

        /// <summary>The  workLossRestriction interface.</summary>
        private readonly IWorkLossRestriction workLossRestriction;

        /// <summary>Initializes a new instance of the <see cref="WorkLossRestrictionsController"/> class.</summary>
        /// <param name="workLossRestrictions">The work loss restrictions.</param>
        /// <param name="workLossRestriction">The work loss restriction.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The Common Service.</param>
        /// <exception cref="ArgumentNullException">workLossRestrictions.</exception>
        public WorkLossRestrictionsController(
          IWorkLossRestrictions workLossRestrictions,
          IWorkLossRestriction workLossRestriction,
          ISharedServices sharedServices,
          ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.workLoss = workLossRestrictions ?? throw new ArgumentNullException(nameof(workLossRestrictions));
            this.workLossRestriction = workLossRestriction ?? throw new ArgumentNullException(nameof(workLossRestriction));
        }

        /// <summary>
        /// Gets the Work Loss Restrictions.
        /// </summary>
        /// <returns>Work Loss Restrictions.</returns>
        [Route("", Name = "worklossrestrictions_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetWorkLoss()
        {
            WorkLossRestrictionsMapping worklistmapping = WorkLossRestrictionsHelper.GetWorkLossList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.workLoss, this.AuthenticationToken);
            worklistmapping.Options = this.CreateAccessLinks("worklossrestrictions");
            return this.Ok(worklistmapping);
        }

        /// <summary>
        /// Create Work loss.
        /// </summary>
        /// <param name="workLossRestrictions">workLossRestrictions Object.</param>
        /// <returns>Save the Work Loss.</returns>
        [Route("", Name = "worklossrestrictions_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateWorkLoss([FromBody] WorkLossRestrictions workLossRestrictions)
        {
            WorkLossRestrictions worklossrestrictions = WorkLossRestrictionsHelper.SaveWorkLoss(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.workLossRestriction, workLossRestrictions);
            return this.Ok(worklossrestrictions);
        }

        /// <summary>
        /// Delete work loss.
        /// </summary>
        /// <param name="rowId">The rowId.</param>
        /// <returns>true if deleted.</returns>
        [Route("{rowId:int}", Name = "worklossrestrictions_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteWorkLoss([FromRoute] int rowId)
        {
            bool success;
            success = WorkLossRestrictionsHelper.DeleteWorkLoss(this.UserLogin, this.Configuration, this.ConnectionStrings, this.workLossRestriction, rowId);
            return this.Ok(success);
        }

        /// <summary>
        /// GetWorkLossDetails.
        /// </summary>
        /// <returns>Get WorkLoss Details.</returns>
        [Route("workLossDetails", Name = "worklossrestrictions_view3")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetWorkLossDetails()
        {
            WorkLossList workLossList = new WorkLossList();
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings);
            WorkLossRestrictionsHelper.LoadDropDownLists(workLossList, this.UserLogin, this.Configuration, this.AuthenticationToken, localCache);
            return this.Ok(workLossList);
        }
    }
}
