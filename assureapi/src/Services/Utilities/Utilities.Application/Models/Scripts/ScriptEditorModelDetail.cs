namespace Utilities.Application.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Editor Model Detail.
    /// </summary>
    public class ScriptEditorModelDetail: ScriptEditorModel
    {
        /// <summary>
        /// Gets or sets description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets syntax.
        /// </summary>
        public string Syntax { get; set; }
    }
}