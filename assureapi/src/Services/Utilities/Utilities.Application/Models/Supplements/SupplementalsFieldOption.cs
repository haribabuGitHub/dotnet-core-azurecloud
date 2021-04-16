// <copyright file="SupplementalsFieldOption.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Option.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class Option
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets Fieldname.
        /// </summary>
        [XmlAttribute(AttributeName = "fieldname")]
        public string Fieldname { get; set; }

        /// <summary>
        /// Gets or sets label.
        /// </summary>
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }
    }

}
