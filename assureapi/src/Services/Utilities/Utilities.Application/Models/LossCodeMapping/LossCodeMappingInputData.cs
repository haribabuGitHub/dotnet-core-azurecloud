// <copyright file="LossCodeMappingInputData.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Xml.Serialization;

namespace Utilities.Application.Models
{
    /// <summary>
    /// Loss code mapping data,i.e, coverages, policy claim lob, policy system loss codes.
    /// </summary>
    [XmlRoot(ElementName = "LossCodeMapping")]
    public class LossCodeMappingInput
    {
        [XmlElement(ElementName = "CodeTypes")]
        public MappingCodeTypes CodeTypes { get; set; }

        [XmlElement(ElementName = "UsePI")]
        public string UsePolicyInterface { get; set; }

        [XmlElement(ElementName = "InternalCarrierPolicyType")]
        public int InternalCarrierPolicyType { get; set; }

        [XmlElement(ElementName = "CaptionData")]
        public CaptionData CaptionData { get; set; }
    }
}
