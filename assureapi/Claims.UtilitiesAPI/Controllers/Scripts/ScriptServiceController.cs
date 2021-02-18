namespace Claims.UtilitiesAPI.Controllers.Scripts
{
    using System;
    using System.Collections.Generic;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Scrip Service Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class ScriptServiceController : ControllerBase
    {
        /// <summary>
        /// scriptServiceHelp.
        /// </summary>
        private readonly IScriptService scriptServiceHelp;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptServiceController"/> class.
        /// ScriptserviceController.
        /// </summary>
        /// <param name="scriptService">scriptService.</param>
        public ScriptServiceController(IScriptService scriptService)
        {
            this.scriptServiceHelp = scriptService ?? throw new ArgumentNullException(nameof(scriptService));
        }

        /// <summary>
        /// Get Script Service List.
        /// </summary>
        /// <returns>ServiceList.</returns>
        [HttpGet]
        [Route("")]
        public IActionResult GetScriptServices()
        {
            List<ScriptServiceModel> scriptServiceModelsList = this.scriptServiceHelp.ScriptServiceList();
            return new OkObjectResult(scriptServiceModelsList);
        }

    }
}