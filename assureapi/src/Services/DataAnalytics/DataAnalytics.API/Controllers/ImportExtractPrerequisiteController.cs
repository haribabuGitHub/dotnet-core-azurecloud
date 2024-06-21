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
    [Route("ImportExtract")]
    [ApiController]
    public class ImportExtractPrerequisiteController : ControllerBase
    {
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IImportExtractPrerequisiteHelper prerequisiteHelper;
        private UserLogin userLogin = null;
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
        public ImportExtractPrerequisiteController(IImportExtractPrerequisiteHelper prerequisiteHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.prerequisiteHelper = prerequisiteHelper;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }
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
        /// ImportExtractPrerequisite.
        /// </summary>
        /// <param name="moduleName">moduleName.</param>
        /// <returns></returns>
        [Route("prerequisite", Name = "ImportExtractPrerequisite")]
        [HttpGet]
        public IActionResult GetSettings()
        {
            this.Request.Query.TryGetValue("ModuleName", out StringValues moduleName);
            return Ok(this.prerequisiteHelper.GetImportExtractPrerequisite(moduleName, this.UserLogin));
        }

    }
}
