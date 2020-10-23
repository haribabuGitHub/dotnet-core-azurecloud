namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Common;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.Models;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// UtilitiesController Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class UtilitiesController : NonFDMBaseController
    {
        /// <summary>
        /// AppSetting Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        private readonly IHttpContextAccessor httpContextAccessor;

        private readonly IWebHostEnvironment hostingEnv;

        /// <summary>
        /// Initializes a new instance of the <see cref="UtilitiesController"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="hostingEnv">hostingEnv.</param>
        /// <param name="actionDescriptorProvider">actionDescriptorProvider.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public UtilitiesController(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IHttpContextAccessor httpContextAccessor)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.hostingEnv = hostingEnv;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
        }

        /// <summary>
        /// Get Utilities Zone Menu.
        /// </summary>
        /// <returns>Return Utilities Zone.</returns>
        [Route("menu")]
        [HttpGet]
        public async Task<IActionResult> GetMenuAsync()
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            MenuList menuList = null;
            try
            {
                menuList = objHelper.GetMenu(this.hostingEnv, this.UserLogin, this.configKeys, this.connectionStringKeys);
                menuList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, menuList.Embedded.MenuList.Count, this.httpContextAccessor, menuList.Embedded.MenuList.Count, this.configKeys);
            }
            catch (Exception) { }
            return await Task.Run(() => this.Ok(menuList));
        }
    }
}
