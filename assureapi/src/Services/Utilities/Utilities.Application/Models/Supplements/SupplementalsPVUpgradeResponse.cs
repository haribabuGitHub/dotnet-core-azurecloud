// <copyright file="SupplementalsPVUpgradeResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Xml.Serialization;

    /// <summary>
    /// SupplementalsPVUpgradeResponse.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class SupplementalsPVUpgradeResponse
    {
        /// <summary>
        /// Gets or sets MsgStatus.
        /// </summary>
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }

        /// <summary>
        /// Gets or sets Document.
        /// </summary>
        [XmlElement(ElementName = "Document")]
        public string Document { get; set; }
    }
}
