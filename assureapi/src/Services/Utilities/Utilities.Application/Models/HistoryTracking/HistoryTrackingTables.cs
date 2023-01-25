// <copyright file="HistoryTrackingTables.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "Table")]
	public class HistoryTrackingTables
	{
		[XmlAttribute(AttributeName = "Id")]
		public string Id { get; set; }

		[XmlAttribute(AttributeName = "Name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "Track_FLAG")]
		public string Track_Flag { get; set; }

		[XmlAttribute(AttributeName = "Track_FLAG")]
		public bool OldTrack_Flag { get; set; }

		[XmlAttribute(AttributeName = "RequiredForReport_FLAG")]
		public bool RequiredForReport_Flag { get; set; }

		public List<HistoryTrackingColumns> Children { get; set; }
        public bool Checked { get; set; }
    }
}
