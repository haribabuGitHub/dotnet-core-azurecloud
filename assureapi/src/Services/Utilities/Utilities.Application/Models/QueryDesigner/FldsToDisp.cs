// <copyright file="FldsToDisp.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// FldsToDisp Class.
    /// </summary>
    [XmlRoot(ElementName = "FldsToDisp")]
    public class FldsToDisp
    {
        /// <summary>
        /// Gets or sets FieldToDisplay list.
        /// </summary>
        [XmlElement(ElementName = "FieldToDisplay")]
        public List<FieldToDisplay> FieldToDisplay { get; set; }
    }

}
