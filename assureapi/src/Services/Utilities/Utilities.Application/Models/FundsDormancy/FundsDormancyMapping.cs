// <copyright file="FundsDormancyMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.FundsDormancy
{

    using Newtonsoft.Json;

    /// <summary>
    /// The FundsDormancy Mapping Class.
    /// </summary>
    public class FundsDormancyMapping
    {

        /// <summary>
        /// The FundsDormancy list.
        /// </summary>
        [JsonProperty("_embedded")]
        public FundsDormancyList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public Claims.Models.NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}