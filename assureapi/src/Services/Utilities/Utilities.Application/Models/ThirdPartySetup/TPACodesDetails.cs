using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// OptionsMapping.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class OptionsMapping
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
