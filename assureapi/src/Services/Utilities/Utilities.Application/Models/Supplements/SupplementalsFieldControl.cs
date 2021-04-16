// <copyright file="SupplementalsDataFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Control.
    /// </summary>
    [XmlRoot(ElementName = "control")]
    public class Control
    {
        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }

        /// <summary>
        /// Gets or sets Required.
        /// </summary>
        [XmlAttribute(AttributeName = "required")]
        public string Required { get; set; }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets Label.
        /// </summary>
        [XmlAttribute(AttributeName = "label")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets Controls.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Controls { get; set; }

        /// <summary>
        /// Gets or sets Sectiontitle.
        /// </summary>
        [XmlAttribute(AttributeName = "sectiontitle")]
        public string Sectiontitle { get; set; }

        /// <summary>
        /// Gets or sets Item.
        /// </summary>
        public List<Item> Item { get; set; }

        /// <summary>
        /// Gets or sets Codeid.
        /// </summary>
        [XmlAttribute(AttributeName = "codeid")]
        public string Codeid { get; set; }

        /// <summary>
        /// Gets or sets Codetable.
        /// </summary>
        [XmlAttribute(AttributeName = "codetable")]
        public string Codetable { get; set; }
    }

}
