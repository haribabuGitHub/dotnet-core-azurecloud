// <copyright file="MeetingResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Global360
{
    using Newtonsoft.Json;

    /// <summary>
    /// MeetingResponse.
    /// </summary>
    public class MeetingResponse
    {
        /// <summary>
        /// Gets or sets assure claims refernce id.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets brand value.
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Gets or sets links.
        /// </summary>
        [JsonProperty("_links")]
        public MeetingResponseLinks Links { get; set; }
    }

    /// <summary>
    /// MeetingResponseLinks.
    /// </summary>
    public class MeetingResponseLinks
    {
        /// <summary>
        /// Gets or Sets self link.
        /// </summary>
        public Self Self { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public RequestForEvidence RequestForEvidence { get; set; }
    }

    /// <summary>
    /// RequestForEvidence.
    /// </summary>
    public class Links
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
