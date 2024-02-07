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

    public class DAModuleWiseSupplementals
    {
        /// <summary>
        /// Gets or Sets ModuleId.
        /// </summary>
        public int ModuleId { get; set; }

        /// <summary>
        /// Gets or Sets ModuleName.
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or Sets DASupplementals.
        /// </summary>
        public DASupplementals DASupplementals { get; set; }
    }
}
