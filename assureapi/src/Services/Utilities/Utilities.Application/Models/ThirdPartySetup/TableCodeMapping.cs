using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TableCodeMapping.
    /// </summary>
    [XmlRoot(ElementName = "TableCodeMapping")]
    public class TableCodeMapping
    {
        /// <summary>
        /// Gets or sets SystemName.
        /// </summary>
        [XmlElement(ElementName = "SystemName")]
        public SystemName SystemName { get; set; }
    }
}
