// <copyright file="Template.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Global360
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Template Class.
    /// </summary>
    public class Template
    {
        /// <summary>
        /// Gets or sets Template title.
        /// </summary>
        public string ParentName { get; set; }

        /// <summary>
        /// Gets or sets Template title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Template link.
        /// </summary>
         [JsonProperty("_options")]
        public Claims.Models.Options Options { get; set; }

        /// <summary>
        /// Gets or sets assure claims unique identifier.
        /// </summary>
        public int TemplateId { get; set; }

        /// <summary>
        /// Gets or sets Global 360 unique identifier.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or Sets Request of Evidence link.
        /// </summary>
        public string RFE { get; set; }

        /// <summary>
        /// Gets or sets mapping.
        /// </summary>
        public List<TemplateMapping> Mapping { get; set; }
    }
}
