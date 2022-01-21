// <copyright company="CSC" file="ReserveBuckets.cs">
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
    /// Contains the Reserve Buckets.
    /// </summary>
    public class ReserveBuckets
    {
        /// <summary>
        /// Gets or sets the Bucket.
        /// </summary>
        public string Bucket { get; set; }

        /// <summary>
        /// Gets or sets the Bucket Mapped flag.
        /// </summary>
        public bool IsBucketMapped { get; set; }

        /// <summary>
        /// Gets or sets the Reserve Type.
        /// </summary>
        public LOBModel ReserveType { get; set; }
    }
}