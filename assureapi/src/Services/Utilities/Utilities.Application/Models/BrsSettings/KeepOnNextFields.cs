using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.BRSSettings
{
    [XmlRoot(ElementName = "KeepOnNextFields")]
    public class KeepOnNextFields
    {
        [XmlElement(ElementName = "option")]
        public List<Option> Options { get; set; }
    }
}
