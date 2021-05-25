using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// RMCodeTypes.
    /// </summary>
    [XmlRoot(ElementName = "RMCodeTypes")]
    public class RMCodeTypes
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Options> Option { get; set; }
    }
}
