// <copyright file="RMCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// RMCodes.
    /// </summary>
    [XmlRoot(ElementName = "RMCodes")]
    public class RMCodes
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