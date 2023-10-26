using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.BRSSettings
{
    [XmlRoot(ElementName = "CandidateFields")]

    public class CandidateFields
    {

        [XmlElement(ElementName = "option")]
        public List<Option> Options { get; set; }
    }
}
