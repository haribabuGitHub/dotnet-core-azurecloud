using Claims.Models;
using Claims.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Application.Models.Supplements;
using ImportTools.Models;

namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementalInfo
    {
        /// <summary>
        /// Gets or sets the Supplemental Table
        /// </summary>
        public int SuppCatId { get; set; }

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
        //public List<DASupplementalMapping> SuppMapping { get; set; }

        public List<ImportTools.Models.MappingConfigField> SuppMapping { get; set; }

    }

    public class DASuppCategory
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public int SuppCateId { get; set; }
    }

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

    public class DASupplementalsInfoRequest
    {
        /// <summary>
        /// Gets or Sets the Config Id.
        /// </summary>
        public int ConfigId { get; set; }        

        /// <summary>
        /// Gets or Sets the TaskTypeId.
        /// </summary>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or Sets the SubTaskId.
        /// </summary>
        public int SubTaskId { get; set; }

        /// <summary>
        /// Gets or Sets the TaskTypeText.
        /// </summary>
        public string TaskTypeText { get; set; }

        /// <summary>
        /// Gets or Sets the ImportType.
        /// </summary>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or Sets the FileFormat.
        /// </summary>
        public string FileFormat { get; set; }

        /// <summary>
        /// Gets or Sets the UserLogin
        /// </summary>
        public UserLogin UserLogin { get; set; }
    }
}
