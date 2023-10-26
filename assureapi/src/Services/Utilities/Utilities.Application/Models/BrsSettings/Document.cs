// <copyright file="Document.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.BRSSettings
{
    using System.Xml.Serialization;

    /// <summary>
    /// Document.
    /// </summary>
    [XmlRoot(ElementName = "Document")]
    public class Document
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "Settings")]
        public Settings Settings { get; set; }
    }
}
