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
        /// Gets or set Type.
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
    }

    /// <summary>
    /// Displaycolumn.
    /// </summary>
    [XmlRoot(ElementName = "displaycolumn")]
    public class Displaycolumn
    {
        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }
    }

    /// <summary>
    /// Group.
    /// </summary>
    [XmlRoot(ElementName = "group")]
    public class Group
    {
        /// <summary>
        /// Gets or sets Displaycolumn.
        /// </summary>
        [XmlElement(ElementName = "displaycolumn")]
        public List<Displaycolumn> Displaycolumn { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Selected.
        /// </summary>
        [XmlAttribute(AttributeName = "selected")]
        public string Selected { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }
    }

    /// <summary>
    /// Internal.
    /// </summary>
    [XmlRoot(ElementName = "internal")]
    public class Internal
    {
        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// SupplementalsDataFieldsResponse.
    /// </summary>
    [XmlRoot(ElementName = "form")]
    public class SupplementalsDataFieldsResponse
    {
        /// <summary>
        /// Gets or sets Group.
        /// </summary>
        [XmlElement(ElementName = "group")]
        public Group Group { get; set; }

        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<Control> Control { get; set; }

        /// <summary>
        /// Gets or sets Internal.
        /// </summary>
        [XmlElement(ElementName = "internal")]
        public List<Internal> Internal { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Supp.
        /// </summary>
        [XmlAttribute(AttributeName = "supp")]
        public string Supp { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlAttribute(AttributeName = "title")]
        public string Title { get; set; }
    }
}
