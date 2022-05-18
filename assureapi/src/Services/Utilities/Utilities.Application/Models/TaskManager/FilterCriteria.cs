using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// 
    /// </summary>
    public class FilterCriteria
    {
        /// <summary>
        /// FilterCriteria Class Constructor
        /// </summary>
        public FilterCriteria()
        {
            SearchFields = new List<OptionsetField>();
            DisplayFields = new List<OptionsetDisplayField>();
            AdditionalSettings = new List<AdditionalSettings>();
        }

        /// <summary>
        /// Gets or sets the OptionsetField Model class
        /// </summary>
        public List<OptionsetField> SearchFields { get; set; }

        /// <summary>
        /// Gets or sets the DisplayFields Model class
        /// </summary>
        public List<OptionsetDisplayField> DisplayFields { get; set; }

        /// <summary>
        /// Gets or sets the AdditionalSettings List
        /// </summary>
        public List<AdditionalSettings> AdditionalSettings { get; set; }
    }
}
