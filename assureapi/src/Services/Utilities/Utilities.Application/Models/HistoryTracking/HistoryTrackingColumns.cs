// <copyright file="HistoryTrackingColumns.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Xml.Serialization;

	public class HistoryTrackingColumns
	{
		[XmlAttribute(AttributeName = "Id")]
		public string Id { get; set; }

		[XmlAttribute(AttributeName = "Name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "PrimaryKey")]
		public string PrimaryKey { get; set; }

		[XmlAttribute(AttributeName = "Track_FLAG")]
		public bool Track_Flag { get; set; }

		[XmlAttribute(AttributeName = "Track_FLAG")]
		public bool OldTrack_Flag { get; set; }

		[XmlAttribute(AttributeName = "RequiredForReport_FLAG")]
		public bool RequiredForReport_Flag { get; set; }
	}
}
