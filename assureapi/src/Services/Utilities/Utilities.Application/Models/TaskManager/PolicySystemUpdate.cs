// <copyright file="PolicySystemUpdate.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// PolicySystemUpdate.
    /// </summary>
    public class PolicySystemUpdate
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PolicySystemUpdate"/> class.
        /// </summary>
        public PolicySystemUpdate()
        {
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
            this.PolicySystemList = new List<ListDataBindModel>();
            this.PolicySystemId = string.Empty;
            this.dtActivity = string.Empty;
        }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets the policy system list.
        /// </summary>
        /// <value>
        /// The policy system list.
        /// </value>
        public List<ListDataBindModel> PolicySystemList { get; set; }

        /// <summary>
        /// Gets or sets the policy system identifier.
        /// </summary>
        /// <value>
        /// The policy system identifier.
        /// </value>
        public string PolicySystemId { get; set; }

        /// <summary>
        /// Gets or sets the dt activity.
        /// </summary>
        /// <value>
        /// The dt activity.
        /// </value>
        public string dtActivity { get; set; }
    }
}
