using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// Document.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class Document
    {
        /// <summary>
        /// Gets or sets TPACodeMapping.
        /// </summary>
        [XmlElement(ElementName = "TPACodeMapping")]
        public TPACodeMapping TPACodeMapping { get; set; }
    }
}
