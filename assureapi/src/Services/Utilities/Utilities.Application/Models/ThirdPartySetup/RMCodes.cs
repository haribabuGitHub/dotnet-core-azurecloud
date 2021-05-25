using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// RMCodes.
    /// </summary>
    [XmlRoot(ElementName = "RMCodes")]
    public class RMCodes
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Options> Option { get; set; }
    }
}
