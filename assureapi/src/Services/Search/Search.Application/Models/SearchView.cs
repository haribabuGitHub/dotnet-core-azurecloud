// <copyright file="SearchView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using Claims.Models;

    /// <summary>
    /// Serach View Model.
    /// </summary>
    public class SearchView
    {
        /// <summary>
        /// Gets or Sets search view id.
        /// </summary>
        public int ViewId { get; set; }

        /// <summary>
        /// Gets or Sets search view name.
        /// </summary>
        public string SearchViewName { get; set; }

        /// <summary>
        /// Gets or Sets search view category id.
        /// </summary>
        public int CatId { get; set; }

        /// <summary>
        /// Gets or Sets search view description.
        /// </summary>
        public string ViewDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or Sets a value indicating wether search is marked as dynamic.
        /// </summary>
        public bool IsDynamicSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or set default view or not.
        /// </summary>
        public bool IsDefaultView { get; set; }

        /// <summary>
        /// Gets or sets search view options.
        /// </summary>
        public Options Options { get; set; }
    }
}
