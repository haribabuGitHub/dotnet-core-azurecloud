// <copyright file="ActivityRows.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
	using System.Collections.Generic;

	public class ActivityRows
	{
		public ActivityRows()
		{
			this.Row = new List<Row>();
		}
		public List<Row> Row { get; set; }
	}
}
