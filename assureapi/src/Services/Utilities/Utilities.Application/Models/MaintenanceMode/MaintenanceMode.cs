// <copyright file="MaintenanceMode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.MaintenanceMode
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "MaintenanceMode")]
    public class MaintenanceMode
    {
        /// <summary>
        /// Get or set AuthUsers
        /// </summary>
        [XmlElement(ElementName = "AuthUsers")]
        [Newtonsoft.Json.JsonIgnore]
        public List<AuthUsers> AuthUsers { get; set; }

        /// <summary>
        /// Get or set MaintenanceModeSetting
        /// </summary>
        [XmlElement(ElementName = "MaintenanceModeSetting")]
        public bool MaintenanceModeSetting { get; set; }
        /// <summary>
        /// Get or set TaskManagerSetting
        /// </summary>
        [XmlElement(ElementName = "TaskManagerSetting")]
        public bool TaskManagerSetting { get; set; }
        /// <summary>
        /// Get or set UnAuthMsg
        /// </summary>
        [XmlElement(ElementName = "UnAuthMsg")]
        public string UnAuthMsg { get; set; }
        /// <summary>
        /// Get or set AuthUsersList
        /// </summary>
        public List<UserGroup> AuthUsersList { get; set; }

        /// <summary>
        /// The options object.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
