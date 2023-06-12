namespace Claims.ExtractTool.Models
{
    /// <summary>
    ///  Contains the Extract Tools Optionset
    /// </summary>
    public class ExtractToolOptions
    { /// <summary>
      /// Gets or sets the Module
      /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the OptionSetID
        /// </summary>
        public int OptionSetID { get; set; }

        /// <summary>
        /// Gets or sets the OptionsetName
        /// </summary>
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets the TaskTypeId
        /// </summary>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or sets the ExtractToolsOptionset
        /// </summary>
        public ExtractOptionset OptionSet { get; set; }
    }
}
