using System;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
    [XmlRoot(ElementName = "PolicyInterface")]
   public class PolicyInterface
    {
        /// <summary>
        /// Gets or sets FunctionToCall.
        /// </summary>
        [XmlElement(ElementName = "FunctionToCall")]
        public String FunctionToCall { get; set; }

        /// <summary>
        /// Gets or sets PolicySys.
        /// </summary>
        [XmlElement(ElementName = "PolicySys")]
        public AddDsnDetailModel PolicySys { get; set; }
    }
}
