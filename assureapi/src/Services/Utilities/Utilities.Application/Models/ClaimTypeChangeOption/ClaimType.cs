// <copyright file="ClaimType.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimTypeChange
{
    using System.Xml.Serialization;

    public class ClaimType
    {
        [XmlElement(ElementName = "RowId")]
        public int RowId { get; set; }

        [XmlElement(ElementName = "Lob")]
        public string Lob { get; set; }

        [XmlElement(ElementName = "LobId")]
        public int LobId { get; set; }

        [XmlElement(ElementName = "CurClaimType")]
        public string CurClaimType { get; set; }

        [XmlElement(ElementName = "CurClaimTypeId")]
        public int CurClaimTypeId { get; set; }

        [XmlElement(ElementName = "NewClaimType")]
        public string NewClaimType { get; set; }

        [XmlElement(ElementName = "NewClaimTypeId")]
        public int NewClaimTypeId { get; set; }

        [XmlElement(ElementName = "TrigType")]
        public string TrigType { get; set; }

        [XmlElement(ElementName = "TrigTypeId")]
        public int TrigTypeId { get; set; }

        [XmlElement(ElementName = "IncSchChecks")]
        public string IncSchChecks { get; set; }

        [XmlElement(ElementName = "IncSchChecksId")]
        public int IncSchChecksId { get; set; }
    }
}