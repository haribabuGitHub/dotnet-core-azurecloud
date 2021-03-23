// <copyright file="Self.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    /// <summary>
    /// Get set Self Page URL.
    /// </summary>
    public class Self
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Self"/> class.
        /// </summary>
        public Self()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
