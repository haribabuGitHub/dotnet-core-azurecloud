using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TPACodeMappingList.
    /// </summary>
    [XmlRoot(ElementName = "TPACodeMapping")]
    public class TPACodeMappingList
    {
        /// <summary>
        /// Gets or sets RMCodeTypes.
        /// </summary>
        [XmlElement(ElementName = "RMCodeTypes")]
        public RMCodeTypes RMCodeTypes { get; set; }
    }
}
