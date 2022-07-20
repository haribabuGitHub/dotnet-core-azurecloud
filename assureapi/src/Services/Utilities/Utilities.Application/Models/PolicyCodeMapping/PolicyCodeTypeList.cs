// <copyright file="PolicyCodeTypeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Xml.Serialization;

    /// <summary>
    /// PolicyCodeTypeList class.
    /// </summary>
    [XmlRoot(ElementName = "PolicyCodeMapping")]
    public class PolicyCodeTypeList
    {

        /// <summary>
        /// Gets or sets the code types.
        /// </summary>
        /// <value>
        /// The code types.
        /// </value>
        [XmlElement(ElementName = "CodeTypes")]
        public CodeTypeList CodeTypes { get; set; }
    }
}