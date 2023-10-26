using System.Collections.Generic;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "BRSModifierValuesList")]
    public class BrsModifierValuesList : ViewModel
    {
        public BrsModifierValuesList()
        {
            BrsModifierListRow = new List<BrsModifierValueListRow>();
        }

        [XmlElement(ElementName = "listrow")]
        public List<BrsModifierValueListRow> BrsModifierListRow { get;set;}
       
    }
}
