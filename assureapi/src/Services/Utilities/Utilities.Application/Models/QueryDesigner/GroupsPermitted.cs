// <copyright file="GroupsPermitted.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The GroupsPermitted Class.
    /// </summary>
    [XmlRoot(ElementName = "GroupsPermitted")]
    public class GroupsPermitted
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public string Listrow { get; set; }
    }
}
