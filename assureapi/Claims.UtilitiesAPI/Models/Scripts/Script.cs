namespace Claims.UtilitiesAPI.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// Get or sets Script.
    /// </summary>
    public class Script
    {
        /// <summary>
        /// gets or sets Errors.
        /// </summary>
        public List<APIMessage> Errors { get; set; }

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
}
