using Claims.Models;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "listrow")]
    public class BrsFactor : ViewModel
    {
        [XmlElement(ElementName = "ClinicalCatCode")]
        public string ClinicalCatCode { get; set; }

        [XmlElement(ElementName = "ClinicalCategory")]
        public string ClinicalCategory { get; set; }

        [XmlElement(ElementName = "ConversionFact")]
        public string ConversionFact { get; set; }

        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

        public string TableId { get; set; }

        public string StartCpt { get; set; }

        public string EndCpt { get; set; }

        public Codes ClinicalCat { get; set; }

    }
}
