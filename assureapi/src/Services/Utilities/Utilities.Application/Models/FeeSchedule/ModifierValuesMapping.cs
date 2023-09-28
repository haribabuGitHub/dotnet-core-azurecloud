using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.FeeSchedule
{
   public class ModifierValuesMapping :ViewModel
    {
        public ModifierValuesMapping()
        {
            this.Embedded = new BrsModifierValuesList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public BrsModifierValuesList Embedded { get; set; }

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
