// <copyright file="BesSchedular.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// BES Schedular.
    /// </summary>
    public class BesSchedular : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BesSchedular"/> class.
        /// </summary>
        public BesSchedular()
        {
            this.TaskManager = new TaskManagers();
            this.AdminLogin = string.Empty;
            this.AdminPassword = string.Empty;
            this.FirstTimeExecuteAfterUpgrade = default;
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

        /// <summary>
        /// Gets or sets the FirstTimeExecuteAfterUpgrade.
        /// </summary>
        /// <value>
        /// The FirstTimeExecuteAfterUpgrade.
        /// </value>
        public bool FirstTimeExecuteAfterUpgrade { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or sets the CronType.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public string CronType { get; set; }
    }
}
