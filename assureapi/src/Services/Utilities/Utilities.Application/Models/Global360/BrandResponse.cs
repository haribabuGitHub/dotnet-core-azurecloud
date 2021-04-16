namespace Utilities.Application.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// BrandResponse.
    /// </summary>
    public class BrandResponse
    {
        /// <summary>
        /// Gets or Sets Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        [JsonProperty("links")]
        public List<Digital360Brand> Links { get; set; }
    }
}
