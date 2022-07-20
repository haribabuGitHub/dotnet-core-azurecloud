// <copyright file="PolicySystemList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models
{
	using System.Collections.Generic;

	public class PolicySystemList
	{
		/// <summary>
		/// Gets or sets the Policy System Setup List identifier.
		/// </summary>
		/// <value>
		/// The PolicySystemSetupList identifier.
		/// </value>
		public List<PolicySystemModel> PolicySystemSetupList { get; set; }
		
		public int RowStart { get; set; }
		
		public int RowEnd { get; set; }
		
		public int TotalRecords { get; set; }
		
		public int PageSize { get; set; }
		
		public int PageNumber { get; set; }
		
		public int TotalPages { get; set; }

	}
}
