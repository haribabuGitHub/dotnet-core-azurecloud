// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "CustomParameter")]
    public class CustomParameter
    {

        [XmlElement(ElementName = "Task")]
        public Task Task { get; set; }
    }
}
