// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Document")]
    public class CommonJobDocument
    {

        [XmlElement(ElementName = "Details")]
        public CommonJobDetailsModel Details { get; set; }
    }
}
