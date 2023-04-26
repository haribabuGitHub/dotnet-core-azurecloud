// <copyright file="AutoAssignAdjusterList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
    using Claims.Models;
    using Newtonsoft.Json;
    public class AutoAssignAdjusterList
    {
        public AutoAssignAdjusterList()
        {
            Embedded = new AutoAssignAdjusters();
            Links = new NavigationLinks();
        }
        
        /// <summary>
        /// Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public AutoAssignAdjusters Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
