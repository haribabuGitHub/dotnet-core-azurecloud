using System.Collections.Generic;

namespace DataAnalytics.Application.Models
{
    public class ExtractToolOptionSetCollection
    {
        public ExtractToolOptionSetCollection()
        {
            OptionSetArray = new List<ExtractToolsOptionset>();
        }
        /// <summary>
        /// OptionSetArray
        /// </summary>
        public List<ExtractToolsOptionset> OptionSetArray { get; set; }
    }
}
