// <copyright file="AuthUsers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.MaintenanceMode
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The AuthUsers Class
    /// </summary>
    [XmlRoot(ElementName = "AuthUsers")]
    public class AuthUsers
    {
        /// <summary>
        /// Get or set IDS.
        /// </summary>
        [XmlElement(ElementName = "IDS")]
        public List<Ids> IDS { get; set; }
    }
}
