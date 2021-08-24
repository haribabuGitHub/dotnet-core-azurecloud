// <copyright file="AutoFroiList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoFroiAccord
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    ///   AutoFroiList.
    /// </summary>
    [XmlRoot(ElementName = "control")]
    public class AutoFroiList
    {

        /// <summary>Gets or sets the option.</summary>
        /// <value>The option.</value>
        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }

        /// <summary>Gets or sets the name.</summary>
        /// <value>The name.</value>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>Gets or sets the type.</summary>
        /// <value>The type.</value>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>Gets or sets the title.</summary>
        /// <value>The title.</value>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>Gets or sets the text.</summary>
        /// <value>The text.</value>
        [XmlText]
        public string Text { get; set; }
    }
}