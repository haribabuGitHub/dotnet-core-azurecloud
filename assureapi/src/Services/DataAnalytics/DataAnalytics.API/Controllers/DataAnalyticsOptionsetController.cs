// <copyright file="DataAnalyticsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Claims.Security;
using Claims.Security.Encryption;
using DataAnalytics.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;

namespace DataAnalytics.API.Controllers
{
    /// <summary>
    /// DataAnalyticsController.
    /// </summary>
    [ApiController]
    [Route("dataanalytics/optionset")]
    public class DataAnalyticsController : ControllerBase
    {
        private readonly IDataAnalyticsHelper dataAnalyticsHelper;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Auth Token.
        /// </summary>
        private string authToken;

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
        public DataAnalyticsController(IDataAnalyticsHelper dataAnalyticsHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.dataAnalyticsHelper = dataAnalyticsHelper;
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
        /// GetOptionSet.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="optionsetId">optionsetId.</param>
        /// <returns></returns>
        [Route("{optionsetId}", Name = "dataAnalyticssettings")]
        [HttpGet]
        public IActionResult GetSettings(int optionsetId)
        {
            return Ok(this.dataAnalyticsHelper.GetOptionsetSettings(optionsetId, this.UserLogin, this.connectionStringKeys));
        }

        /// <summary>
        /// GetOptionSet.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="optionsetId">optionsetId.</param>
        /// <returns></returns>
        [Route("", Name = "dataAnalyticsoptions")]
        [HttpOptions]
        public IActionResult GetSettingsOptions(int optionsetId)
        {
            return Ok(this.dataAnalyticsHelper.GetOptionsetSettings(optionsetId, this.UserLogin, this.connectionStringKeys));
        }
    }
}
