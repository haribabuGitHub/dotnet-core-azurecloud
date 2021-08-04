namespace Utilities.API.Controllers.Scripts
{
    using System;
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Utilities.Application.Models.Scripts;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Utilities.Application;
    using Microsoft.Extensions.FileProviders;

    /// <summary>
    /// Script Template Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class ScriptTemplatesController : NonFdmBaseController
    {
        /// <summary>
        /// scriptTemplate.
        /// </summary>
        private readonly IScriptTemplate scriptTemplate;

        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// onnectionstring Keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptTemplatesController"/> class.
        /// ScriptTemplatesController.
        /// </summary>
        /// <param name="scriptTempalte">scriptTempalte.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <param name="hostingEnv">hostingEnv.</param>
        /// <param name="actionDescriptorProvider">actionDescriptorProvider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public ScriptTemplatesController(IScriptTemplate scriptTempalte, IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hostingEnv,
            IActionDescriptorCollectionProvider actionDescriptorProvider,
            IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.scriptTemplate = scriptTempalte ?? throw new ArgumentNullException(nameof(scriptTempalte));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Gets DSNName.
        /// </summary>
        private new string DSNName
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
        /// Gets UserName.
        /// </summary>
        private new string UserName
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
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private new UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ??
                        new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        private new int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ?
                        (this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Script Template View.
        /// </summary>
        /// <returns>Script Template.</returns>
        [Route("", Name = "scripteditor_template_view")]
        [HttpGet]
        public IActionResult GetScriptTemplates()
        {
            ScriptTemplateList scriptTemplateList = new ScriptTemplateList();
            scriptTemplateList = this.scriptTemplate.GetScriptTemplates(this.UserLogin);
            return new OkObjectResult(scriptTemplateList);
        }
    }
}