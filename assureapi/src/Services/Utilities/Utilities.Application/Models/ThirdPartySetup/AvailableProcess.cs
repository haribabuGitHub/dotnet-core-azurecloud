// <copyright file="AvailableProcess.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ThirdPartySetup
{
    using System.Xml.Serialization;

    /// <summary>
    /// AvailableProcess.
    /// </summary>
    [XmlRoot(ElementName = "AvailableProcess")]
    public class AvailableProcess
    {
        /// <summary>
        /// Gets or sets SystemName.
        /// </summary>
        [XmlElement(ElementName = "SystemName")]
        public SystemName SystemName { get; set; }
    }
}