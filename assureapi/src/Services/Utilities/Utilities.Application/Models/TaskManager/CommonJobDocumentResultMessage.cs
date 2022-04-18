// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ResultMessage")]
    public class CommonJobDocumentResultMessage
    {
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        [XmlElement(ElementName = "Document")]
        public CommonJobDocument Document { get; set; }
    }
}
