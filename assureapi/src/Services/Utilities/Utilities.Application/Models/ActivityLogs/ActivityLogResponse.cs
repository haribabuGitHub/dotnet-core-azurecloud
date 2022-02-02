// <copyright file="ActivityLogResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ActivityLogs
{
    using Newtonsoft.Json;
    using Claims.Models;
    using System.Collections.Generic;

    public class ActivityLogResponse : ViewModel
    {
        public ActivityLogResponse()
        {
            this.Embedded = new ActivityRows();
            this.Links = new NavigationLinks();
        }

        /// <summary>Gets or sets the embedded.</summary>
        /// <value>The embedded.</value>
        [JsonProperty("_embedded")]
        public ActivityRows Embedded { get; set; }

        /// <summary>Gets or sets the links.</summary>
        /// <value>The links.</value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        [JsonProperty("operations")]
        public List<Operation> Operations { get; set; }

        [JsonProperty("accesstypes")]
        public List<Accesstype> Accesstype { get; set; }

        [JsonProperty("userlogins")]
        public List<Userlogin> UserLogin { get; set; }
    }
}
