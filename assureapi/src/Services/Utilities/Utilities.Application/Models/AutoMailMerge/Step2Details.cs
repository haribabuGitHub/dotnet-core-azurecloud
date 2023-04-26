// <copyright file="Step2Details.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;

    /// <summary>
    /// Step2Details lass.
    /// </summary>
    public class Step2Details
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Step2Details"/> class.
        /// </summary>
        public Step2Details()
        {
            AvailableFilters = new List<Level>();
            SelectedFlters = new List<Level>();
        }
        /// <summary>
        /// Gets or sets the available filters.
        /// </summary>
        /// <value>
        /// The available filters.
        /// </value>
        public List<Level> AvailableFilters { get; set; }

        /// <summary>
        /// Gets or sets the selected flters.
        /// </summary>
        /// <value>
        /// The selected flters.
        /// </value>
        public List<Level> SelectedFlters { get; set; }
    }
}
