// <copyright company="CSC" file="ReserveMapping.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Contains the Reserve Mappings.
    /// </summary>
	public class ReserveMapping
    {
        /// <summary>
        /// Gets or sets the Line of Business.
        /// </summary>
        public int LineOfBusiness { get; set; }

        /// <summary>
        /// Gets or sets the Line of Business Description.
        /// </summary>
        public string LineOfBusinessCode { get; set; }

        /// <summary>
        /// Gets or sets the List of Reserve Buckets.
        /// </summary>
        public List<ReserveBuckets> ReserveBucket { get; set; }

        /// <summary>
        /// Gets or sets the Line of Business Reserves.
        /// </summary>
        public List<LOBModel> LOBReserves { get; set; }
    }
}