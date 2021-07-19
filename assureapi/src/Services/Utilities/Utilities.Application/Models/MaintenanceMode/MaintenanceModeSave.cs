// <copyright file="MaintenanceModeSave.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.MaintenanceMode
{
    using Claims.Models;
    using System.Collections.Generic;    
   
    public class MaintenanceModeSave
    {
        /// <summary>
        /// Get or set AuthUsers
        /// </summary>
        public List<AuthUsers> AuthUsers { get; set; }
        /// <summary>
        /// Get or set MaintenanceModeSetting
        /// </summary>
        public string MaintenanceModeSetting { get; set; }
        /// <summary>
        /// Get or set TaskManagerSetting.
        /// </summary>
        public string TaskManagerSetting { get; set; }
        /// <summary>
        /// Get or set UnAuthMsg
        /// </summary>
        public string UnAuthMsg { get; set; }
        /// <summary>
        /// Get or set AuthUsersList
        /// </summary>
        public List<UserGroup> AuthUsersList { get; set; }
    }  
}
