// <copyright file="FormatController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Controllers
{
    using System;
    using Claims.Models;
    using Claims.ResourceAPI.Models.Formats;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// FormatController class.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.ControllerBase" />
    [Authorize]
    [ApiController]
    public class FormatController : ControllerBase
    {
        /// <summary>
        /// The configuration keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// The connection string keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// the httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// The formats.
        /// </summary>
        private readonly IFormats format;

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
        /// The Auth Token.
        /// </summary>
        private string authToken;

        /// <summary>
        /// Initializes a new instance of the <see cref="FormatController"/> class.
        /// </summary>
        /// <param name="formats">the formats.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="httpContextAccessor">the httpContextAccessor.</param>
        public FormatController(IFormats formats, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.format = formats;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                if (this.userLogin is null)
                {
                    this.userLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        private string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        this.clientId = default(int);
                    }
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
        private string UserName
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
        private string DSNName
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
        /// Gets the Formats.
        /// </summary>
        /// <returns>Formats.</returns>
        [HttpGet]
        [Route("resource/formats", Name = "GetFormats")]
        public IActionResult GetFormats()
        {
            Formats formatResponse = this.format.GetFormats(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.configKeys, this.Request, this.httpContextAccessor, this.UserLogin, this.connectionStringKeys);
            return this.Ok(formatResponse);
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>test route for platform.</returns>
        [HttpGet]
        [Route("format/dummy", Name = "GetFormats2")]
        public IActionResult GetFormatsTest2()
        {
            string success = "Connected With Format Services2";
            return new OkObjectResult(success);
        }
    }
}