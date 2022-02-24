using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAnalytics.Application.Models;

namespace DataAnalytics.API.DataAnalytics.Application.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class FilterCriteria
    {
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
