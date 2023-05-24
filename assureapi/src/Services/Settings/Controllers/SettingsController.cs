// <copyright file="CodesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Settings.API.Controllers
{
    using System;
    using System.Collections;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Primitives;
    using SettingsAPI.Helper;

    /// <summary>
    /// The Codes Controller.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodesController"/> class.
        /// The Codes Controller.
        /// </summary>
        /// <param name="codesListManager">codesListManager.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public SettingsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IFileProvider fileProvider,ISettingsHelper helper)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.fileProvider = fileProvider;
            this._helper = helper;
        }

        /// <summary>
        /// Gets the userlogin.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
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
        /// Gets clientid.
        /// </summary>
        protected virtual int ClientId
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
        /// Gets username.
        /// </summary>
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
        /// Gets dsnname.
        /// </summary>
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
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly ISettingsHelper _helper;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;
        private int? clientId;
        private UserLogin userLogin = null;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

        /// <summary>
        /// The key value from websettings file.
        /// </summary>
        /// <returns>Codes.</returns>
        [Route("websettings", Name = "websettings")]
        [HttpGet]
        public async Task<IActionResult> Websettings()
        {
            var elements = XElement.Load(this.fileProvider.GetFileInfo(Path.Combine("/storage/claims/userdata/configsetting/websetting.xml")).PhysicalPath).Elements().ToList();
            return await Task.Run(() => this.Ok(elements.ToDictionary(key => key.Attribute("SectionName").Value,
                                    val => val.Attribute("Location") != null ?
                                    val.Attribute("Location").Value : val.Value)));
        }

        /// <summary>
        /// The key value from appsettings file.
        /// </summary>
        /// <returns>Codes.</returns>
        [Route("appsettings", Name = "appsettings")]
        [HttpGet]
        public async Task<IActionResult> AppSettings()
        {
            var elements = XElement.Load(this.fileProvider.GetFileInfo(Path.Combine("/storage/claims/userdata/configsetting/appsetting.xml")).PhysicalPath).Elements().ToList();
            return await Task.Run(() => this.Ok(elements.ToDictionary(key => key.Attribute("SettingName").Value,
                                    val => val.Attribute("Location") != null ?
                                    val.Attribute("Location").Value : val.Value)));
        }

        /// <summary>
        /// Get appsetting value for any key
        /// </summary>
        /// <param name="keyname">keyname</param>
        /// <returns></returns>
        [Route("appkeys/{keyname}", Name = "appkeys")]
        [HttpGet]
        public IActionResult GetAppkeys([FromRoute] string keyname)
        {
            string keyvalue = _helper.GetAppkeys(keyname, this.UserLogin, this.ClientId, configKeys);
            return Ok(keyvalue);
        }

        /// <summary>
        /// Get Name Values
        /// </summary>
        /// <param name="sectionname">sectionname</param>
        /// <returns>Hashtable</returns>
        [Route("namevaluekeys/{sectionname}", Name = "namevaluekeys")]
        //[ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "sectionname" })]
        [HttpGet]
        public IActionResult GetNameValueKeys([FromRoute] string sectionname)
        {
            Hashtable objDictSection = _helper.GetNameValueKeys(sectionname, this.UserLogin, this.ClientId, configKeys);
            return Ok(objDictSection);
        }
       
        /// <summary>
        /// Clear All Cached Keys
        /// </summary>
        /// <returns></returns>
        [Route("removeall", Name = "getgachedkeyscleared")]
        [HttpGet]
        public IActionResult GetCachedKeysCleared()
        {
            bool response = _helper.ClearCachedKeys(this.ClientId, configKeys);
            return Ok(response);
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>Test route for platform.</returns>
        [HttpGet]
        [Route("settingstest")]
        [AllowAnonymous]
        public IActionResult SettingsTest()
        {
            string success = "Connected With Settings Services master";
            return new OkObjectResult(success);
        }
    }
}