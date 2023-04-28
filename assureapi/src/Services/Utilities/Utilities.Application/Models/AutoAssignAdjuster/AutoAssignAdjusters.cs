// <copyright file="AutoAssignAdjusters.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
    using System.Collections.Generic;

    /// <summary>
    /// AutoAssignAdjusters class.
    /// </summary>
    public class AutoAssignAdjusters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoAssignAdjusters"/> class.
        /// </summary>
        public AutoAssignAdjusters()
        {
            AutoAssignAdjuster = new List<AutoAssignAdjuster>();
        }

        /// <summary>
        /// Gets or sets the automatic assign adjuster.
        /// </summary>
        /// <value>
        /// The automatic assign adjuster.
        /// </value>
        public List<AutoAssignAdjuster> AutoAssignAdjuster { get; set; }
    }
}
