// <copyright file="ReserveBalance.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Reserve Balance.
    /// </summary>
    public class ReserveBalance : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BesSchedular"/> class.
        /// </summary>
        public ReserveBalance()
        {
            this.TaskManager = new TaskManagers();
            this.CorrectReserveHistory = default;
            this.ToDate = string.Empty;
            this.FromDate = string.Empty;
            this.ResbalOption = string.Empty;
            this.ResbalClaimNumber = string.Empty;
            this.ReserveBalanceOptionsList = new List<TaskType>();
        }

        /// <summary>
        /// Gets or sets the Reserve Balance OptionsList.
        /// </summary>
        /// <value>
        /// The Reserve Balance OptionsList.
        /// </value>
        public List<TaskType> ReserveBalanceOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the admin login.
        /// </summary>
        /// <value>
        /// The admin login.
        /// </value>
        public bool CorrectReserveHistory { get; set; }

        /// <summary>
        /// Gets or sets the ToDate.
        /// </summary>
        /// <value>
        /// The ToDate.
        /// </value>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets the ResbalOption.
        /// </summary>
        /// <value>
        /// The ResbalOption.
        /// </value>
        public string ResbalOption { get; set; }

        /// <summary>
        /// Gets or sets the ResbalClaimNumber.
        /// </summary>
        /// <value>
        /// The ResbalClaimNumber.
        /// </value>
        public string ResbalClaimNumber { get; set; }

        /// <summary>
        /// Gets or sets the FromDate.
        /// </summary>
        /// <value>
        /// The FromDate.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }
    }
}
