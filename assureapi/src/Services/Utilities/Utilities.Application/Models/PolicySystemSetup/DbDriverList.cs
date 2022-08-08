using System.Xml.Serialization;

namespace Utilities.Application.Models.PolicySystemSetup
{
    [XmlRoot(ElementName = "displaycolumn")]
    public class DbDriverList
    {
        [XmlElement(ElementName = "control")]
        public PolicySystemAddDsnList Control { get; set; }
    }
}
