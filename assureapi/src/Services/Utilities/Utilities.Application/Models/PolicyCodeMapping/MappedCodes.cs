// <copyright file="MappedCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Xml.Serialization;

    /// <summary>
    /// MappedCodes class.
    /// </summary>
    [XmlRoot(ElementName = "MappedCodes")]
    public class MappedCodes
    {
        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        [XmlAttribute(AttributeName = "Key")]
        public int Key { get; set; }

        /// <summary>
        /// Gets or sets the claim cd.
        /// </summary>
        /// <value>
        /// The claim cd.
        /// </value>
        [XmlAttribute(AttributeName = "ClaimCd")]
        public string ClaimCd { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlAttribute(AttributeName = "RowId")]
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the pol system code.
        /// </summary>
        /// <value>
        /// The pol system code.
        /// </value>
        [XmlAttribute(AttributeName = "PolSysCode")]
        public string PolSysCode { get; set; }

        /// <summary>
        /// Gets or sets the rm code.
        /// </summary>
        /// <value>
        /// The rm code.
        /// </value>
        [XmlAttribute(AttributeName = "RMCode")]
        public string RMCode { get; set; }


        /// <summary>
        /// Gets or sets the Claim Types.
        /// </summary>
        /// <value>
        /// The Claim Types.
        /// </value>
        public string ClaimTypes { get; set; }

        /// <summary>
        /// Gets or sets the Code Type
        /// </summary>
        /// <value>
        /// The Code Type.
        /// </value>
        public string CodeType { get; set; }

        /// <summary>
        /// Gets or sets the Policy System
        /// </summary>
        /// <value>
        /// The Policy System
        /// </value>
        public string PolicySystem { get; set; }

        /// <summary>
        /// Gets or sets the Assure Claims Codes
        /// </summary>
        /// <value>
        /// The Assure Claims Codes
        /// </value>
        public string AssureClaimsCodes { get; set; }

        /// <summary>
        /// Gets or sets the Policy System Interface Codes.
        /// </summary>
        /// <value>
        /// The  Policy System Interface Codes.
        /// </value>
        public string PolicySystemInterfaceCodes { get; set; }
    }
}