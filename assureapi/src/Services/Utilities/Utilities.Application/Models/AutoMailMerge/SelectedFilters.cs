// <copyright file="SelectedFilters.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SelectedFilters Class.
    /// </summary>
    [XmlRoot(ElementName = "SelectedFilters")]
    public class SelectedFilters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectedFilters"/> class.
        /// </summary>
        public SelectedFilters()
        {
            Level = new List<Level>();
        }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }
}
