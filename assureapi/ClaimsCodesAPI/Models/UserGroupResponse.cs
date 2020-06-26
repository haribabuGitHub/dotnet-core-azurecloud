using LookUpAPI.Models;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ClaimsCodesAPI.Models
{
    public class SystemUsers<T> : UserGroupResponse
    {
        /// <summary>
        /// The _embedded
        /// </summary>

        [JsonPropertyName("_embedded")]
        public T Embedded { get; set; }

    }

    public class ListUsers
    {
        public List<UserList> Users { get; set; }
    }
    public class GroupsList
    {
        public List<Group> Groups { get; set; }
    }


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
        /// 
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
        /// The _links
        /// </summary>
        [JsonPropertyName("_links")]
        public PageNavigationLinks Links { get; set; }

    }

}
