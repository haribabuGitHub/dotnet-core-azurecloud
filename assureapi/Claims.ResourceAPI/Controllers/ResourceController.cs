using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Claims.Models;
using Claims.ResourceAPI.Helpers;
using Claims.Security;
using Claims.Security.Encryption;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace Claims.ResourceAPI.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        /// <summary>
        /// AppSetting Keys
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        /// <summary>
        /// The user login
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The client identifier
        /// </summary>
        private int? clientId;

        /// <summary>
        /// User Name
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="configuration">Configuration service containing appSetting json</param>
        /// <param name="connectionStringProvider">Connection String Provider</param>
        public ResourceController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            configKeys = configuration;
            ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int);
                }
                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(dsnName))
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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(UserName, DSNName, ClientId, configKeys, ConnectionStringKeys);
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
        /// Gets Resources by Page Id
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("pages/{pageId:int}")]
        public IActionResult GetResourceByPageId([FromRoute]int pageId)
        {
            try
            {
                ResourceProvider resourceProvider = new ResourceProvider();
                return new OkObjectResult(resourceProvider.GetResourcesForPage(pageId, string.Empty, this.LanguageCode, this.ClientId, configKeys, ConnectionStringKeys));
            }
            catch(Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }

        /// <summary>
        /// Gets Resources by Page Id
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("pages/{pageName:alpha}")]
        public IActionResult GetResourceByPageName([FromRoute]string pageName)
        {
            try { 
            ResourceProvider resourceProvider = new ResourceProvider();
            return new OkObjectResult(resourceProvider.GetResourcesForPage(default(int), pageName, this.LanguageCode, this.ClientId, configKeys, ConnectionStringKeys));
            }
            catch (Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }

        [HttpGet]
        [Route("gridstate/{gridId:alpha}")]
        public IActionResult GetGridState([FromRoute]string gridId)
        {
            try
            {
                ResourceProvider resourceProvider = new ResourceProvider();
                return new OkObjectResult(resourceProvider.GetGridState(gridId, UserLogin, configKeys, ConnectionStringKeys));
            }
            catch (Exception ex)
            {
                return this.NotFound("Error : " + ex.Message);
            }
        }
    }
}