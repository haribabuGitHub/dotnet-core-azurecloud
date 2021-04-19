// <copyright file="CodeRelationshipsXMl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CodeRelationship
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// CodeRelationshipsXMl.
    /// </summary>
    [XmlRoot(ElementName = "CodeRelationships")]
    public class CodeRelationshipsXMl
    {
        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }
}
