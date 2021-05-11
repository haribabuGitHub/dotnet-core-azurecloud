using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// AvailableProcessList.
    /// </summary>
    [XmlRoot(ElementName = "AvailableProcessList")]
    public class AvailableProcessList
    {
        /// <summary>
        /// Gets or sets ProcessType.
        /// </summary>
        [XmlElement(ElementName = "ProcessType")]
        public List<ProcessType> ProcessType { get; set; }
    }
}
