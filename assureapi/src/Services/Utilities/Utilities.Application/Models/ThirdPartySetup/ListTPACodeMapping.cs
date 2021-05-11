using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// ListTPACodeMapping.
    /// </summary>
    [XmlRoot(ElementName = "TPACodeMapping")]
    public class ListTPACodeMapping
    {
        /// <summary>
        /// Gets or sets CodeTypes.
        /// </summary>
        [XmlElement(ElementName = "CodeTypes")]
        public ListCodeTypes CodeTypes { get; set; }
    }
}
