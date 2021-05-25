using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// ProcessType.
    /// </summary>
    [XmlRoot(ElementName = "ProcessType")]
    public class ProcessType
    {
        /// <summary>
        /// Gets or sets ProcessRowID.
        /// </summary>
        [XmlAttribute(AttributeName = "ProcessRowID")]
        public string ProcessRowID { get; set; }

        /// <summary>
        /// Gets or sets ProcessName.
        /// </summary>
        [XmlAttribute(AttributeName = "ProcessName")]
        public string ProcessName { get; set; }
    }
}
