using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    ///  Contains the Extract Tools Optionset
    /// </summary>
    public class ExtractToolsOptionset
    {
        /// <summary>
        /// ExtractToolsOptionset 
        /// </summary>
        public ExtractToolsOptionset()
        {
            filterCriteria = new List<FilterCriteria>();
        }

        /// <summary>
        /// FilterCriteria
        /// </summary>
        public List<FilterCriteria> filterCriteria { get; set; }
    }

    /// <summary>
    /// OptionsetDisplayField
    /// </summary>
    public class OptionsetDisplayField
    {
        /// <summary>
        /// Gets or sets the FieldLink
        /// </summary>
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets the FieldDescription
        /// </summary>
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the visible
        /// </summary>
        public bool Visible { get; set; }
    }

    /// <summary>
    /// Gets or sets the AdditionalSettings class
    /// </summary>
    public class AdditionalSettings
    {
        /// <summary>
        /// Gets or sets the Key
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// Gets or sets the Value
        /// </summary>
        public object Value { get; set; }
    }
}
