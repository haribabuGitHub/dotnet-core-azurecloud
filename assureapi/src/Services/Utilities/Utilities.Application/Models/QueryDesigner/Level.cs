// <copyright file="Level.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Level Class.
    /// </summary>
    [XmlRoot(ElementName = "level")]
    public class Level
    {
        /// <summary>
        /// Gets or sets sysname.
        /// </summary>
        [XmlAttribute(AttributeName = "sysname")]
        public string Sysname { get; set; }

        /// <summary>
        /// Gets or sets Selected Level.
        /// </summary>
        [XmlAttribute(AttributeName = "selected")]
        public int Selected { get; set; }

        /// <summary>
        /// Gets or sets Level Label.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets Level Value.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Value { get; set; }
    }
}
