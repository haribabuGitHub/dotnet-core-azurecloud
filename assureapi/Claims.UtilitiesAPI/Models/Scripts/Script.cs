namespace Claims.UtilitiesAPI.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Get or sets Script.
    /// </summary>
    public class Script : ViewModel
    {
        /// <summary>
        /// Gets or sets Script Id.
        /// </summary>
        public int ScriptId { get; set; }

        /// <summary>
        /// Gets or sets type.
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// Gets or sets name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets scriptText.
        /// </summary>
        public string ScriptText { get; set; }

        /// <summary>
        /// Gets or sets author.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets createdOn.
        /// </summary>
        public string CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets modifiedBy.
        /// </summary>
        public string ModifiedBy { get; set; }

        /// <summary>
        /// Gets or sets modifiedOn.
        /// </summary>
        public string ModifiedOn { get; set; }
    }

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

    /// <summary>
    /// Editor List.
    /// </summary>
    public class EditorList
    {
        /// <summary>
        /// Gets or sets helps.
        /// </summary>
        public List<Script> List { get; set; }
    }
}
