// <copyright file="NavigationItems.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using Claims.Models;

    /// <summary>
    /// NavigationItems.
    /// </summary>
    public class NavigationItems : NavigationLinks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationItems"/> class.
        /// </summary>
        public NavigationItems()
        {
            this.Users = new Users();
        }

        /// <summary>
        /// Gets or sets Users.
        /// </summary>
        public Users Users { get; set; }

        /// <summary>
        /// ShouldSerializeUsers.
        /// </summary>
        /// <returns>bool.</returns>
        public bool ShouldSerializeUsers()
        {
            return !string.IsNullOrEmpty(this.Users.Href);
        }
    }

    /// <summary>
    /// Users.
    /// </summary>
    public class Users
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
