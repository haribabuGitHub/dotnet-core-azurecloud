// <copyright file="FraudAnalyticsScheduler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    public class FraudAnalyticsScheduler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FraudAnalyticsScheduler"/> class.
        /// </summary>
        public FraudAnalyticsScheduler()
        {
            this.Parameters = string.Empty;
            this.Arguments = string.Empty;
            this.AvailableLossComponentsList = new List<ListDataBindModel>();
            this.AvailableCTypeComponentsList = new List<ListDataBindModel>();
            this.RelatedLossComponentsList = new List<ListDataBindModel>();
            this.RelatedCTypeComponentsList = new List<ListDataBindModel>();
            this.RelatedCTypeComponents = string.Empty;
            this.RelatedComponents = string.Empty;
            this.FASFromDate = string.Empty;
            this.FASToDate = string.Empty;
            this.UFromDate = string.Empty;
            this.UToDate = string.Empty;
            this.RMALocation = string.Empty;
        }

        /// <summary>
        /// Gets or sets the parameters.
        /// </summary>
        /// <value>
        /// The parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the LST available loss components.
        /// </summary>
        /// <value>
        /// The LST available loss components.
        /// </value>
        public List<ListDataBindModel> AvailableLossComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the LST available c type components.
        /// </summary>
        /// <value>
        /// The LST available c type components.
        /// </value>
        public List<ListDataBindModel> AvailableCTypeComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the LST related loss components.
        /// </summary>
        /// <value>
        /// The LST related loss components.
        /// </value>
        public List<ListDataBindModel> RelatedLossComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the LST related c type components.
        /// </summary>
        /// <value>
        /// The LST related c type components.
        /// </value>
        public List<ListDataBindModel> RelatedCTypeComponentsList { get; set; }

        /// <summary>
        /// Gets or sets the text related c type components.
        /// </summary>
        /// <value>
        /// The text related c type components.
        /// </value>
        public string RelatedCTypeComponents { get; set; }

        /// <summary>
        /// Gets or sets the text related components.
        /// </summary>
        /// <value>
        /// The text related components.
        /// </value>
        public string RelatedComponents { get; set; }

        /// <summary>
        /// Gets or sets the fas from date.
        /// </summary>
        /// <value>
        /// The fas from date.
        /// </value>
        public string FASFromDate { get; set; }

        /// <summary>
        /// Gets or sets the fas to date.
        /// </summary>
        /// <value>
        /// The fas to date.
        /// </value>
        public string FASToDate { get; set; }

        /// <summary>
        /// Gets or sets the u from date.
        /// </summary>
        /// <value>
        /// The u from date.
        /// </value>
        public string UFromDate { get; set; }

        /// <summary>
        /// Gets or sets the u to date.
        /// </summary>
        /// <value>
        /// The u to date.
        /// </value>
        public string UToDate { get; set; }

        /// <summary>
        /// Gets or sets the rma location.
        /// </summary>
        /// <value>
        /// The rma location.
        /// </value>
        public string RMALocation { get; set; }
    }
}
