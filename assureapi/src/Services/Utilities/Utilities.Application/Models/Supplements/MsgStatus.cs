// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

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
