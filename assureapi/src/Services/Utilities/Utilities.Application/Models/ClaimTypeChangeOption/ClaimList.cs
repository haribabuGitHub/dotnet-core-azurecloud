// <copyright file="ClaimList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimTypeChange
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "ClaimList")]
    public class ClaimList
    {

        [XmlElement(ElementName = "listhead")]
        public Listhead Listhead { get; set; }

        [XmlElement(ElementName = "listrow")]
        public List<Listrow> Listrow { get; set; }
    }
}