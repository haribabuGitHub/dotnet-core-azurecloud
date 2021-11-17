// <copyright file="SuppField.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The SuppField Class.
    /// </summary>
    [XmlRoot(ElementName = "SuppField")]
    public class SuppField
    {
        /// <summary>
        /// Gets or sets level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }

        /// <summary>
        /// Gets or stes Selectedname.
        /// </summary>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets SelectedId.
        /// </summary>
        [XmlAttribute(AttributeName = "selectedid")]
        public string Selectedid { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }



}
