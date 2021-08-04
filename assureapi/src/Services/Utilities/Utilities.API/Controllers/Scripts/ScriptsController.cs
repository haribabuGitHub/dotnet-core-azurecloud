// <copyright file="ScriptsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers.Scripts
{
    using System;
    using System.Threading.Tasks;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.Application;
    using Utilities.Application.Models.Scripts;

    /// <summary>
    /// ScriptsController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class ScriptsController : NonFdmBaseController
    {
        /// <summary>
        /// Script Editor Interface.
        /// </summary>
        private readonly IScript scriptEditor;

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
        /// <param name="fileProvider">The file provider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public ScriptsController(IScript script, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
             : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.scriptEditor = script ?? throw new ArgumentNullException(nameof(script));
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
            _ = await this.scriptEditor.SaveScript(script, this.UserLogin, this.AuthenticationToken);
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
            ScriptEditorList scriptEditorList = new ScriptEditorList
            {
                Embedded = new EditorList(),
            };
            scriptEditorList.Embedded.List = this.scriptEditor.GetScripts(this.UserLogin);
            scriptEditorList.Options = this.CreateAccessLinks(string.Empty);
            return new OkObjectResult(scriptEditorList);
        }
    }
}