// <copyright file="NavigationLinks.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.UtilitiesAPI.Models
{
    /// <summary>
    /// Page NavigationLinks class.
    /// </summary>
    public class NavigationLinks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationLinks"/> class.
        /// </summary>
        public NavigationLinks()
        {
            this.Self = new Self();
        }

        /// <summary>
        /// Gets or sets the self.
        /// </summary>
        /// <value>
        /// The self.
        /// </value>
        public Self Self { get; set; }
    }
}
