// <copyright file="Option.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.BRSSettings
{
    using System.Xml.Serialization;

    /// <summary>
    /// Option.
    /// </summary>
    [XmlRoot(ElementName = "option")]
    public class Option
    {/// <summary>
     /// Gets or sets .
     /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets .
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
