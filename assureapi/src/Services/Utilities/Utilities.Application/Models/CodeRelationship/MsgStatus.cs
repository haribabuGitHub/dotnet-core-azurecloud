// <copyright file="MsgStatus.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CodeRelationship
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// MsgStatus.
    /// </summary>
    [XmlRoot(ElementName = "MsgStatus")]
    public class MsgStatus
    {
        /// <summary>
        /// Gets or sets MsgStatusCd.
        /// </summary>
        [XmlElement(ElementName = "MsgStatusCd")]
        public string MsgStatusCd { get; set; }
    }
}
