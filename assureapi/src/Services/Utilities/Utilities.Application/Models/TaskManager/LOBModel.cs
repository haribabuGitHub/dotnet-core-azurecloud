// <copyright file="LOBModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Model for holding the LOB List Values.
    /// </summary>
    public class LobModel
    {
        /// <summary>
        /// Gets or sets the Line of Business List.
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// Gets or sets the Short Code for LOB.
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the Code ID for the LOB.
        /// </summary>
        public int Id { get; set; }
    }
}