using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TPACodeMappings.
    /// </summary>
    [XmlRoot(ElementName = "TPACodeMapping")]
    public class TPACodeMappings
    {
        /// <summary>
        /// Gets or sets CodeTypes.
        /// </summary>
        [XmlElement(ElementName = "CodeTypes")]
        public CodeTypes CodeTypes { get; set; }
    }
}
