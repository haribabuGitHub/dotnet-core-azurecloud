// <copyright file="UsersPermitted.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// UsersPermitted Class.
    /// </summary>
    [XmlRoot(ElementName = "UsersPermitted")]
    public class UsersPermitted
    {
        /// <summary>
        /// Gets or sets listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public Listrow Listrow { get; set; }
    }
}
