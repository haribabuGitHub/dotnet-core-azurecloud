

using System.Xml.Serialization;

namespace Utilities.Application.Models.HolidaySetup
{
    /// <summary>
    /// Listhead class.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
    public class Listhead
    {
        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        [XmlElement(ElementName = "Date")]
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the trans type code.
        /// </summary>
        /// <value>
        /// The trans type code.
        /// </value>
        [XmlElement(ElementName = "Desc")]
        public string Desc { get; set; }

        /// <summary>
        /// Gets or sets the check stub text.
        /// </summary>
        /// <value>
        /// The check stub text.
        /// </value>
        [XmlElement(ElementName = "OrgId")]
        public string OrgId { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

    }
}