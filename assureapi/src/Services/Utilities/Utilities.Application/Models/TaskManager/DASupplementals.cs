using System.Collections.Generic;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// DASupplementals Class.
    /// </summary>
    public class DASupplementals
    {
        /// <summary>
        /// Gets or sets Supp Category List.
        /// </summary>
        public List<DASuppCategory> SuppCategoryList { get; set; } = new List<DASuppCategory>();

        /// <summary>
        /// Gets or Sets SupplementalsInfo List.
        /// </summary>
        public List<DASupplementalInfo> SupplementalsInfo { get; set; }
    }

    
}
