// <copyright file="LossCodeMappingConfigurationData.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;
    using Utilities.Application.Models.Common;

    [XmlRoot(ElementName = "LossCodeMapping")]
    public class LossCodeMappingConfigurationData : ViewModel
    {
        public LossCodeMappingConfigurationData()
        {
            CvgCodeTypes = new List<ComboItems>();
            PolicyLob = new List<ComboItems>();
            PolicyIntSystems = new List<ComboItems>();
            PolSysLossTypCodes = new List<ComboItems>();
            ClaimLossCodeList = new List<ComboItems>();
            CvgCodeTypes.Add(new ComboItems { Label = string.Empty, Value = "-1" });
        }

        [XmlElement(ElementName = "CodeTypes")]
        public MappingCodeTypes CodeTypes { get; set; }
        [XmlElement(ElementName = "UsePI")]
        public bool UsePolicyInterface { get; set; }
        [XmlElement(ElementName = "InternalCarrierPolicyType")]
        public int InternalCarrierPolicyType { get; set; }
        public string FnolReserve { get; set; }            
        public List<ComboItems> CvgCodeTypes { get; set; }
        public List<ComboItems> PolicyLob { get; set; }       
        public List<ComboItems> PolicyIntSystems { get; set; }
        public List<ComboItems> PolSysLossTypCodes { get; set; }
        public List<ComboItems> ClaimLossCodeList { get; set; }
        public string PolicySystem { get; set; }
        public string PolicyClaimLob { get; set; }
        public string CoverageType { get; set; } = "-1";
        public string PolSysLossCode { get; set; } = "-1";
        public string ClaimLossCode { get; set; } = "-1";
    }
}
