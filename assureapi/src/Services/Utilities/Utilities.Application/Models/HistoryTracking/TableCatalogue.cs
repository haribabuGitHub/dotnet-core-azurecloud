// <copyright file="TableCatalogue.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "Root")]
	public class TableCatalogue
	{
		[XmlElement(ElementName = "Table")]
		public List<TrackingTable> Table { get; set; }
	}
}
