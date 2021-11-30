// <copyright file="SelectedFilters.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The SelectedFilters Class.
    /// </summary>
    [XmlRoot(ElementName = "SelectedFilters")]
    public class SelectedFilters
    {
        /// <summary>
        /// Gets or sets level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }



}
