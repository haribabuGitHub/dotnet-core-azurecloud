// <copyright file="FroiPreparerDetails.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Newtonsoft.Json;
    using System.Xml.Serialization;

    /// <summary>
    /// Preparer Details.
    /// </summary>
    [XmlRoot(ElementName = "FROIPreparer")]
    public class FroiPreparerDetails
    {
        /// <summary>
        /// Gets or sets name.
        /// </summary>
        [XmlElement(ElementName = "preparerName")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        [XmlElement(ElementName = "preparerTitle")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets Phone.
        /// </summary>
        [XmlElement(ElementName = "preparerPhone")]
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets Remember.
        /// </summary>
        [XmlElement(ElementName = "rememberInfo")]
        public string Remember { get; set; } = string.Empty;

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }
}