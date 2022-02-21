// <copyright file="WorkersCompTransMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.WorkersCompTrans
{
    using Claims.Models;
    using Newtonsoft.Json;
    public class WorkersCompTransMapping: ViewModel
    {
        /// <summary>
        /// The WorkLossRestrictionsMapping List.
        /// </summary>
        [JsonProperty("_embedded")]
        public WorkersCompTransList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
