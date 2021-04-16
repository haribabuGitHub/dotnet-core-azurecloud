// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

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

}
