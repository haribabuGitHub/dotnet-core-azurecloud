using Newtonsoft.Json;
using System.Collections.Generic;

namespace Utilities.Application.Models.Global360
{
    public class Global360RequestForEvidence
    {
        /// <summary>
        /// Gets or Sets the DefinitionId.
        /// </summary>
        [JsonProperty("templateId")]
        public string TemplateId { get; set; }
    }

    public class Global360RequestForEvidenceResponse : Global360RequestForEvidence
    {
        /// <summary>
        /// Gets or Sets the Steps.
        /// </summary>
        [JsonProperty("steps")]
        public List<Global360Steps> Steps { get; set; }
    }
}
