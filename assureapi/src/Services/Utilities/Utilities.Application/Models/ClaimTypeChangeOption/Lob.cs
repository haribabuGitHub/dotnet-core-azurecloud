// <copyright file="Lob.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimTypeChange
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Lob")]
    public class Lob
    {

        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        [XmlText]
        public string Text { get; set; }

        [XmlAttribute(AttributeName = "codeid")]
        public int Codeid { get; set; }
    }
}