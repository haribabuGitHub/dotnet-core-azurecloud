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
        private readonly ISharedServices sharedServices;
        private int? clientId;
        private string dsnName = string.Empty;
        private readonly AuthenticationHelper Helper;

        /// <summary>
        /// Gets clientId.
        /// </summary>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = default(int);
                    bool clientPresent = this.Request.Headers.TryGetValue("clientId", out StringValues value);
                    if (clientPresent)
                    {
                        this.clientId = this.configuration.GetValue<bool>("CloudDeployed") ? Convert.ToInt32(RMCryptography.DecryptString(value)) : Convert.ToInt32(value);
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

        /// <summary>
        /// AuthenticationController class constructor.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public AuthenticationController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, ISharedServices sharedServices)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStringProvider.GetConnectionStrings();
            this.sharedServices = sharedServices;
            this.Helper = new AuthenticationHelper(this.configuration, this.connectionStrings);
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
    }
}