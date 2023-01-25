// <copyright file="NodeState.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "State")]
    public class TreeNodeState
    {
        [XmlAttribute(AttributeName = "Opened")]
        public bool Opened { get; set; }
        [XmlAttribute(AttributeName = "Disabled")]
        public bool Disabled { get; set; }
        [XmlAttribute(AttributeName = "Selected")]
        public bool Selected { get; set; }
        [XmlAttribute(AttributeName = "Checked")]
        public bool Checked { get; set; }
    }
}
