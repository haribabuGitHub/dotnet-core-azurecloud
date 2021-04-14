namespace Claims.UtilitiesAPI.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Editor List.
    /// </summary>
    public class ScriptEditorList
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
        public Claims.UtilitiesAPI.Models.Options Options { get; set; } = new Claims.UtilitiesAPI.Models.Options();

        /// <summary>
        /// Gets or sets error Message.
        /// </summary>
        public List<APIMessage> Errors { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public EditorList Embedded { get; set; }
    }
}
