// <copyright file="ClaimTypeChangeOptionController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.ClaimTypeChange;
    using Utilities.Infrastructure;

    /// <summary>
    ///  ClaimTypeChangeOptionController.
    /// </summary>
    [Route("claimtypechangeoptions")]
    [ApiController]

    public class ClaimTypeChangeOptionController : NonFdmBaseController
    {
        /// <summary>
        ///  The  ClaimTypeChangeOptions interface.</summary>
        /// </summary>
        private readonly IClaimTypeChangeOptionsAdaptor claimTypeChangeOptions;

        /// <summary>
        ///  The  ClaimTypeChangeOption interface.</summary>
        /// </summary>
        private readonly IClaimTypeChangeOptionAdaptor claimTypeChangeOption;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimTypeChangeOptionController"/> class.
        /// </summary>
        /// <param name="claimTypeChangeOptions">The ClaimTypeChangeOptions.</param>
        /// <param name="claimTypeChangeOption">The ClaimTypeChangeOption.</param>
        /// <param name="sharedServices">The shared services.</param>
        public ClaimTypeChangeOptionController(IClaimTypeChangeOptionsAdaptor claimTypeChangeOptions, IClaimTypeChangeOptionAdaptor claimTypeChangeOption, ISharedServices sharedServices)
        : base(sharedServices, null)
        {
            this.claimTypeChangeOptions = claimTypeChangeOptions;
            this.claimTypeChangeOption = claimTypeChangeOption;
        }

        /// <summary>Gets the ClaimTypechangeoption.</summary>
        /// <returns>ClaimTypechangeoption List.</returns>
        [Route("", Name = "claimtypechangeoption_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetClaimType()
        {
            string format = "all";
            ClaimTypeChangeOption objClaimTypeChangeOption = new ClaimTypeChangeOption();
            ListClaimType lstclaimtypeout;
            lstclaimtypeout = ClaimTypeChangeHelper.GetClaimTypeList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.claimTypeChangeOptions);
            objClaimTypeChangeOption.Embedded = lstclaimtypeout;
            int listCount = (lstclaimtypeout.ClaimType != null) ? lstclaimtypeout.ClaimType.Count : 0;
            objClaimTypeChangeOption.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            objClaimTypeChangeOption.Options = this.CreateAccessLinks("claimtypechangeoption");
            return new OkObjectResult(objClaimTypeChangeOption);
        }

        /// <summary>Creates the ClaimTypechangeoption.</summary>
        /// <param name="claimtype">The  ClaimTypechangeoption object.</param>
        /// <returns>New Record added.</returns>
        [Route("", Name = "claimtypechangeoption_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateClaimType(ClaimType claimtype)
        {
            ClaimType responseClaimType;
            responseClaimType = ClaimTypeChangeHelper.SaveClaimType(this.UserLogin, this.Configuration, this.ConnectionStrings, this.claimTypeChangeOption, claimtype);
            return new OkObjectResult(responseClaimType);
        }

        /// <summary>Updates the ClaimTypechangeoption.</summary>
        /// <param name="claimtype">The  ClaimTypechangeoption object.</param>
        /// <returns>update the existing.</returns>
        [Route("", Name = "claimtypechangeoption_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateClaimType(ClaimType claimtype)
        {
            ClaimType responseClaimType;
            responseClaimType = ClaimTypeChangeHelper.UpdateClaimType(this.UserLogin, this.Configuration, this.ConnectionStrings, this.claimTypeChangeOption, claimtype);
            return new OkObjectResult(responseClaimType);
        }

        /// <summary>Deletes the ClaimTypeChangeOption.</summary>
        /// <param name="rowId">The row identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [Route("{rowId:int}", Name = "claimtypechangeoption_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteClaimType([FromRoute] int rowId)
        {
            ClaimTypeChangeHelper.DeleteClaimType(this.UserLogin, this.Configuration, this.ConnectionStrings, this.claimTypeChangeOption, rowId);
            return new OkObjectResult(true);
        }
    }
}