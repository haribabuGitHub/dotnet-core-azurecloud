// <copyright file="SearchResults.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
	using System;
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[Serializable]
	[XmlRoot(ElementName = "SearchResults")]
	public class SearchResults
	{
		[XmlElement(ElementName = "search")]
		public Search Search { get; set; }

		[XmlElement(ElementName = "row")]
		public List<Row> Row { get; set; }

		[XmlElement(ElementName = "operation")]
		public List<Operation> Operation { get; set; }

		[XmlElement(ElementName = "accesstype")]
		public List<Accesstype> Accesstype { get; set; }

		[XmlElement(ElementName = "userlogin")]
		public List<Userlogin> Userlogin { get; set; }
	}
}
