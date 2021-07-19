// <copyright file="IDS.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.MaintenanceMode
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Ids Class
    /// </summary>
    [XmlRoot(ElementName = "IDS")]
    public class Ids
    {
        /// <summary>
        /// Get or set Name.
        /// </summary>
        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }

        /// <summary>
        /// Get or set Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
