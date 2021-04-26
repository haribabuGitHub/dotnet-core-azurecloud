// <copyright file="CodesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.SharedFileAPI.Controllers
{
    using Claims.Cache;
    using Claims.Db;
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
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml.Linq;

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
        public SettingsController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IFileProvider fileProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
            this.fileProvider = fileProvider;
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
        [HttpGet]
        public IActionResult GetAppkeys([FromRoute] string keyname)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "KEYNAME", keyname }
            };
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
            string keyvalue;
            if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", keyname, this.UserLogin.objRiskmasterDatabase.ConnectionString), ClientId))
            {
                string sSQL = "SELECT VALUE FROM CONFIG_KEYS WHERE NAME=~KEYNAME~";
                object objRdr = DbFactory.ExecuteScalar(this.UserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters);
                if (objRdr != null)
                {
                    keyvalue = objRdr.ToString();
                }
                else
                {
                    keyvalue = configKeys.GetValue<string>(keyname);
                }
                objCacheCommonFunctions.AddValue2Cache<string>(String.Format("{0}_{1}", keyname, this.UserLogin.objRiskmasterDatabase.ConnectionString), ClientId, keyvalue);
            }
            else
            {
                keyvalue = objCacheCommonFunctions.RetreiveValueFromCache<string>(String.Format("{0}_{1}", keyname, this.UserLogin.objRiskmasterDatabase.ConnectionString), ClientId);
            }
            return Ok(keyvalue);
        }

        [Route("namevaluekeys/{sectionname}", Name = "namevaluekeys")]
        [HttpGet]
        public IActionResult GetNamevaluekeys([FromRoute] string sectionname)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "SECTIONAME", sectionname }
            };
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
            Hashtable objDictSection = new Hashtable();
            if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", sectionname, this.UserLogin.objRiskmasterDatabase.ConnectionString), ClientId))
            {
                string sSQL = "select distinct ck.name as NAME, ck.value as VALUE from config_sections cs"
                            + " inner join config_keys ck on cs.row_id=ck.section_id where cs.name=~SECTIONAME~";
                using (DbReader objRdr = DbFactory.ExecuteReader(this.UserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters))
                {
                    if (objRdr.Read())
                    {
                        do
                        {
                            objDictSection.Add(objRdr["NAME"].ToString(), objRdr["VALUE"].ToString());
                        }
                        while (objRdr.Read());
                    }
                    else
                    {
                        objDictSection = ConfigurationManager.GetSection(sectionname) as Hashtable;
                    }
                }
                objCacheCommonFunctions.AddValue2Cache<Hashtable>(String.Format("{0}_{1}", sectionname, this.UserLogin.objRiskmasterDatabase.ConnectionString), this.ClientId, objDictSection);
            }
            else
            {
                objDictSection = objCacheCommonFunctions.RetreiveValueFromCache<Hashtable>(String.Format("{0}_{1}", sectionname, this.UserLogin.objRiskmasterDatabase.ConnectionString), this.ClientId);
            }
            CheckConfigurationSection(objDictSection, sectionname);
            return Ok(objDictSection);
        }
        internal static void CheckConfigurationSection(object objConfigSection, string strSectionName)
        {
            if (objConfigSection == null)
            {
                throw new ConfigurationErrorsException(string.Format("Specified configuration section does not exist or has been removed: {0}", strSectionName));
            }
        }
    }
}