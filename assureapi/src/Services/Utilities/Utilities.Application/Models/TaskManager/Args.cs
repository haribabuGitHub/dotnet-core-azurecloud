// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Args")]
    public class Args
    {
        [XmlElement(ElementName = "arg")]
        public List<Arg> Arg { get; set; }
    }
}
