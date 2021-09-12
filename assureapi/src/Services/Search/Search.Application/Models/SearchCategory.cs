// <copyright file="SearchCategory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using Claims.Models;

    /// <summary>
    /// Serach Category Model.
    /// </summary>
    public class SearchCategory
    {
        /// <summary>
        /// Gets or sets search category id.
        /// </summary>
        public int CatId { get; set; }

        /// <summary>
        /// Gets or sets search category name.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets search category description.
        /// </summary>
        public string CategoryDescription { get; set; }

        /// <summary>
        /// Gets or sets search category options.
        /// </summary>
        public Options Options { get; set; }
    }
}
