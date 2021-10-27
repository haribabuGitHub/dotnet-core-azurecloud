namespace Utilities.Application.Models.Global360
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class Global360Steps
    {
        /// <summary>
        /// Gets or Sets the Title.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets the Title.
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or Sets the FieldName.
        /// </summary>
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or Sets Evidence.
        /// </summary>
        [JsonProperty("_embedded")]
        public Global360StepsEmbedded StepEmbedded { get; set; }

    }

    public class Global360StepsEmbedded
    {
        /// <summary>
        /// Gets or Sets Evidence.
        /// </summary>
        [JsonProperty("evidence")]
        public List<Global360StepsEvidence> Evidence { get; set; }
    }
    public class StepEvidenceLink
    {
        /// <summary>
        /// Gets or Sets self link.
        /// </summary>
        public Self Self { get; set; }

    }
    public class Global360StepsEvidence
    {
        /// <summary>
        /// Gets or Sets the value.
        /// </summary>
        [JsonProperty("_links")]
        public StepEvidenceLink Link { get; set; }

        /// <summary>
        /// Gets or Sets the value.
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or Sets the Values.
        /// </summary>
        [JsonProperty("values")]
        public dynamic Values { get; set; }
    }
}
