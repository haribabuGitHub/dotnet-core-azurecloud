// <copyright file="ResourceController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Controllers
{
    using System;
    using Claims.Models;
    using Claims.ResourceAPI.Helpers;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// ResourceController class.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.ControllerBase" />
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        /// <summary>
        /// The configuration keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// The connection string keys.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceController"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        public ResourceController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Gets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets the name of the DSN.
        /// </summary>
        /// <value>
        /// The name of the DSN.
        /// </value>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(this.dsnName))
                {
                    this.Request.Headers.TryGetValue("dsnName", out StringValues value);
                    this.dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.dsnName;
            }
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        private string LanguageCode
        {
            get
            {
                return this.UserLogin.objUser.NlsCode.ToString();
            }
        }

        /// <summary>
        /// Gets the resource by page identifier.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("pages/{pageId:int}")]
        public IActionResult GetResourceByPageId([FromRoute]int pageId)
        {
            try
            {
                ResourceProvider resourceProvider = new ResourceProvider();
                return new OkObjectResult(resourceProvider.GetResourcesForPage(pageId, string.Empty, this.LanguageCode, this.ClientId, this.configKeys, this.connectionStringKeys));
            }
            catch (Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }

        /// <summary>
        /// Gets the resource by page name.
        /// </summary>
        /// <param name="pageName">Name of the page.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("pages/{pageName:alpha}")]
        public IActionResult GetResourceByPageName([FromRoute]string pageName)
        {
            try
            {
                ResourceProvider resourceProvider = new ResourceProvider();
                return new OkObjectResult(resourceProvider.GetResourcesForPage(default(int), pageName, this.LanguageCode, this.ClientId, this.configKeys, this.connectionStringKeys));
            }
            catch (Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridId">The grid identifier.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("gridstate/{gridId:alpha}")]
        public IActionResult GetGridState([FromRoute]string gridId)
        {
            try
            {
                ResourceProvider resourceProvider = new ResourceProvider();
                return new OkObjectResult(resourceProvider.GetGridState(gridId, this.UserLogin, this.configKeys, this.connectionStringKeys));
            }
            catch (Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }
    }
}