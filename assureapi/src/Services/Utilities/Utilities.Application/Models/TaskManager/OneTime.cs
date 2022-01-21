// <copyright file="OneTime.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    ///
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Models.TaskManager" />
    public class OneTime : TaskManagers
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OneTime"/> class.
        /// </summary>
        public OneTime()
        {
            this.Date = string.Empty;
            this.Time = string.Empty;
        }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        /// <value>
        /// The time.
        /// </value>
        public string Time { get; set; }
    }
}
