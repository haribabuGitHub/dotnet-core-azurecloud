// <copyright file="Search.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
    using System;
    using System.Xml.Serialization;

	[Serializable]
	[XmlRoot(ElementName = "search")]
	public class Search
	{
		[XmlAttribute(AttributeName = "TotalRows")]
		public int TotalRows { get; set; }

		[XmlAttribute(AttributeName = "PageSize")]
		public int PageSize { get; set; }

		[XmlAttribute(AttributeName = "PageNumber")]
		public int PageNumber { get; set; }

		[XmlAttribute(AttributeName = "TotalPages")]
		public int TotalPages { get; set; }
	}
}
