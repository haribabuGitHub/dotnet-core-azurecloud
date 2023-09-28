using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "BRSFeeTableList")]
    public class FeeScheduleList
    {
        [XmlElement(ElementName = "listrow")]
        public  List<FeeScheduleTable> feeScheduleList { get; set; }
    }
}
