// <copyright file="FldsAvlDisp.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The Field available to display class.
    /// </summary>
    [XmlRoot(ElementName = "FldsAvlDisp")]
    public class FldsAvlDisp
    {

        /// <summary>
        /// Gets or sets Display Category List.
        /// </summary>
        [XmlElement(ElementName = "DisplayCategory")]
        public List<DisplayCategory> DisplayCategory { get; set; }
    }
}
