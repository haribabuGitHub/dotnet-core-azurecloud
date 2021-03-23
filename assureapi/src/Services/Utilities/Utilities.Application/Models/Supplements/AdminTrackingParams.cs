// <copyright file="AdminTrackingParams.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    /// <summary>
    /// AdminTrackingParams.
    /// </summary>
    public class AdminTrackingParams
    {
        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets AllowSoftDelete.
        /// </summary>
        public bool AllowSoftDelete { get; set; }
    }
}
