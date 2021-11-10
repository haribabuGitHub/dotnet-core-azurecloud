// <copyright file="AvlFilters.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The Available Filters Class.
    /// </summary>
    [XmlRoot(ElementName = "AvlFilters")]
    public class AvlFilters
    {
        /// <summary>
        /// The Level List.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }



}
