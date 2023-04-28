// <copyright file="FollowUpGridList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;

    /// <summary>
    /// FollowUpGridList Class.
    /// </summary>
    public class FollowUpGridList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FollowUpGridList"/> class.
        /// </summary>
        public FollowUpGridList()
        {
            Level = new List<GridLevel>();
        }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public List<GridLevel> Level { get; set; }

    }
}
