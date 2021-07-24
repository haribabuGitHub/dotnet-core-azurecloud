// <copyright file="Users.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Users
    /// </summary>
    [XmlRoot(ElementName = "Users")]
    public class Users
    {
        /// <summary>
        /// Gets or sets listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public Listrow Listrow { get; set; }
    }
}
