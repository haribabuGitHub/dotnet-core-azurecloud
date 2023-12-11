using Claims.Models;
using Claims.Security;
using Claims.Security.Encryption;
using ImportTool.Application.Models;
using ImportTool.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using System;

namespace ImportTool.API.Controllers
{
    [ApiController]
    public class ValidationController : ControllerBase
    {
        private readonly IValidate importToolHelper;

        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Auth Token.
        /// </summary>
        private string authToken;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;
        private int? clientId;
        private UserLogin userLogin = null;
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<ValidationController> logger;
        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreController"/> class.
        /// </summary>
        /// <param name="importToolHelper">importToolHelper.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="logger">logger.</param>
        public ValidationController(IValidate importToolHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, ILogger<ValidationController> logger)
        {
            this.importToolHelper = importToolHelper;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.logger = logger;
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
                this.userLogin ??= new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);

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

        [Route("importtool/validation", Name = "ValidateData")]
        [HttpPost]
        public IActionResult ImportToolValidation([FromBody] ValidateDataModel validateData)
        {
            return new OkObjectResult(this.importToolHelper.ImportToolValidateData(validateData, this.logger, UserLogin, this.configKeys, this.connectionStringKeys));
        }
    }
}
