// <copyright file="ResourcesList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// ResourcesList model class.
    /// </summary>
    public class ResourcesList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResourcesList"/> class.
        /// </summary>
        public ResourcesList()
        {
            this.PageResources = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the page resources.
        /// </summary>
        /// <value>
        /// The page resources.
        /// </value>
        public Dictionary<string, string> PageResources { get; set; }
    }
}
