// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// OptionSuppIndex.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class OptionSuppIndex
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Label.
        /// </summary>
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

}
