// <copyright file="GridState.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// GridState model class.
    /// </summary>
    public class GridState
    {
        /// <summary>
        /// Gets or sets the columns.
        /// </summary>
        /// <value>
        /// The columns.
        /// </value>
        public List<GridColumn> Columns { get; set; }
    }
}
