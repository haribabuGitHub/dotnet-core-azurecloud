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
    /// SupplementalsResponse.
    /// </summary>
    [XmlRoot(ElementName = "ResultMessage")]
    public class SupplementalsResponse
    {
        [XmlElement(ElementName = "MsgStatus")]
        public MsgStatus MsgStatus { get; set; }
        [XmlElement(ElementName = "Document")]
        public Document Document { get; set; }
    }
}
