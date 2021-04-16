// <copyright file="ScheduleDate.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    /// <summary>
    /// Schedule Date Model Class
    /// </summary>
    public class ScheduleDate
    {
        /// <summary>
        /// Gets or sets schedule ID.
        /// </summary>
        public int ScheduleId { get; set; } = -1;

        /// <summary>
        /// Gets or sets schedule Date.
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets description.
        /// </summary>
        public string Description { get; set; }
    }
}
