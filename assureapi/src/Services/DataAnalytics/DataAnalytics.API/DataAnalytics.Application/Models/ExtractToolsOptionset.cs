// <copyright file="ExtractToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace DataAnalytics.Application.Models
{
    /// <summary>
    /// This is a Class.
    /// </summary>
    public class ExtractToolsOptionset
    {
        /// <summary>
        /// Gets or sets the task manager data.
        /// </summary>
        /// <value>
        /// The task manager data.
        /// </value>
        public string TMData { get; set; }

        /// <summary>
        /// Gets or sets the optionset name.
        /// </summary>
        /// <value>
        /// The optionset name.
        /// </value>
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets the list of optionset fields.
        /// </summary>
        /// <value>
        /// The optioset field.
        /// </value>
        public List<OptionsetField> Fields { get; set; }
    }

    public class OptionsetField
    {
        /// <summary>
        /// Gets or sets field link name.
        /// </summary>
        /// <value>
        /// The field link.
        /// </value>
        public string FieldLink { get; set; }
        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public string Key { get; set; }
        /// <summary>
        /// Gets or sets the opration types.
        /// </summary>
        /// <value>
        /// The opration.
        /// </value>
        public string Operation { get; set; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }
        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public string StartTime { get; set; }
        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public string EndTime { get; set; }
        /// <summary>
        /// Gets or sets the short code.
        /// </summary>
        /// <value>
        /// The short code.
        /// </value>
        public string ShortCode { get; set; }
        /// <summary>
        /// Gets or sets the search input value.
        /// </summary>
        /// <value>
        /// The search input value.
        /// </value>
        public string SearchInputValue { get; set; }
    }
}
