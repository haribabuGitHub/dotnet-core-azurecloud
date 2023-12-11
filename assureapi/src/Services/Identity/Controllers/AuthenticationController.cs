// <copyright file="AuthenticationController.cs" company="DXC Technology">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;
    using ClaimsAPI.Models;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Claims.Security.Encryption;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Claims.Core;
    using Claims.Common;
    using Claims.Cache;
    using Claims.Security;
    using Microsoft.Extensions.Logging;
	using Claims.ExceptionTypes;

	/// <summary>
	/// AuthenticationController class.
	/// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly AuthenticationHelper Helper;
        private readonly ISharedServices sharedServices;
        private string authToken;
        private int? clientId;
        private string dsnName = string.Empty;
        private UserLogin userLogin;
        private string userName;

        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<AuthenticationController> logger;

        /// <summary>
        /// AuthenticationController class constructor.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public AuthenticationController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, ISharedServices sharedServices, ILogger<AuthenticationController> logger)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStringProvider.GetConnectionStrings();
            this.sharedServices = sharedServices;
            this.Helper = new AuthenticationHelper(this.configuration, this.connectionStrings);
            this.logger = logger;
        }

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
        /// Gets clientId.
        /// </summary>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.configuration.GetValue<bool>("CloudDeployed"))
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
        /// Gets dsnname.
        /// </summary>
        private string DsnName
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

        private UserLogin UserLogin
        {
            get
            {
                this.userLogin ??= new UserLogin(this.UserName, this.DsnName, this.ClientId, this.configuration, this.connectionStrings, this.AuthenticationToken);
                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets User Name.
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
        /// Delete the groups/users permision from cache.
        /// </summary>
        /// <param name="dataSourceId">The datasource identifier.</param>
        /// <param name="groupId">The groupId.</param>
        /// <returns>
        /// bool value.
        /// </returns>
        [HttpDelete]
        [Route("datasources/{dataSourceId}/groups/{groupId}/clear", Name = "GroupCacheClear")]
        public IActionResult ClearGroupCache(int dataSourceId, int groupId)
        {
            string key = $"FUNC_ID_{dataSourceId}_{groupId}";
            this.logger.LogInformation("{key}", key);
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.configuration, this.connectionStrings);
            return this.Ok(localCache.RemoveSmsKeyFromCache(key));
        }

        /// <summary>
        /// Gets the authentication.
        /// </summary>
        /// <returns>The authentication</returns>
        [Route("{authenticationId}/DataSources", Name = "GetDataSourceList")]
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetDataSources(int authenticationId)
        {
            Authentication authentication = default;
            authentication = new Authentication
            {
                IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) && Convert.ToBoolean(IsSSOEnable.ToString())
            };
            AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.UseCognitoAuthenticated = this.configuration.GetValue<bool>("UseCognitoAuthentication");
            DataSourcesList dataSources = new DataSourcesList
            {
                DataSources = Helper.GetDataSourceList(authentication)
            };
            dataSources.DataSources.ForEach(
                dataSource =>
                {
                    dataSource.Links = new Dictionary<string, LinkObject>
                    {
                        {
                            "views",
                            new LinkObject(CommonFunctions.FormatHref(Url.Link("GetUserViewList",
                        new
                        {
                            authenticationId,
                            dataSourceId = dataSource.DataSourceId,
                            IsSSOEnable = authentication.IsSAMLSSOEnabled,
                        }), configuration, this.Request.IsHttps))
                        }
                    };
                });

            dataSources.Links = new Dictionary<string, LinkObject>
            {
                { "self", new LinkObject(CommonFunctions.FormatHref(Url.Link("GetDataSourceList", new { authenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled }), configuration, this.Request.IsHttps)) }
            };
            return new OkObjectResult(dataSources);
        }

        /// <summary>
        /// Gets the view list.
        /// </summary>
        /// <returns>View list</returns>
        [Route("{authenticationId}/DataSources/{dataSourceId}/Views", Name = "GetUserViewList")]
        [HttpGet]
        [AllowAnonymous]

        public IActionResult GetViewList(int authenticationId, int dataSourceId)
        {
            Authentication authentication = new Authentication
            {
                IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) && Convert.ToBoolean(IsSSOEnable.ToString())
            };
            AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.DsnId = dataSourceId;
            authentication.DsnName = this.DsnName;
            authentication.UseCognitoAuthenticated = this.configuration.GetValue<bool>("UseCognitoAuthentication");
            ViewList views = new ViewList
            {
                Views = Helper.GetUserViews(authentication)
            };

            if (views.Views.Count.Equals(default))
            {
                views.Views.Add(new View());
            }

            views.SystemDate = AuthenticationHelper.OverRideDate(authentication, configuration, connectionStrings).ToLongDateString();

            views.Views.ForEach(
                view =>
                {
                    view.Links = new Dictionary<string, LinkObject>
                    {
                        { "zones", new LinkObject(CommonFunctions.FormatHref(Url.Link("GetUserZones", new { authenticationId, dataSourceId, view.ViewId, IsSSOEnable = authentication.IsSAMLSSOEnabled }), configuration, this.Request.IsHttps)) }
                    };
                }
                );

            views.Links = new Dictionary<string, LinkObject>
            {
                { "self", new LinkObject(CommonFunctions.FormatHref(Url.Link("GetUserViewList", new { authenticationId, dataSourceId, IsSSOEnable = authentication.IsSAMLSSOEnabled }), configuration, this.Request.IsHttps)) }
            };
            return new OkObjectResult(views);
        }

        /// <summary>
        /// Gets the zones list.
        /// </summary>
        /// <param name="authenticationId">authenticationId.</param>
        /// <param name="dataSourceId">dataSourceId.</param>
        /// <param name="viewId">viewId.</param>
        /// <returns>Zones list.</returns>
        [Route("{authenticationId}/DataSources/{dataSourceId}/Views/{viewId}/Zones", Name = "GetUserZones")]
        [HttpGet]
        [AllowAnonymous]

        public IActionResult GetZones(int authenticationId, int dataSourceId, int viewId)
        {
            Authentication authentication = new Authentication
            {
                IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) && Convert.ToBoolean(IsSSOEnable.ToString())
            };
            AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            authentication.DsnId = dataSourceId;
            authentication.ViewId = viewId;
            authentication.DsnName = this.DsnName;
            authentication.UseCognitoAuthenticated = this.configuration.GetValue<bool>("UseCognitoAuthentication");
            ZoneList zones = new ZoneList
            {
                Zones = Helper.GetZones(authentication, sharedServices),
                Links = new Dictionary<string, LinkObject>()
            };
            zones.Links.Add("self", new LinkObject(CommonFunctions.FormatHref(Url.Link("GetUserZones", new { authenticationId, dataSourceId, viewId, IsSSOEnable = authentication.IsSAMLSSOEnabled }), configuration, this.Request.IsHttps)));
            return Ok(zones);

        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>test route For plaform.</returns>
        [HttpGet]
        [Route("identitytest")]
        [AllowAnonymous]
        public IActionResult IdentityTest()
        {
            string success = "Connected With Identity Services master";
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Saves User Preference Zone.
        /// </summary>
        /// <param name="zoneName">zoneName.</param>
        /// <returns>userPreferenceZone.</returns>
        [Route("userPreferenceZone/{zoneName}")]
        [HttpPost]
        [AllowAnonymous]
        public IActionResult SaveUserPreferenceZone(string zoneName)
        {
            Authentication authentication = new Authentication
            {
                ClientId = this.ClientId,
                DsnName = this.DsnName,
            };
            AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
            string userPreferenceZone = Helper.SaveUserPreferenceZone(authentication, zoneName);
            return Ok(userPreferenceZone);
        }

		/// <summary>
		/// Gets the image.
		/// </summary>
		/// <returns></returns>
		[HttpGet]
		[Route("image")]
		[AllowAnonymous]
		public IActionResult GetImage()
		{
			try
			{
				Authentication authentication = new Authentication
				{
					IsSAMLSSOEnabled = this.Request.Query.TryGetValue("IsSSOEnable", out StringValues IsSSOEnable) && Convert.ToBoolean(IsSSOEnable.ToString())
				};
				AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
				authentication.UserName = this.UserName;
				authentication.DsnName = this.DsnName;
				authentication.UseCognitoAuthenticated = this.configuration.GetValue<bool>("UseCognitoAuthentication");
				object jsonData = null;
				jsonData = Helper.GetImage(this.UserLogin.UserId, authentication);
				return Ok(jsonData);
			}
			catch (Exception ex)
			{
				throw new RMAppException(ex.Message);
			}
		}
	}
}