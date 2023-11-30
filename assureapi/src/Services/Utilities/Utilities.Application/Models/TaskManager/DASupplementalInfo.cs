using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Application.Models.Supplements;

namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementalInfo
    {
        /// <summary>
        /// Gets or sets the Supplemental Table
        /// </summary>
        public string SuppTable { get; set; }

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
        public List<DASupplementalMapping> SuppMapping { get; set; }

        /// <summary>
        /// Gets or sets SuppTypeList.
        /// </summary>
        public List<SubTaskType> SuppTypeList { get; set; } = new List<SubTaskType>();
    }
}
