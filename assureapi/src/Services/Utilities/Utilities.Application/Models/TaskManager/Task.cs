// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Task")]
    public class Task
    {
        [XmlElement(ElementName = "Args")]
        public Args Args { get; set; }

        [XmlElement(ElementName = "EmailNotificationArgs")]
        public EmailNotificationArgs EmailNotificationArgs { get; set; }

        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }

        public string Text { get; set; }
    }
}
