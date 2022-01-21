// <copyright file="WCRecalcUtility.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// WCRecalcUtility model class.
    /// </summary>
    public class WCRecalcUtility
    {
        private List<ListDataBindModel> data = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="WCRecalcUtility"/> class.
        /// </summary>
        public WCRecalcUtility()
        {
            this.EventDateFilter = string.Empty;
            this.ToDateFilter = string.Empty;
            this.LimitByEventDtList = new List<ListDataBindModel>();
            this.rdblLimitByToDtList = new List<ListDataBindModel>();
            this.LimitByEventDt = string.Empty;
            this.rdblLimitByToDt = string.Empty;
            this.WorkWeekProcessWithNoReturnDate = false;
            this.RestrictionProcessWithNoReturnDate = false;
            this.JurisdictionProcess = false;
            this.JurisdictionProcessWithNoReturnDate = false;
        }

        // :todo
        public List<ListDataBindModel> LimitByEventDtList
        {
            get
            {
                return this.data;
            }
            set => this.data = ModelHelper.ListData();
        }

        public List<ListDataBindModel> rdblLimitByToDtList
        {
            get
            {
                return this.data;
            }
            set => this.data = ModelHelper.ListData();
        }

        /// <summary>
        /// Gets or sets the limit by event dt.
        /// </summary>
        /// <value>
        /// The limit by event dt.
        /// </value>
        public string LimitByEventDt { get; set; }


        /// <summary>
        /// Gets or sets the event date filter.
        /// </summary>
        /// <value>
        /// The event date filter.
        /// </value>
        public string EventDateFilter { get; set; }


        /// <summary>
        /// Converts to datefilter.
        /// </summary>
        /// <value>
        /// To date filter.
        /// </value>
        public string ToDateFilter { get; set; }

        /// <summary>
        /// Gets or sets the RDBL limit by to dt.
        /// </summary>
        /// <value>
        /// The RDBL limit by to dt.
        /// </value>
        public string rdblLimitByToDt { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [work week process with no return date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [work week process with no return date]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkWeekProcessWithNoReturnDate { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [restriction process with no return date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [restriction process with no return date]; otherwise, <c>false</c>.
        /// </value>
        public bool RestrictionProcessWithNoReturnDate { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [jurisdiction process].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [jurisdiction process]; otherwise, <c>false</c>.
        /// </value>
        public bool JurisdictionProcess { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [jurisdiction process with no return date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [jurisdiction process with no return date]; otherwise, <c>false</c>.
        /// </value>
        public bool JurisdictionProcessWithNoReturnDate { get; set; }
    }
}
