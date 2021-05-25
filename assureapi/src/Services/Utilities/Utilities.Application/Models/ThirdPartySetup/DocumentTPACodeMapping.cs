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
    public class DocumentTPACodeMapping
    {
        /// <summary>
        /// Gets or sets TPACodeMappingAdaptor.
        /// </summary>
        [XmlElement(ElementName = "TPACodeMappingAdaptor")]
        public TPACodeMappingsAdaptor TPACodeMappingAdaptor { get; set; }
    }
}
