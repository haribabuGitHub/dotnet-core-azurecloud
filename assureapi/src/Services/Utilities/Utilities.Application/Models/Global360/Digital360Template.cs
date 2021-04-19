namespace Utilities.Application.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public class Digital360Template
    {
        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the ExternalId.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or Sets the href.
        /// </summary>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets the Schema.
        /// </summary>
        public dynamic Schema { get; set; }
    }

    public class Digital360Templates
    {
        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Templates.
        /// </summary>
        [JsonProperty("links")]
        public List<Digital360Template> Templates { get; set; }
    }
}
