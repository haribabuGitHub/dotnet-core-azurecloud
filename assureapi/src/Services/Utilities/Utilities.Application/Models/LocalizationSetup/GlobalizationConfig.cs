// <copyright file="GlobalizationConfig.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LocalizationSetup
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>
    /// Global Configuration modal class.
    /// </summary>
    public class GlobalizationConfig : ViewModel
    {
        /// <summary>
        /// Gets or sets the Mask Direction options.
        /// </summary>
        /// <value>
        /// The Mask Direction options.
        /// </value>
        public List<RegionalFormat> RegionalFormatList { get; set; }
    }

    public class GlobalizationMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalizationMapping"/> class.
        /// </summary>
        public GlobalizationMapping()
        {
            this._embedded = new GlobalizationConfig();
            this._links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public GlobalizationConfig _embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks _links { get; set; }
    }

    /// <summary>
    ///  global Format Class.
    /// </summary>
    public class GlobalFormat : ViewModel
    {
        /// <summary>
        /// Gets or sets the ZipCode List.
        /// </summary>
        /// <value>
        /// The ZipCode List.
        /// </value>
        public List<IDictionary<string, object>> ZipCodeList { get; set; }

        /// <summary>
        /// Gets or sets the Phone Format List.
        /// </summary>
        /// <value>
        /// The Phone Format List.
        /// </value>
        public List<IDictionary<string, object>> PhoneFormatList { get; set; }

        /// <summary>
        /// Gets or sets the SSN Format List.
        /// </summary>
        /// <value>
        /// The SSN Format List.
        /// </value>
        public List<IDictionary<string, object>> SSNFormatList { get; set; }

        /// <summary>
        /// Gets or sets the Mask Direction options.
        /// </summary>
        /// <value>
        /// The Mask Direction options.
        /// </value>
        public List<IDictionary<string, object>> MaskDirection { get; set; }
    }
}
