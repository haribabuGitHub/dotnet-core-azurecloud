// <copyright file="CodeRelationshipsXMl.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.BRSSettings
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    [XmlRoot(ElementName = "Settings")]
    public class Settings
    {
        [XmlElement(ElementName = "CandidateFields")]
        public CandidateFields CandidateFields { get; set; }
        [XmlElement(ElementName = "KeepOnNextFields")]
        public KeepOnNextFields KeepOnNextFields { get; set; }
        [XmlElement(ElementName = "GenEOBCodeFlag")]
        public bool GenEOBCodeFlag { get; set; }
        [XmlElement(ElementName = "DiscOnSchdFlag")]
        public bool DiscOnSchdFlag { get; set; }
        [XmlElement(ElementName = "DiscOnBillFlag")]
        public bool DiscOnBillFlag { get; set; }
        [XmlElement(ElementName = "Disc2ndSchdFlag")]
        public bool Disc2ndSchdFlag { get; set; }
        [XmlElement(ElementName = "DupSplitsFlag")]
        public bool DupSplitsFlag { get; set; }
        [XmlElement(ElementName = "DupSplitsCriteria")]
        public List<Option> DupSplitsCriteria { get; set; }
        [XmlElement(ElementName = "EOBMiPdf")]
        public bool EOBMiPdf { get; set; }
        public string KeepOnNext { get; set; }
    }
}
