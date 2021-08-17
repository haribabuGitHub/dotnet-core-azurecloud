// <copyright file="ClaimTypeChangeOptionController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using Claims.Common;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Utilities.API.Handlers.AccessHandler;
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
        /// AppSetting keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection string list.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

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
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">he connection string provider.</param>
        /// <param name="hostingEnv">The hosting env.</param>
        /// <param name="actionDescriptorProvider">The action descriptor provider.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="commonService">The commonService.</param>
        public ClaimTypeChangeOptionController(IClaimTypeChangeOptionsAdaptor claimTypeChangeOptions, IClaimTypeChangeOptionAdaptor claimTypeChangeOption, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IHttpContextAccessor httpContextAccessor, ICommonService commonService)
        : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, null, commonService)
        {
            this.claimTypeChangeOptions = claimTypeChangeOptions;
            this.claimTypeChangeOption = claimTypeChangeOption;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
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
            lstclaimtypeout = ClaimTypeChangeHelper.GetClaimTypeList(this.UserLogin, this.configKeys, this.connectionStringKeys, this.claimTypeChangeOptions);
            objClaimTypeChangeOption.Embedded = lstclaimtypeout;
            int listCount = (lstclaimtypeout.ClaimType != null) ? lstclaimtypeout.ClaimType.Count : 0;
            objClaimTypeChangeOption.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.httpContextAccessor, listCount, this.configKeys, format);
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
            responseClaimType = ClaimTypeChangeHelper.SaveClaimType(this.UserLogin, this.configKeys, this.connectionStringKeys, this.claimTypeChangeOption, claimtype);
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
            responseClaimType = ClaimTypeChangeHelper.UpdateClaimType(this.UserLogin, this.configKeys, this.connectionStringKeys, this.claimTypeChangeOption, claimtype);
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
            ClaimTypeChangeHelper.DeleteClaimType(this.UserLogin, this.configKeys, this.connectionStringKeys, this.claimTypeChangeOption, rowId);
            return new OkObjectResult(true);
        }
    }
}