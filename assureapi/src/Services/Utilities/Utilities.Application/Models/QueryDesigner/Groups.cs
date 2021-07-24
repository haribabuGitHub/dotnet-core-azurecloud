// <copyright file="Groups.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Groups Class.
    /// </summary>
    [XmlRoot(ElementName = "Groups")]
    public class Groups
    {

        /// <summary>
        /// Gets or sets listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public Listrow Listrow { get; set; }
    }
}
