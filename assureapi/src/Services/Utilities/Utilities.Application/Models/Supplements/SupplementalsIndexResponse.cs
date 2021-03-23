// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// ControlSuppIndex.
    /// </summary>
    [XmlRoot(ElementName = "control")]
    public class ControlSuppIndex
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
        public List<OptionSuppIndex> Option { get; set; }
    }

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
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// DisplaycolumnSuppIndex.
    /// </summary>
    [XmlRoot(ElementName = "displaycolumn")]
    public class DisplaycolumnSuppIndex
    {
        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<ControlSuppIndex> Control { get; set; }
    }

    /// <summary>
    /// GroupSuppIndex.
    /// </summary>
    [XmlRoot(ElementName = "group")]
    public class GroupSuppIndex
    {
        /// <summary>
        /// Gets or sets Displaycolumn.
        /// </summary>
        [XmlElement(ElementName = "displaycolumn")]
        public DisplaycolumnSuppIndex Displaycolumn { get; set; }
    }

    /// <summary>
    /// SupplementalsIndexResponse.
    /// </summary>
    [XmlRoot(ElementName = "form")]
    public class SupplementalsIndexResponse
    {
        /// <summary>
        /// Gets or sets Group.
        /// </summary>
        [XmlElement(ElementName = "group")]
        public GroupSuppIndex Group { get; set; }
    }

    /// <summary>
    /// ControlSuppIndexResponse.
    /// </summary>
    public class ControlSuppIndexResponse
    {
        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets Option.
        /// </summary>
        public SuppIndex Option { get; set; }
    }

    /// <summary>
    /// OptionSuppIndexResponse.
    /// </summary>
    public class OptionSuppIndexResponse
    {
        public string Value { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// DisplaycolumnSuppIndexResponse.
    /// </summary>
    public class DisplaycolumnSuppIndexResponse
    {
        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        public List<ControlSuppIndexResponse> Control { get; set; }
    }

    /// <summary>
    /// SupplementalsIndexResponseData.
    /// </summary>
    public class SupplementalsIndexResponseData
    {
        /// <summary>
        /// Gets or sets Group.
        /// </summary>
        public GroupSuppIndex Group { get; set; }
    }

    /// <summary>
    /// SuppIndexes.
    /// </summary>
    public class SuppIndex
    {
        /// <summary>
        /// Gets or sets SuppIndexes.
        /// </summary>
        public List<OptionSuppIndexResponse> SuppIndexes { get; set; }
    }
}
