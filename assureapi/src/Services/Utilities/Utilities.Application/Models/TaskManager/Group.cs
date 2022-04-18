// <copyright file="Group.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "group")]
    public class Group
    {
        public Group()
        {
            this.Displaycolumn = new Displaycolumn();
        }

        [XmlElement(ElementName = "displaycolumn")]
        public Displaycolumn Displaycolumn { get; set; }

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }
    }
}
