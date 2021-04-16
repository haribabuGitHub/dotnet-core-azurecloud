namespace Utilities.Application.Models.Scripts
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Template.
    /// </summary>
    public class ScriptTemplate
    {
        /// <summary>
        /// Gets or sets Template Id.
        /// </summary>
        public int TemplateId { get; set; }

        /// <summary>
        /// Gets or sets Template Name.
        /// </summary>
        public string TemplateName { get; set; }

        /// <summary>
        /// Gets or sets Template Description.
        /// </summary>
        public string TemplateDescription { get; set; }

        /// <summary>
        /// Gets or sets Template.
        /// </summary>
        public string Template { get; set; }

        /// <summary>
        /// Gets or sets Script Type.
        /// </summary>
        public int ScriptType { get; set; }

        /// <summary>
        /// Gets or sets Script Title.
        /// </summary>
        public string ScriptTitle { get; set; }

        /// <summary>
        /// Gets or sets Form Name.
        /// </summary>
        public string FormName { get; set; }

        /// <summary>
        /// Icon Name.
        /// </summary>
        public string IconName { get; set; }
    }
}
