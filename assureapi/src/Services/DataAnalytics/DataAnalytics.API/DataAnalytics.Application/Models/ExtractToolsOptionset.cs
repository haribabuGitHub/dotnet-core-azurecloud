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
        /// Identifier
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// FilterCriteria
        /// </summary>
        public List<FilterCriteria> FilterCriteria { get; set; }
    }
}
