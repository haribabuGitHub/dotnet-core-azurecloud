// <copyright file="NonAvailPlanList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
    using System.Collections.Generic;

    /// <summary>
    /// NonAvailPlans class.
    /// </summary>
    public class NonAvailPlanList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Models.AutoAssignAdjuster.NonAvailPlanList"/> class.
        /// </summary>
        public NonAvailPlanList()
        {
            NonAvailPlans = new List<ListrowNonAvailPlan>();
        }

        /// <summary>
        /// Gets or sets the non avail plans.
        /// </summary>
        /// <value>
        /// The non avail plans.
        /// </value>
        public List<ListrowNonAvailPlan> NonAvailPlans { get; set; }
    }
}
