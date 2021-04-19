// <copyright file="Document.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CodeRelationship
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
        [XmlElement(ElementName = "CodeRelationships")]
        public CodeRelationshipsXMl CodeRelationships { get; set; }
    }
}
