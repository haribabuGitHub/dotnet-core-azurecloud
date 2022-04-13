// <copyright file="Form.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;
    using System.Collections.Generic;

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
    }



    [XmlRoot(ElementName = "control")]
    public class Control
    {
        public Control()
        {
            this.Name = string.Empty;
            this.Type = string.Empty;
            this.Title = string.Empty;
            this.Ref = string.Empty;
            this.Columnsize = default;
        }

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        [XmlAttribute(AttributeName = "ref")]
        public string Ref { get; set; }

        [XmlAttribute(AttributeName = "columnsize")]
        public int Columnsize { get; set; }
    }

    [XmlRoot(ElementName = "displaycolumn")]
    public class Displaycolumn
    {
        public Displaycolumn()
        {
            this.Control = new List<Control>();
        }
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }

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
