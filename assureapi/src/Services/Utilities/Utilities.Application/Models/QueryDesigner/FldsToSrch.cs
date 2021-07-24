// <copyright file="FldsToSrch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The FldsToSrch class.
    /// </summary>
    [XmlRoot(ElementName = "FldsToSrch")]
    public class FldsToSrch
    {
        /// <summary>
        ///Gets or sets FieldToSearch list.
        /// </summary>
        [XmlElement(ElementName = "FieldToSearch")]
        public List<FieldToSearch> FieldToSearch { get; set; }
    }

}
