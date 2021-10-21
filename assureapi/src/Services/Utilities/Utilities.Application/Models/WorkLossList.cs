// <copyright file="WorkLossList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
	 using System.Collections.Generic;
    /// <summary>
    /// The WorkLossList Class.
    /// </summary>
    public class WorkLossList : ViewModel
    {

        /// <summary>
        /// Gets or sets the LineofBusiness List.
        /// </summary>
        /// <value>
        /// The LineofBusiness List.
        /// </value>
        public List<IDictionary<string, object>> LineofBusinessList { get; set; }

        /// <summary>
        /// Gets or sets the RecordType List.
        /// </summary>
        /// <value>
        /// The RecordType List.
        /// </value>
        public List<IDictionary<string, object>> RecordTypeList { get; set; }
    }
}
