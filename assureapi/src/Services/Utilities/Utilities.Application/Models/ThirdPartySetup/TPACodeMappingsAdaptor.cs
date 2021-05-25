using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TPACodeMappingAdaptor.
    /// </summary>
    [XmlRoot(ElementName = "TPACodeMappingAdaptor")]
    public class TPACodeMappingsAdaptor
    {
        /// <summary>
        /// Gets or sets AddCode.
        /// </summary>
        [XmlElement(ElementName = "AddCode")]
        public string AddCode { get; set; }
    }
}
