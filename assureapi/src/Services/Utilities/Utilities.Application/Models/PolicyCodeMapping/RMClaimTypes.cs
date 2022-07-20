// <copyright file="RMClaimTypes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// RMClaimTypes.
    /// </summary>
    [XmlRoot(ElementName = "RMClaimTypes")]
    public class RMClaimTypes
    {

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
        public List<ListOption> Option { get; set; }
    }
}