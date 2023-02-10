// <copyright file="Form.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "form")]
    public class Form
    {
        public Form()
        {
            this.Group = new Group();
            this.Name = string.Empty;
            this.Title = string.Empty;
        }

        [XmlElement(ElementName = "group")]
        public Group Group { get; set; }

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        [XmlAttribute(AttributeName = "isCustomExtractJob")]
        public bool IsCustomExtractJob { get; set; }
        
    }
}
