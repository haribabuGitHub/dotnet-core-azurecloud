// <copyright file="ListOption.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Xml.Serialization;

    /// <summary>
    /// ListOption class.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class ListOption
    {

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
        public string Text { get; set; }
    }
}