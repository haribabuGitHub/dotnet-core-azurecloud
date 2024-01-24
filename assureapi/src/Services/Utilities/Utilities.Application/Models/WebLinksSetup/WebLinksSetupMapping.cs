using Newtonsoft.Json;

namespace Utilities.Application.Models
{
    public class WebLinksSetupMapping
    {
        /// <summary>
        /// The exchangeratesetup list.
        /// </summary>
        [JsonProperty("_embedded")]
        public WebLinksSetupList Embedded { get; set; }

    }
}