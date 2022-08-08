// <copyright file="PolicyClaimTypeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Xml.Serialization;

    /// <summary>
    /// PolicyClaimTypeList class.
    /// </summary>
    [XmlRoot(ElementName = "PolicyCodeMapping")]
    public class PolicyClaimTypeList
    {
        /// <summary>
        /// Gets or sets the rm claim types.
        /// </summary>
        /// <value>
        /// The rm claim types.
        /// </value>
        [XmlElement(ElementName = "RMClaimTypes")]
        public RMClaimTypes RMClaimTypes { get; set; }
    }
}