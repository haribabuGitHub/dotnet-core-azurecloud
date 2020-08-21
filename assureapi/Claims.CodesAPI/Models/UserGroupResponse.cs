// <copyright file="UserGroupResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// System Users.
    /// </summary>
    /// <typeparam name="T">T</typeparam>
    public class SystemUsers<T> : UserGroupResponse
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>

        [JsonProperty("_embedded")]
        public T Embedded { get; set; }
    }

    /// <summary>
    /// List Users.
    /// </summary>
    public class ListUsers
    {
        /// <summary>
        /// Gets or sets Users.
        /// </summary>
        public List<UserList> Users { get; set; }
    }

    /// <summary>
    /// GroupsList.
    /// </summary>
    public class GroupsList
    {
        /// <summary>
        /// Gets or sets Groups.
        /// </summary>
        public List<Group> Groups { get; set; }
    }

    /// <summary>
    /// User Group Response.
    /// </summary>
    public class UserGroupResponse
    {
        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets Total.
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the Current Page Number.
        /// </summary>
        public int CurrentPageNumber { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public PageNavigationLinks Links { get; set; }
    }
}
