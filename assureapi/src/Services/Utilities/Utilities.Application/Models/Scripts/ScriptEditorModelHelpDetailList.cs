namespace Utilities.Application.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Editor Model Help Detail List.
    /// </summary>
    public class ScriptEditorModelHelpDetailList
    {
        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public EditorModelHelpDetailList Embedded { get; set; }
    }
}