using System.Collections.Generic;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// DASupplementalInfo Class.
    /// </summary>
    public class DASupplementalInfo
    {
        /// <summary>
        /// Gets or sets the Supplemental Category ID
        /// </summary>
        public int SuppCatId { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental Table
        /// </summary>
        public string SuppCategoryTableName { get; set; }

        /// <summary>
        /// Gets or sets the supplemental Map view
        /// </summary>
        public List<DASupplementalTables> SuppMapView { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental View Fields
        /// </summary>
        public List<DASupplementalFields> SuppViewFields { get; set; }

        /// <summary>
        /// Gets or sets the supplemental Mapping
        /// </summary>

        public List<ImportTools.Models.MappingConfigField> SuppMapping { get; set; }

    }

}
