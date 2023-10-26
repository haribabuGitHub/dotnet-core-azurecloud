using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.FeeSchedule
{
    public class BrsFactorMapping :ViewModel
    {
        public BrsFactorMapping()
        {
            this.Embedded = new BrsFactorList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public BrsFactorList Embedded { get; set; }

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
