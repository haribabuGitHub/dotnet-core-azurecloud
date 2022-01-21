
using System.Xml.Serialization;

namespace Utilities.Application.Models.TaskManager
{
    public class DateValidation : OptionSetCommonModel
    {
        /// <summary>
        /// TaskManager.
        /// </summary>
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets the Before Date
        /// </summary>
        public string BeforeDate { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the After Date
        /// </summary>
        public string AfterDate { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Blank Dates Flag
        /// </summary>
        public bool BlankDates { get; set; }


        /// <summary>
        /// Gets or sets the is ParmName.
        /// </summary>
        /// <value>
        /// The is ParmName.
        /// </value>

        public string ParmName { get; set; } = string.Empty;
    }
}
