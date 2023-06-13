using Claims.ExtractTool.Models;
using Claims.Models;

namespace DataAnalytics.Application.Models
{
    /// <summary>
    /// This is a ExtractToolOptions Class.
    /// </summary>
    public class ExtractToolOptions
    {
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
        /// Gets or sets the DI_OptionSetID Data
        /// </summary>
        public int DIOptionSetId { get; set; }

        /// <summary>
        /// Gets or sets the ExtractToolsOptionset
        /// </summary>
        public ExtractOptionSetCollection optionSet { get; set; }
    }
}
