namespace Utilities.API.Controllers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.Application.Models.Scripts;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Utilities.Application.Interfaces;
    using Microsoft.Extensions.FileProviders;

    /// <summary>
    /// ScriptsController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class ScriptsController : NonFDMBaseController
    {
        /// <summary>
        /// Script Editor Interface.
        /// </summary>
        private readonly IScript scriptEditor;

        /// <summary>
        /// Config Keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// connectionStringKeys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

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
        /// Initializes a new instance of the <see cref="ScriptsController"/> class.
        /// Constructor to Intialize.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="configuration">Configuration.</param>
        /// <param name="connectionStringProvider">Connectionstring Provider.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        public ScriptsController(IScript script, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider)
             : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider)
        {
            this.scriptEditor = script ?? throw new ArgumentNullException(nameof(script));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Get the Script Record.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <returns>Script Record.</returns>
        [Route("{scriptId:int}", Name = "scripts_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetScript(int scriptId)
        {
            int scriptType = this.Request.Query.TryGetValue("type", out StringValues type) ? Convert.ToInt32(type) : -1;
            string scriptModel = this.Request.Query.TryGetValue("model", out StringValues model) ? Convert.ToString(model) : string.Empty;
            Script script = this.scriptEditor.GetScript(scriptId, scriptType, scriptModel, this.UserLogin);
            script.Options = this.CreateAccessLinks(string.Empty);
            return new OkObjectResult(script);
        }

        /// <summary>
        /// Save Scripts.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <returns>Return Script.</returns>
        [Route("", Name = "scripts_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public async Task<IActionResult> SaveScript([FromBody]Script script)
        {
            Script script1 = await this.scriptEditor.SaveScript(script, this.UserLogin, this.AuthenticationToken);
            return new OkObjectResult(script);
        }

        /// <summary>
        /// Save Scripts.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <returns>Return Script.</returns>
        [Route("", Name = "scripts_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "create")]
        public async Task<IActionResult> CreateScript([FromBody]Script script)
        {
            Script script1 = await this.scriptEditor.SaveScript(script, this.UserLogin, this.AuthenticationToken);
            return new OkObjectResult(script1);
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
        public ActionResult<ScriptEditorList> GetScripts()
        {
            ScriptEditorList scriptEditorList = new ScriptEditorList();
            scriptEditorList.Embedded = new EditorList();
            scriptEditorList.Embedded.List = this.scriptEditor.GetScripts(this.UserLogin);
            scriptEditorList.Options = this.CreateAccessLinks(string.Empty);
            return new OkObjectResult(scriptEditorList);
        }

    }
}