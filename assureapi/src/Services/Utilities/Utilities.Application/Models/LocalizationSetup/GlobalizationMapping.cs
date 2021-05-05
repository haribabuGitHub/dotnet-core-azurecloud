using Claims.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models.LocalizationSetup
{
    public class GlobalizationMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalizationMapping"/> class.
        /// </summary>
        public GlobalizationMapping()
        {
            this.embedded = new GlobalizationConfig();
            this.links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the _embedded.
        /// </summary>
        /// <value>
        /// The _embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public GlobalizationConfig embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks links { get; set; }
    }
}
