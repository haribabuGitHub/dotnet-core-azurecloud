using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// Call.
    /// </summary>
    [XmlRoot(ElementName = "Call")]
    public class Call
    {
        /// <summary>
        /// Gets or sets Function.
        /// </summary>
        [XmlElement(ElementName = "Function")]
        public string Function { get; set; }
    }
}
