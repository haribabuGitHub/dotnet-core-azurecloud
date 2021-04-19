// <copyright file="SwapFieldsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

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
