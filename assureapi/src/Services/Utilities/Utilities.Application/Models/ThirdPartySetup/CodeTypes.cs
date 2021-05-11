using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// CodeTypes.
    /// </summary>
    [XmlRoot(ElementName = "CodeTypes")]
    public class CodeTypes
    {
        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<OptionsMapping> Option { get; set; }
    }
}
