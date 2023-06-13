// <copyright file="ExtractToolModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace DataAnalytics.Application.Models
{
    using Claims.ExtractTool.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// ExtractToolModel Class.
    /// </summary>
    public class ExtractToolModel
    {
        /// <summary>
        /// Gets or sets the ClientId.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the Module.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Module { get; set; }

        /// <summary>
        /// Gets or sets the SubModule.
        /// </summary>        
        public string Submodule { get; set; }

        /// <summary>
        /// Gets or sets the Token.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the Optionset for Extract Tool.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public Dictionary<string, ExtractOptionSetCollection> OptionSet { get; set; }
    }
}
