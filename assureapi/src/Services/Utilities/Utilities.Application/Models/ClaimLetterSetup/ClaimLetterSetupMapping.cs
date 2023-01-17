// <copyright file="ClaimLetterSetupMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimLetterSetup
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// The ClaimLetterSetupMapping Class.
    /// </summary>
    public class ClaimLetterSetupMapping
    {

        /// <summary>
        /// The ClaimLetterSetup List.
        /// </summary>
        [JsonProperty("_embedded")]
        public ClaimLetterSetupList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
        /// <summary>
        /// Gets or sets the ExcAdjusters.
        /// </summary>
        /// <value>
        /// The ExcAdjusters.
        /// </value>
        public List<ComboItems> ExcAdjusters { get; set; }

        /// <summary>
        /// Gets or sets the IncAdjusters.
        /// </summary>
        /// <value>
        /// The IncAdjusters.
        /// </value>
        public List<ComboItems> IncAdjusters { get; set; }
    }
}