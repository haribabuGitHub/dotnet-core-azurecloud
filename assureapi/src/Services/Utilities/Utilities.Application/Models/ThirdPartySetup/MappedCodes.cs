using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// MappedCodes.
    /// </summary>
    [XmlRoot(ElementName = "MappedCodes")]
    public class MappedCodes
    {
        /// <summary>
        /// Gets or sets RMCode.
        /// </summary>
        [XmlAttribute(AttributeName = "RMCode")]
        public string RMCode { get; set; }

        /// <summary>
        /// Gets or sets TPASysCode.
        /// </summary>
        [XmlAttribute(AttributeName = "TPASysCode")]
        public string TPASysCode { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlAttribute(AttributeName = "RowId")]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets Key.
        /// </summary>
        [XmlAttribute(AttributeName = "Key")]
        public string Key { get; set; }
    }
}
