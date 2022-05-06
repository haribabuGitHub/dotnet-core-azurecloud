// <copyright file="FinancialHistoryProcessing.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// Financial History Processing.
    /// </summary>
    public class FinancialHistoryProcessing : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FinancialHistoryProcessing"/> class.
        /// </summary>
        public FinancialHistoryProcessing()
        {
            this.TaskManager = new TaskManagers();
            this.ZeroBasedFinHist = default;
            this.ReCreateFinHist = default;
            this.ZeroBasedFinHistOptionValue = string.Empty;
            this.ZeroBasedFinHistOptionsList = new List<TaskType>();
        }

        /// <summary>
        /// Gets or sets the Zero Based Fin Hist OptionsList.
        /// </summary>
        /// <value>
        /// The Zero Based Fin Hist OptionsList.
        /// </value>
        public List<TaskType> ZeroBasedFinHistOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the ZeroBasedFinHist.
        /// </summary>
        /// <value>
        /// The ZeroBasedFinHist.
        /// </value>
        public bool ZeroBasedFinHist { get; set; }

        /// <summary>
        /// Gets or sets the ZeroBasedFinHistOptionValue.
        /// </summary>
        /// <value>
        /// The ZeroBasedFinHistOptionValue.
        /// </value>
        public string ZeroBasedFinHistOptionValue { get; set; }

        /// <summary>
        /// Gets or sets the ReCreateFinHist.
        /// </summary>
        /// <value>
        /// The ReCreateFinHist.
        /// </value>
        public bool ReCreateFinHist { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets the HalLinks.
        /// </summary>
        /// <value>
        /// The HalLinks.
        /// </value>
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
