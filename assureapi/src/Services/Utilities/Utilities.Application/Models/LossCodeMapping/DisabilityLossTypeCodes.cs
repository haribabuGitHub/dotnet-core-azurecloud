// <copyright file="DisabilityLossTypeCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "LossCodeMapping")]
    public class DisabilityLossTypeCodes
    {
        [XmlElement(ElementName = "IsWorkersComp")]
        public bool IsWorkersComp { get; set; }

        [XmlElement(ElementName = "LossTypes")]
        public DisabilityLossTypes LossTypes { get; set; }
    }
}
