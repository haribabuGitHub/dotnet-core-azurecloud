// <copyright file="OshaAvailableReportList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    public class OshaAvailableReportList
	{
		/// <summary>
		/// Gets or sets the Available Report List identifier.
		/// </summary>
		/// <value>
		/// The AvailableReportList identifier.
		/// </value>
		public List<OshaAvailableReport> AvailableReportList { get; set; }

		/// <summary>
		/// Gets or sets the OSHATaskTypeID identifier.
		/// </summary>
		/// <value>
		/// The OSHATaskTypeID identifier.
		/// </value>
		public string OSHATaskTypeID { get; set; }
	}
}
