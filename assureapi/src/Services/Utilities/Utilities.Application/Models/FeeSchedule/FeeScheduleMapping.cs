using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.FeeSchedule
{
    public class FeeScheduleMapping :ViewModel
    {
        public FeeScheduleMapping()
        {
            this.Embedded = new FeeScheduleList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public FeeScheduleList Embedded { get; set; }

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
