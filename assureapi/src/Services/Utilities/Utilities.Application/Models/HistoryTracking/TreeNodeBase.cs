// <copyright file="TreeNodeBase.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class TreeNodeBase<T>
    {
        [XmlAttribute(AttributeName = "Id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "Name")]
        public string Text { get; set; }
        [XmlElement(ElementName = "State")]
        public TreeNodeState State { get; set; }
        [XmlElement(ElementName = "Checked")]
        public string Checked { get; set; }
        [XmlElement(ElementName = "Column")]
        public List<T> Children { get; set; }
    }
}
