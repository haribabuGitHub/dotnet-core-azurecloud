// <copyright file="WorkLossRestrictionsMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models
{
        /// <summary>
        /// The WorkLossRestrictionsMapping Class.
        /// </summary>
        public class WorkLossRestrictionsMapping
        {
            /// <summary>
            /// The WorkLossRestrictionsMapping List.
            /// </summary>
            [JsonProperty("_embedded")]
            public WorkLossRestrictionsList Embedded { get; set; }

            /// <summary>
            /// The links object.
            /// </summary>
            [JsonProperty("_links")]
            public NavigationLinks Links { get; set; }

            /// <summary>
            /// The options object.
            /// </summary>
            [JsonProperty("_options")]
            public Options Options { get; set; } = new Options();

        }
}
