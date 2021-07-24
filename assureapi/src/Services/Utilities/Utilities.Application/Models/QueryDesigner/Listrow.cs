// <copyright file="Listrow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The listrow Class.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
    public class Listrow
    {
        /// <summary>
        /// Gets or sets Rowtext List.
        /// </summary>
        [XmlElement(ElementName = "rowtext")]
        public List<Rowtext> Rowtext { get; set; }
    }

}
