using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TpaInterfaces.
    /// </summary>
    [XmlRoot(ElementName = "Message")]
    public class TpaInterfaces
    {
        /// <summary>
        /// Gets or sets Call.
        /// </summary>
        [XmlElement(ElementName = "Call")]
        public Call Call { get; set; }

        /// <summary>
        /// Gets or sets Document.
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public DocumentTPACodeMapping Document { get; set; }

        /// <summary>
        /// Gets or sets AvailableProcessList.
        /// </summary>
        [XmlElement(ElementName = "AvailableProcessList")]
        public AvailableProcessList AvailableProcessList { get; set; }
    }
}
