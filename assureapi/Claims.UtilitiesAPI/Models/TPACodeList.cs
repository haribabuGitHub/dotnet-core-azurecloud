// <copyright file="TPACodeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// ScheduleDate List.
    /// </summary>
    public class TPACodeList
    {
        /// <summary>
        /// Gets or sets a value Financial Key List.
        /// </summary>
        /// <value>
        ///   The Schedule Dates List value.
        /// </value>
        public List<TPACodeMapping> TPACodeMappings { get; set; }
    }
}