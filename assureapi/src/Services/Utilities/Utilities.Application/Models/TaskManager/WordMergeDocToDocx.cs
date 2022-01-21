using System.Xml.Serialization;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Gets the WordMerge_DocToDocx Model
    /// </summary>
    public class WordMergeDocToDocx : OptionSetCommonModel
    {
        /// <summary>
        /// TaskManager.
        /// </summary>
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets the Before Date
        /// </summary>
        public string TimeDurationORNumberOfRecords { get; set; }

        /// <summary>
        /// Gets or sets the After Date
        /// </summary>
        public string TimeDuration { get; set; }

        /// <summary>
        /// Gets or sets the Blank Dates Flag
        /// </summary>
        public string NoOfRecords { get; set; }

        /// <summary>
        /// Gets or sets the Blank Dates Flag
        /// </summary>
        public int IsPathShared { get; set; }

        /// <summary>
        /// Gets or sets the Blank Dates Flag
        /// </summary>
        public string PathShared { get; set; }

        /// <summary>
        /// Gets or sets the is ParmName.
        /// </summary>
        /// <value>
        /// The is ParmName.
        /// </value>

        public string ParmName { get; set; }

    }
}
