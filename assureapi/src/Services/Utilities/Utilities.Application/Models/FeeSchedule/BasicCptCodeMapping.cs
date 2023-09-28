using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.FeeSchedule
{
    public class BasicCptCodeMapping : ViewModel
    {
        public BasicCptCodeMapping()
        {
            this.Embedded = new BasicCptCodeList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public BasicCptCodeList Embedded { get; set; }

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
