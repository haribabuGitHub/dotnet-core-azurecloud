namespace Utilities.Application.Models.Scripts
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Script Template List.
    /// </summary>
    public class ScriptTemplateList
    {
        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets the Options.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        [JsonProperty("_options")]
        public Utilities.Application.Models.Options Options { get; set; } = new Utilities.Application.Models.Options();

        /// <summary>
        /// Gets or sets error Message.
        /// </summary>
        public List<ApiMessage> Errors { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public ScriptTemplateEditorList Embedded { get; set; }
    }
}
