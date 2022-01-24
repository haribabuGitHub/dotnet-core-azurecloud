// <copyright file="BillingSchedular.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// BillingSchedular.
    /// </summary>
    public class BillingSchedular : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BillingSchedular"/> class.
        /// </summary>
        public BillingSchedular()
        {
            this.BillingOptionList = new List<ListDataBindModel>();
            this.BillingOption = string.Empty;
        }

        /// <summary>
        /// Gets or sets the billing option list.
        /// </summary>
        /// <value>
        /// The billing option list.
        /// </value>
        public List<ListDataBindModel> BillingOptionList { get; set; }

        /// <summary>
        /// Gets or sets the billing option.
        /// </summary>
        /// <value>
        /// The billing option.
        /// </value>
        public string BillingOption { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }
    }
}
