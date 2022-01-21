// <copyright file="ReserveBalance.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;
    public class ReserveBalance
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReserveBalance"/> class.
        /// </summary>
        public ReserveBalance()
        {
            this.ListReserveBalance = new List<ListDataBindModel>();
            this.ResbalOption = string.Empty;
            this.ResbalClaimNumber = string.Empty;
            this.FromDate = string.Empty;
            this.ToDate = string.Empty;
            this.CorrectReserveHistory = false;
        }

        /// <summary>
        /// Gets or sets the list reserve balance.
        /// </summary>
        /// <value>
        /// The list reserve balance.
        /// </value>
        public List<ListDataBindModel> ListReserveBalance { get; set; }

        /// <summary>
        /// Gets or sets the resbal option.
        /// </summary>
        /// <value>
        /// The resbal option.
        /// </value>
        public string ResbalOption { get; set; }
        // public bool CreateSysDiary { get; set; }

        /// <summary>
        /// Gets or sets the resbal claim number.
        /// </summary>
        /// <value>
        /// The resbal claim number.
        /// </value>
        public string ResbalClaimNumber { get; set; }

        /// <summary>
        /// Gets or sets from date.
        /// </summary>
        /// <value>
        /// From date.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Converts to date.
        /// </summary>
        /// <value>
        /// To date.
        /// </value>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [correct reserve history].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [correct reserve history]; otherwise, <c>false</c>.
        /// </value>
        public bool CorrectReserveHistory { get; set; }
    }
}
