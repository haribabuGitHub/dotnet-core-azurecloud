using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "BRSCPTCodesListingList")]
    public class BasicCptCodeList : ViewModel
    {
        public BasicCptCodeList()
        {
            BrsBasicCptCodeList = new List<BasicCptCode>();
        }

        [XmlElement(ElementName = "listrow")]
        public List<BasicCptCode> BrsBasicCptCodeList { get; set; }
    }
}
