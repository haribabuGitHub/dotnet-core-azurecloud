// <copyright file="MappedLossCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// List of mapped loss codes.
    /// </summary>
    [XmlRoot(ElementName = "MappedCodes")]
    public class MappedLossCodes
    {
        public MappedLossCodes()
        {
            this.Row = new List<MappedLossCode>();
        }

        [XmlElement(ElementName = "MappedCodes")]
        public List<MappedLossCode> Row { get; set; }

    }
}
