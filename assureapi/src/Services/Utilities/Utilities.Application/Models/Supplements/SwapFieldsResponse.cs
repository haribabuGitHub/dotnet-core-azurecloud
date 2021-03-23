// <copyright file="SwapFieldsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// ControlSwapFields.
    /// </summary>
    [XmlRoot(ElementName = "control")]
    public class ControlSwapFields
    {
        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        ///  Gets or sets Text.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// GroupSwapFields.
    /// </summary>
    [XmlRoot(ElementName = "group")]
    public class GroupSwapFields
    {
        /// <summary>
        ///  Gets or sets Control.
        /// </summary>
        [XmlElement(ElementName = "control")]
        public List<ControlSwapFields> Control { get; set; }

        /// <summary>
        ///  Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }
    }

    /// <summary>
    /// SwapFieldsResponse.
    /// </summary>
    [XmlRoot(ElementName = "form")]
    public class SwapFieldsResponse
    {
        /// <summary>
        ///  Gets or sets Group.
        /// </summary>
        [XmlElement(ElementName = "group")]
        public GroupSwapFields Group { get; set; }

        /// <summary>
        ///  Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }
    }
}
