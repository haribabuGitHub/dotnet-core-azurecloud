// <copyright file="Claimstatus.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "claimstatus")]
    public class Claimstatus
    {
        [XmlElement(ElementName = "id")]
        public int Id { get; set; }

        [XmlElement(ElementName = "shortCode")]
        public string ShortCode { get; set; }

        [XmlElement(ElementName = "desc")]
        public string Desc { get; set; }

        [XmlAttribute(AttributeName = "json")]
        public string Json { get; set; }

        [XmlAttribute(AttributeName = "Array")]
        public bool Array { get; set; }

        [XmlText]
        public string Text { get; set; }
    }
}
