namespace Claims.UtilitiesAPI.Controllers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.Handlers.AccessHandler;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    [Route("[controller]")]
    [ApiController]
    public class ScriptsController : ControllerBase
    {


        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        protected string AuthenticationToken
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
        /// Script Editor Interface.
        /// </summary>
        private readonly IScript scriptEditor;

        /// <summary>
        /// Config Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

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
        private ConnectionStrings connectionStringKeys;
        private string authToken;


        /// <summary>
        /// Gets DSNName.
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
        /// Gets UserName.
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
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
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
        private int ClientId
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
        /// Initializes a new instance of the <see cref="ScriptsController"/> class.
        /// Constructor to Intialize.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="configuration">Configuration.</param>
        /// <param name="connectionStringProvider">Connectionstring Provider.</param>
        public ScriptsController(IScript script, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.scriptEditor = script;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Get the Script Record.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <returns>Script Record.</returns>
        [Route("{scriptId:int}", Name = "scripts_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetScript(int scriptId)
        {
            int scriptType = this.Request.Query.TryGetValue("type", out StringValues type) ? Convert.ToInt32(type) : -1;
            string scriptModel = this.Request.Query.TryGetValue("model", out StringValues model) ? Convert.ToString(model) : string.Empty;
            Script script = this.scriptEditor.GetScript(scriptId, scriptType, scriptModel, this.UserLogin);
            return new OkObjectResult(script);
        }

        /// <summary>
        /// Save Scripts.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <returns>Return Script.</returns>
        [Route("", Name = "scripts_save")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public async Task<IActionResult> SaveScript([FromBody]Script script)
        {
            Script script1 = await this.scriptEditor.SaveScript(script, this.UserLogin, this.AuthenticationToken);
            return new OkObjectResult(script);
        }

        /// <summary>
        /// Delete the Script.
        /// </summary>
        /// <param name="scriptId">scriptId.</param>
        /// <returns>Message.</returns>
        [Route("{scriptId:int}", Name ="scripts_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "delete")]
        public IActionResult DeleteScript(int scriptId)
        {
            this.scriptEditor.DeleteScript(scriptId, this.UserLogin);
            return new OkObjectResult(string.Empty);
        }


        /// <summary>
        /// Retruns list of scripts.
        /// </summary>
        /// <returns>list.</returns>
        [Route("", Name = "scripteditorlist_get")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public ActionResult<List<Script>> GetScripts()
        {
            List<Script> list = this.scriptEditor.GetScripts(this.UserLogin);
            return new OkObjectResult(list);
        }

    }
}