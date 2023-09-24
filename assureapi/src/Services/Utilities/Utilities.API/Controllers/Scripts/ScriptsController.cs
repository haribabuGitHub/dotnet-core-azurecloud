// <copyright file="ScriptsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers.Scripts
{
    using System;
    using System.Threading.Tasks;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Helpers;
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
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public ScriptsController(IScript script, ISharedServices sharedServices, ICommonService commonService)
             : base(sharedServices, commonService)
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
            scriptEditorList.Embedded = this.scriptEditor.GetScripts(this.UserLogin);
            scriptEditorList.Options = this.CreateAccessLinks(string.Empty);
            return new OkObjectResult(scriptEditorList);
        }

        /// <summary>
        /// Retruns list of scripts.
        /// </summary>
        /// <param name="scriptId">scriptId.</param>
        /// <returns>list.</returns>
        [Route("listview/{scriptId:int}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public ActionResult<ScriptEditorList> GetListViewScripts(int scriptId)
        {
            ScriptEditorList scriptEditorList = new ScriptEditorList
            {
                Embedded = new EditorList(),
            };
            int recordPerPage = RequestParmaHelper.GetPageSize(this.UserLogin, this.Configuration, this.ConnectionStrings);
            RequestParmaHelper.ProcessQueryData(this.Request, recordPerPage, out string format, out int pageSize, out int start);
            scriptEditorList.Embedded = this.scriptEditor.GetScripts(this.UserLogin, scriptId, pageSize, start);
            scriptEditorList.Options = this.CreateAccessLinks(string.Empty);
            if (scriptEditorList.Embedded.List != null)
            {
                start--;
                scriptEditorList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, scriptEditorList.Embedded.PageSize, this.HttpContextAccessor, scriptEditorList.Embedded.TotalRecords, this.Configuration, format);
            }
            return new OkObjectResult(scriptEditorList);
        }
    }
}