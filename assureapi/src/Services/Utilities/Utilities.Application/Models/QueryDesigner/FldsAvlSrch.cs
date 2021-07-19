// <copyright file=FldsAvlSrch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The Fields avaiable to Search.
    /// </summary>
    [XmlRoot(ElementName = "FldsAvlSrch")]
    public class FldsAvlSrch
    {

        /// <summary>
        /// Gets or sets Display Category List.
        /// </summary>
        [XmlElement(ElementName = "DisplayCategory")]
        public List<DisplayCategory> DisplayCategory { get; set; }
    }
}
