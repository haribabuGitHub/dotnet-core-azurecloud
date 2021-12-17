using System.Collections.Generic;
using DataAnalytics.API.DataAnalytics.Application.Models;

namespace DataAnalytics.Application.Models
{
    /// <summary>
    /// This is a Class.
    /// </summary>
    public class ExtractToolsOptionset
    {
        /// <summary>
        /// Gets or sets the OptionsetField Module Name
        /// </summary>
        public List<OptionsetField> SearchFields { get; set; }

        /// <summary>
        /// Gets or sets the OptionsetField Module Name
        /// </summary>
        public List<OptionsetDisplayField> DisplayFields { get; set; }

        /// <summary>
        /// Gets or sets the AdditionalSettings List
        /// </summary>
        public List<AdditionalSettings> AdditionalSettings { get; set; }
    }
}
