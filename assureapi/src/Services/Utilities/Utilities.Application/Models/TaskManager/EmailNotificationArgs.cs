// <copyright company="DXC" file="EmailNotificationArgs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "EmailNotificationArgs")]
    public class EmailNotificationArgs
    {
        [XmlElement(ElementName = "arg")]
        public List<Arg> Arg { get; set; }
    }
}
