// <copyright file="CodesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Claims.Models;
using Claims.Security;
using Claims.Security.Encryption;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;
using Settings.API.Helper;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Settings.API.Controllers
{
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
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public SettingsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider,
            IHttpContextAccessor httpContextAccessor, IFileProvider fileProvider,IHelper helper)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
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
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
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
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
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
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;
        private readonly IHelper _helper;
        private readonly IHttpContextAccessor httpContextAccessor;
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private ConnectionStrings connectionStringKeys;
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
        /// The key value from websettings file.
        /// </summary>
        /// <returns>Codes.</returns>
        [Route("websettings", Name = "websettings")]
        [HttpGet]
        public async Task<IActionResult> websettings()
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
        public async Task<IActionResult> appsettings()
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
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "keyname" })]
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
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "sectionname" })]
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
    }
}