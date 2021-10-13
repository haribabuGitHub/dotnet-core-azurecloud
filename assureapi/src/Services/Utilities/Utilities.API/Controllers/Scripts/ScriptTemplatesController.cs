// <copyright file="ScriptTemplatesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers.Scripts
{
    using System;
    using Claims.Core;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application;
    using Utilities.Application.Models.Scripts;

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
        /// Initializes a new instance of the <see cref="ScriptTemplatesController"/> class.
        /// ScriptTemplatesController.
        /// </summary>
        /// <param name="scriptTempalte">scriptTempalte.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public ScriptTemplatesController(IScriptTemplate scriptTempalte, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.scriptTemplate = scriptTempalte ?? throw new ArgumentNullException(nameof(scriptTempalte));
        }

        /// <summary>
        /// Script Template View.
        /// </summary>
        /// <returns>Script Template.</returns>
        [Route("", Name = "scripteditor_template_view")]
        [HttpGet]
        public IActionResult GetScriptTemplates()
        {
            ScriptTemplateList scriptTemplateList = this.scriptTemplate.GetScriptTemplates(this.UserLogin);
            return new OkObjectResult(scriptTemplateList);
        }
    }
}