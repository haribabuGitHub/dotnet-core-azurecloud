// <copyright file="UserGroupResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// System Users.
    /// </summary>
    /// <typeparam name="T">T.</typeparam>
    public class SystemUsers<T> : PagingProperties
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public T Embedded { get; set; }
    }
    /// <summary>
    /// System Users.
    /// </summary>
    /// <typeparam name="T">T</typeparam>
    public class SystemUser<T> : UserGroupResponse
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
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationItems Links { get; set; }
    }

    /// <summary>
    /// PagingProperties.
    /// </summary>
    public class PagingProperties : UserGroupResponse
    {
        /// for feature use.
    }
}
