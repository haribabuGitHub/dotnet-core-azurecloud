using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.BRSSettings
{
    [XmlRoot(ElementName = "DupSplitsCriteria")]
    public class DupSplitsCriteria
    {
        [XmlElement(ElementName = "option")]
        public List<Option> Options { get; set; }
    }
}
