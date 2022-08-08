// <copyright file="PolicyCodeDetailsMapping.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// PolicyCodeDetailsMapping class.
    /// </summary>
    [XmlRoot(ElementName = "PolicyCodeMapping")]
    public class PolicyCodeDetailsMapping
    {
        /// <summary>
        /// Gets or sets the type of the selected code.
        /// </summary>
        /// <value>
        /// The type of the selected code.
        /// </value>
        [XmlElement(ElementName = "SelectedCodeType")]
        public int SelectedCodeType { get; set; }

        /// <summary>
        /// Gets or sets the policy system type code.
        /// </summary>
        /// <value>
        /// The policy system type code.
        /// </value>
        [XmlElement(ElementName = "PolicySystemTypeCode")]
        public int PolicySystemTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the policy system identifier.
        /// </summary>
        /// <value>
        /// The policy system identifier.
        /// </value>
        [XmlElement(ElementName = "PolicySystemID")]
        public int PolicySystemID { get; set; }

        /// <summary>
        /// Gets or sets the rm codes.
        /// </summary>
        /// <value>
        /// The rm codes.
        /// </value>
        [XmlElement(ElementName = "RMCodes")]
        public RMCodes RMCodes { get; set; }

        /// <summary>
        /// Gets or sets the pol system codes.
        /// </summary>
        /// <value>
        /// The pol system codes.
        /// </value>
        [XmlElement(ElementName = "PolSysCodes")]
        public PolSysCodes PolSysCodes { get; set; }

        /// <summary>
        /// Gets or sets the mapped codes.
        /// </summary>
        /// <value>
        /// The mapped codes.
        /// </value>
        [XmlElement(ElementName = "MappedCodes")]
        public List<MappedCodes> MappedCodes { get; set; }

    }
}