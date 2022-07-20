// <copyright file="PolicySystem.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// PolicySystem class.
    /// </summary>
    public class PolicySystem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PolicySystem"/> class.
        /// </summary>
        public PolicySystem()
        {
            PolicySystemList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the policy system list.
        /// </summary>
        /// <value>
        /// The policy system list.
        /// </value>
        public List<ComboItems> PolicySystemList { get; set; }

        /// <summary>
        /// Gets or sets the default policy system.
        /// </summary>
        /// <value>
        /// The default policy system.
        /// </value>
        public string DefaultPolicySystem { get; set; }
    }
}