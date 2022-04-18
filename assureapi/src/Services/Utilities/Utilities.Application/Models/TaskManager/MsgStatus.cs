// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "MsgStatus")]
    public class MsgStatus
    {

        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }    
}
