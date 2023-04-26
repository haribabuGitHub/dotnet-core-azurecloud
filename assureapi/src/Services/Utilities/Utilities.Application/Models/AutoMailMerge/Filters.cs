// <copyright file="Filters.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// Filters lass.
    /// </summary>
    [XmlRoot(ElementName = "Filters")]
    public class Filters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Filters"/> class.
        /// </summary>
        public Filters()
        {
            AvlFilters = new AvlFilters();
            SelectedFilters = new SelectedFilters();
        }

        /// <summary>
        /// Gets or sets the avl filters.
        /// </summary>
        /// <value>
        /// The avl filters.
        /// </value>
        [XmlElement(ElementName = "AvlFilters")]
        public AvlFilters AvlFilters { get; set; }

        /// <summary>
        /// Gets or sets the selected filters.
        /// </summary>
        /// <value>
        /// The selected filters.
        /// </value>
        [XmlElement(ElementName = "SelectedFilters")]
        public SelectedFilters SelectedFilters { get; set; }
    }
}
