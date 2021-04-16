// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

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

}
