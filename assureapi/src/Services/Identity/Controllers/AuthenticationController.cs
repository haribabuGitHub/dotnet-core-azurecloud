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
    using Claims.Common;
    using System.Text;
    using Microsoft.Extensions.Primitives;
    using Claims.Security.Encryption;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Claims.Core;
    using Microsoft.AspNetCore.Hosting;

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
        private AuthenticationHelper Helper { get => new AuthenticationHelper(this.ClientId, this.configuration, this.connectionStrings); }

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
                    if(clientPresent) {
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
        }

        /// <summary>
        /// Gets Authentication.
        /// </summary>
        /// <returns>Authentication object.</returns>
        [HttpGet]
        [Route("", Name = "GetAuthentication")]
        [AllowAnonymous]
        public IActionResult Get()
        {
            //Not tested.
            Authentication authentication = new Authentication();
            Helper.IsSSOEnabled(authentication);

            if (this.configuration.GetValue<bool>("UseCaptcha"))
            {
                authentication.CaptchaText = "true";
                authentication.CaptchaInformation = AuthenticationHelper.GetCaptchaInformation();
            }

            authentication.Links = new Dictionary<string, LinkObject>();

            return new OkObjectResult(authentication);
        }

        /// <summary>
        /// Gets captcha information.
        /// </summary>
        /// <returns>Captcha object.</returns>
        [Route("captcha", Name = "GetCaptcha")]
        [HttpGet]
        public IActionResult GetCaptcha()
        {
            //Not tested.
            Captcha captchaObj = default(Captcha);
            if (this.configuration.GetValue<bool>("UseCaptcha"))
            {
                captchaObj = AuthenticationHelper.GetCaptchaInformation();
            }

            return new OkObjectResult(captchaObj);
        }

        /// <summary>
        /// Gets the authentication.
        /// </summary>
        /// <returns>The authentication</returns>
        [Route("", Name = "Authenticate")]
        [HttpPost]
        public IActionResult Authenticate(Authentication authentication)
        {
            //Not tested.
            authentication.ClientId = this.ClientId;
            Helper.GetUserId(authentication);
            Helper.GetUserFullName(authentication);
            authentication.Links = new Dictionary<string, LinkObject>
            {
                { "self", new LinkObject(Url.Link("GetAuthentication", null)) },
                { "datasources", new LinkObject(Url.Link("GetDataSourceList", new { authenticationId = authentication.AuthenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled })) }
            };
            AuthenticationHelper.EncryptAuthentication(authentication);
            this.Response.Headers.Add("Authorization", "basic " + Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(string.Format("{0}:{1}", authentication.UserName, authentication.Password))));
            this.Response.Headers.Add("Access-Control-Expose-Headers", "Authorization");
            authentication.Password = string.Empty;
            authentication.UserName = string.Empty;
            return new OkObjectResult(authentication);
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
                            new LinkObject(Url.Link("GetUserViewList",
                        new
                        {
                            authenticationId,
                            dataSourceId = dataSource.DataSourceId,
                            IsSSOEnable = authentication.IsSAMLSSOEnabled,
                        }))
                        }
                    };
                });

            dataSources.Links = new Dictionary<string, LinkObject>
            {
                { "self", new LinkObject(Url.Link("GetDataSourceList", new { authenticationId, IsSSOEnable = authentication.IsSAMLSSOEnabled })) }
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
            ViewList views = new ViewList
            {
                Views = Helper.GetUserViews(authentication)
            };

            if (views.Views.Count.Equals(default))
            {
                views.Views.Add(new View());
            }

            views.Views.ForEach(
                view =>
                {
                    view.Links = new Dictionary<string, LinkObject>
                    {
                        { "zones", new LinkObject(Url.Link("GetUserZones", new { authenticationId, dataSourceId, view.ViewId, IsSSOEnable = authentication.IsSAMLSSOEnabled })) }
                    };
                }
                );

            views.Links = new Dictionary<string, LinkObject>
            {
                { "self", new LinkObject(Url.Link("GetUserViewList", new { authenticationId, dataSourceId, IsSSOEnable = authentication.IsSAMLSSOEnabled })) }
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
            authentication.IsAuthenticated = true;
            ZoneList zones = new ZoneList
            {
                Zones = Helper.GetZones(authentication, sharedServices),
                Links = new Dictionary<string, LinkObject>()
            };
            zones.Links.Add("self", new LinkObject(Url.Link("GetUserZones", new { authenticationId, dataSourceId, viewId, IsSSOEnable = authentication.IsSAMLSSOEnabled })));
            return Ok(zones);

        }

        /// <summary>
        /// Creates token for the user.
        /// </summary>
        /// <param name="authenticationId">authenticationId.</param>
        /// <param name="authentication">authentication object.</param>
        /// <returns></returns>
        [Route("{authenticationId}/Token", Name = "CreateToken")]
        [HttpPost]
        [AllowAnonymous]
        public IActionResult CreateToken(int authenticationId, Authentication authentication)
        {
            //Not working due to BinaryFormatter.Serealize not supported in .NET5.
            AuthenticationHelper.GetPasswordAndGUID(authentication, this.Request);
            authentication.ClientId = this.ClientId;
            authentication.AuthenticationId = authenticationId;
            AuthenticationHelper.GetHeaderValue(this.Request, "ViewId", out string viewId);
            authentication.ViewId = Conversion.CastToType<int>(viewId, out bool _);
            return new OkObjectResult(Helper.CreateUserToken(authentication));
        }

        /// <summary>
        /// Loads user from Token.
        /// </summary>
        /// <returns></returns>
        [Route("{authenticationId}/Token", Name = "LoadToken")]
        [HttpGet]
        public IActionResult LoadToken()
        {
            //Not tested.
            AuthenticationHelper.GetHeaderValue(this.Request, "Authorization", out string token);
            Helper.LoadUserFromToken(token);
            return new OkObjectResult("User Loaded");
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
            string success = "Connected With Identity Services master Edited";
            return new OkObjectResult(success);
        }
    }
}