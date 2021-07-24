// <copyright file="Rowtext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Rowtext class.
    /// </summary>
    [XmlRoot(ElementName = "rowtext")]
    public class Rowtext
    {
        /// <summary>
        /// Gets or sets title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }
    }
}
