// <copyright file="DisabilityLossTypes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "LossTypes")]
    public class DisabilityLossTypes
    {
        [XmlElement(ElementName = "option")]
        public List<DisabilityLossTypeCode> Option { get; set; }
    }
}
