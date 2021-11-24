// <copyright file="ExtractToolsOptionsetController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using Claims.Security.Encryption;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;

namespace DataAnalytics.API.Controllers
{
    /// <summary>
    /// ExtractToolsOptionsetController.
    /// </summary>
    [ApiController]
    [Route("extracttools/optionset")]
    public class ExtractToolsOptionsetController : ControllerBase
    {
        private readonly IExtractToolsOptionsetHelper extractToolsOptionsetHelper;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;
        private int? clientId;
        private UserLogin userLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchController"/> class.
        /// </summary>
        /// <param name="searchHelper">searchHelper.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public ExtractToolsOptionsetController(IExtractToolsOptionsetHelper extractToolsOptionsetHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.extractToolsOptionsetHelper = extractToolsOptionsetHelper;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets the userlogin.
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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets userName.
        /// </summary>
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
        /// Gets dSNName.
        /// </summary>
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
        /// Gets clientId.
        /// </summary>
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
        /// Saves the Option Set
        /// </summary>
        /// <returns>Option Set Save Status</returns>
        [Route("", Name = "extracttoolsformsavesettings")]
        [HttpPost]        
        public IActionResult SaveSettings([FromBody] ExtractToolOptions extractOptionset)
        { 
            return Ok(this.extractToolsOptionsetHelper.SaveOptionsetSettings(extractOptionset, this.UserLogin, this.connectionStringKeys));
        }
        /// <summary>
        /// GetOptionSet.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="optionsetId">optionsetId.</param>
        /// <returns></returns>
        [Route("{optionsetId}", Name = "extracttoolsformgetsettings")]
        [HttpGet]
        public IActionResult GetSettings(int optionsetId)
        {
            return Ok(this.extractToolsOptionsetHelper.GetOptionsetSettings(optionsetId,this.UserLogin, this.connectionStringKeys));
        }

        /// <summary>
        /// GetOptionSet.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="optionsetId">optionsetId.</param>
        /// <returns></returns>
        [Route("", Name = "extracttoolsformgetsettingsoptions")]
        [HttpOptions]
        public IActionResult GetSettingsOptions(int optionsetId)
        {
            return Ok(this.extractToolsOptionsetHelper.GetOptionsetSettings(optionsetId, this.UserLogin, this.connectionStringKeys));
        }
    }
}
