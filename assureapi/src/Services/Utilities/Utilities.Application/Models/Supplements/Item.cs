// <copyright file="SupplementalsDataFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Item.
    /// </summary>
    [XmlRoot(ElementName = "Item")]
    public class Item
    {
        /// <summary>
        /// Gets or Sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets label.
        /// </summary>
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }
        /// <summary>
        /// Gets or Sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
