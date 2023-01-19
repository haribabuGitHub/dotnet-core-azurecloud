// <copyright file="UtilitiesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Core;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;

    /// <summary>
    /// UtilitiesController Controller.
    /// </summary>
    [Route("")]
    [ApiController]
    public class UtilitiesController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UtilitiesController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The commonService.</param>
        public UtilitiesController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Get Utilities Zone Menu.
        /// </summary>
        /// <returns>Return Utilities Zone.</returns>
        [Authorize]
        [Route("menu")]
        [HttpGet]
        public async Task<IActionResult> GetMenuAsync()
        {
            MenuHelper objHelper = new MenuHelper();
            MenuList menuList = null;
            try
            {
                menuList = objHelper.GetMenu(this.HostEnvironment, this.UserLogin, this.Configuration, this.ConnectionStrings, this.AuthenticationToken);
                menuList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, menuList.Embedded.MenuList.Count, this.HttpContextAccessor, menuList.Embedded.MenuList.Count, this.Configuration);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }

            return await Task.Run(() => this.Ok(menuList));
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform.</returns>
        [HttpGet]
        [Route("utilitiestest")]
        [AllowAnonymous]
        public IActionResult UtilityTest()
        {
            string success = "Connected With Utilities Services master";
            return new OkObjectResult(success);
        }
    }
}