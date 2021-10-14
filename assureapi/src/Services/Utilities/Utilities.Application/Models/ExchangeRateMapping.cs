// <copyright file="ExchangeRateMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// The ExchangeRate Mapping Class.
    /// </summary>
    public class ExchangeRateMapping
    {
        /// <summary>
        /// The exchangeratesetup list.
        /// </summary>
        [JsonProperty("_embedded")]
        public ExchangeRateSetupList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

    }


}
