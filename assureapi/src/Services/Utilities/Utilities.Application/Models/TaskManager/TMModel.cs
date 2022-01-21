
namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Xml.Serialization;

    /// <summary>
    /// Gets or sets the user view.
    /// </summary>
    /// <value>
    /// The user view.
    /// </value>
    public class TMModel
    {
        /// <summary>
        /// Gets or sets the Option set XML
        /// </summary>
        public string OptionSetXml { get; set; }

        /// <summary>
        /// Gets or sets the XML Settings to be saved in the RMA
        /// </summary>
        public string XmlSettingsName { get; set; }

        /// <summary>
        /// Gets or sets the option set ID for the current job
        /// </summary>
        public int OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the Task Manager XML
        /// </summary>
        public string TaskManagerXml { get; set; }

        /// <summary>
        /// Gets or sets the option set Name
        /// </summary>
        public string OptionSetName { get; set; }

    }
    public class OptionSetCommonModel
    {
        // public int OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the is DateFormat.
        /// </summary>
        /// <value>
        /// The is DateFormat.
        /// </value>
        [XmlIgnore]
        public string DateFormat { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the is OptionSetName.
        /// </summary>
        /// <value>
        /// The is OptionSetName.
        /// </value>
        [XmlIgnore]
        public string OptionSetName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the is tab view.
        /// </summary>
        /// <value>
        /// The is tab view.
        /// </value>
       // public string TaskManagerXml { get; set; }

    }

    [XmlRoot(ElementName = "claimstatus")]
    public class Claimstatus
    {
        [XmlElement(ElementName = "id")]
        public int Id { get; set; }

        [XmlElement(ElementName = "shortCode")]
        public string ShortCode { get; set; }

        [XmlElement(ElementName = "desc")]
        public string Desc { get; set; }

        [XmlAttribute(AttributeName = "json")]
        public string Json { get; set; }

        [XmlAttribute(AttributeName = "Array")]
        public bool Array { get; set; }

        [XmlText]
        public string Text { get; set; }
    }
}
