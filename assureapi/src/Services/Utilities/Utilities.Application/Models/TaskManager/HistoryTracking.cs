// <copyright file="HistoryTracking.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// HistoryTracking.
    /// </summary>
    public class HistoryTracking
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HistoryTracking"/> class.
        /// </summary>
        public HistoryTracking()
        {
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
        }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public string AdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string AdminPassword { get; set; }
    }
}
