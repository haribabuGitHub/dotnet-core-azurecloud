using Claims.Models;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "listrow")]
    public class BrsModifierValueListRow : ViewModel
    {
        [XmlElement(ElementName = "ModifierCode")]
        public string ModifierCode { get; set; }

        [XmlElement(ElementName = "StartCPT")]
        public string StartCPT { get; set; }

        [XmlElement(ElementName = "EndCPT")]
        public string EndCPT { get; set; }

        [XmlElement(ElementName = "ModValue")]
        public string ModValue { get; set; }

        [XmlElement(ElementName = "MaxRLV")]
        public string MaxRLV { get; set; }

        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

        public string TableId { get; set; }
        public Codes Modifier { get; set; }

    }
}
