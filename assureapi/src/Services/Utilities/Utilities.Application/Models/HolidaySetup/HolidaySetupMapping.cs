// <copyright file="HolidaySetupMapping.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.HolidaySetup
{

    public class HolidaySetupMapping : ViewModel
    {

        public HolidaySetupMapping()
        {
            this.Embedded = new HolidaySetupList();
            this.Links = new NavigationLinks();
        }
        // <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public HolidaySetupList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options object.
        /// </summary>
        [JsonProperty("_options")]
        public new Options Options { get; set; } = new Options();


    }
}