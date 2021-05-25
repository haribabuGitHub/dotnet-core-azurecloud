using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// TPACodeMapping.
    /// </summary>
    [XmlRoot(ElementName = "TPACodeMapping")]
    public class TPACodeMapping
    {
        /// <summary>
        /// Gets or sets SelectedCodeType.
        /// </summary>
        [XmlElement(ElementName = "SelectedCodeType")]
        public string SelectedCodeType { get; set; }

        /// <summary>
        /// Gets or sets SelectedRMCodeType.
        /// </summary>
        [XmlElement(ElementName = "SelectedRMCodeType")]
        public string SelectedRMCodeType { get; set; }

        /// <summary>
        /// Gets or sets SelectedTPAType.
        /// </summary>
        [XmlElement(ElementName = "SelectedTPAType")]
        public string SelectedTPAType { get; set; }

        /// <summary>
        /// Gets or sets SelectedProcessType.
        /// </summary>
        [XmlElement(ElementName = "SelectedProcessType")]
        public string SelectedProcessType { get; set; }
    }
}
