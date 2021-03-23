// <copyright file="Label.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CodeRelationship
{
    using System.Xml.Serialization;

    /// <summary>
    /// Label.
    /// </summary>
    [XmlRoot(ElementName = "label")]
    public class Label
    {
        /// <summary>
        /// Gets or sets value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
