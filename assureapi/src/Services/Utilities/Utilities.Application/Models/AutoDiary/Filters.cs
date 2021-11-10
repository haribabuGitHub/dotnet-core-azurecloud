// <copyright file="Filters.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Filters Class.
    /// </summary>
    [XmlRoot(ElementName = "Filters")]
    public class Filters
    {
        /// <summary>
        /// Gets or sets Available Filters.
        /// </summary>
        [XmlElement(ElementName = "AvlFilters")]
        public AvlFilters AvlFilters { get; set; }

        /// <summary>
        /// Gets or sets Selected Filters.
        /// </summary>
        [XmlElement(ElementName = "SelectedFilters")]
        public SelectedFilters SelectedFilters { get; set; }
    }



}
