// <copyright file="TrackedColumn.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Column")]
	public class TrackedColumn
	{
		[XmlAttribute(AttributeName = "Id")]
		public string Id { get; set; }

		[XmlAttribute(AttributeName = "Name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "PrimaryKey")]
		public string PrimaryKey { get; set; }

		[XmlAttribute(AttributeName = "Track_FLAG")]
		public string Track_Flag { get; set; }

		[XmlAttribute(AttributeName = "RequiredForReport_FLAG")]
		public string RequiredForReport_Flag { get; set; }
	}
}
