// <copyright file="AvailableOshaReports.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Available OSHA Reports Details class.
    /// </summary>
    public class AvailableOshaReports
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AvailableOshaReports"/> class.
        /// </summary>
        public AvailableOshaReports()
        {
            this.Embedded = new OshaAvailableReportList();
            this.Options = new Options();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public OshaAvailableReportList Embedded { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }

}