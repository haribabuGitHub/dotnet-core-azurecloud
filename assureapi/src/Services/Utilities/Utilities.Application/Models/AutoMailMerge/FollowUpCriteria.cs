// <copyright file="FollowUpCriteria.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// FollowUpCriteria struct.
    /// </summary>
    public struct FollowUpCriteria
    {
        public FollowUpCriteria()
        {
            Name = string.Empty;
            FollowUpXDays = 0;
            Id = 0;
        }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets FollowUpXDays.
        /// </summary>
        public int FollowUpXDays { get; set; }

        /// <summary>
        /// Gets or sets id.
        /// </summary>
        public int Id { get; set; }
    }
}
