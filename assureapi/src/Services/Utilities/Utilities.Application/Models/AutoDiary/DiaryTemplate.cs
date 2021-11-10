// <copyright file="DiaryTemplate.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The DiaryTemplate Class.
    /// </summary>
    [XmlRoot(ElementName = "DiaryTemplate")]
    public class DiaryTemplate
    {
        /// <summary>
        /// Gets or  sets Level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }

        /// <summary>
        /// Gets or sets Selected Name.
        /// </summary>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets Selectedid.
        /// </summary>
        [XmlAttribute(AttributeName = "selectedid")]
        public int Selectedid { get; set; }
    }



}
