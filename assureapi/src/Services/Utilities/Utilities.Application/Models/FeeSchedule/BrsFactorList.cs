using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "BRSFactorsList")]
    public class BrsFactorList :ViewModel
    {
        public BrsFactorList()
        {
            FactorList = new List<BrsFactor>();
        }

        [XmlElement(ElementName = "listrow")]
        public List<BrsFactor> FactorList { get; set; }
    }
}
