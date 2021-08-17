// <copyright file="Listhead.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimTypeChange
{
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "listhead")]
    public class Listhead
    {

        [XmlElement(ElementName = "Lob")]
        public Lob Lob { get; set; }

        [XmlElement(ElementName = "CurClaimType")]
        public CurClaimType CurClaimType { get; set; }

        [XmlElement(ElementName = "NewClaimType")]
        public NewClaimType NewClaimType { get; set; }

        [XmlElement(ElementName = "TrigType")]
        public TrigType TrigType { get; set; }

        [XmlElement(ElementName = "IncSchChecks")]
        public IncSchChecks IncSchChecks { get; set; }

        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }
    }
}