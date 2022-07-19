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
            Params = new LossMapDataSearchParams();
            CvgCodeTypes = new List<ComboItems>();
            PolicyLob = new List<ComboItems>();
            PolicyIntSystems = new List<ComboItems>();
            PolsysLossTypCodes = new List<ComboItems>();
            ClaimlosscodeList = new List<ComboItems>();
            CvgCodeTypes.Add(new ComboItems { Label = string.Empty, Value = "-1" });
        }

        [XmlElement(ElementName = "CodeTypes")]
        public MappingCodeTypes CodeTypes { get; set; }
        [XmlElement(ElementName = "UsePI")]
        public bool UsePolicyInterface { get; set; }
        [XmlElement(ElementName = "InternalCarrierPolicyType")]
        public int InternalCarrierPolicyType { get; set; }
        public string FnolReserve { get; set; }
        public LossMapDataSearchParams Params { get; set; }               
        public List<ComboItems> CvgCodeTypes { get; set; }
        public List<ComboItems> PolicyLob { get; set; }       
        public List<ComboItems> PolicyIntSystems { get; set; }
        public List<ComboItems> PolsysLossTypCodes { get; set; }
        public List<ComboItems> ClaimlosscodeList { get; set; }
        public string Policysystem { get; set; }
        public string Policylob { get; set; }
        public string Coveragetype { get; set; } = "-1";
        public string Polsyslossode { get; set; } = "-1";
        public string Claimlosscode { get; set; } = "-1";
    }
}
