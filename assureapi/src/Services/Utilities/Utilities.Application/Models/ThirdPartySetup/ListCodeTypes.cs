using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{

    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// ListCodeTypes.
    /// </summary>
    [XmlRoot(ElementName = "CodeTypes")]
    public class ListCodeTypes
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Options> Option { get; set; }
    }
}
