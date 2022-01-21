// <copyright file="ElasticSearch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// ElasticSearch model class.
    /// </summary>
    public class ElasticSearch
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElasticSearch"/> class.
        /// </summary>
        public ElasticSearch()
        {
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
            this.ElasticSearchFromDate = string.Empty;
        }

        /// <summary>
        /// Gets or sets the elastic search from date.
        /// </summary>
        /// <value>
        /// The elastic search from date.
        /// </value>
        public string ElasticSearchFromDate { get; set; }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public string AdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string AdminPassword { get; set; }
    }
}
