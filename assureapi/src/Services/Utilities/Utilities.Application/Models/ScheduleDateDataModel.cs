// <copyright file="ScheduleDateDataModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// Schedule Date DataModel.
    /// </summary>
    public class ScheduleDateDataModel : ViewModel
    {
        /// <summary>
        /// Gets or sets the Schedule Day List.
        /// </summary>
        /// <value>
        ///   Schedule Day List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/NotifySchedule/ScheduleDate", RowNodeName = "Schedule1")]
        public List<Dictionary<string, object>> ScheduleDays { get; set; }

        /// <summary>
        /// Gets or sets the Schedule Day Id.
        /// </summary>
        /// <value>
        ///   Schedule Day List.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/NotifySchedule/ScheduleDateId", RowNodeName = "Schedule1")]
        public int ScheduleDateId { get; set; }
    }
}
