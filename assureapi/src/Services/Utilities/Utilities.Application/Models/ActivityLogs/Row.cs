// <copyright file="Row.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
	using System;
	using System.Xml.Serialization;

	[Serializable]
	[XmlRoot(ElementName = "row")]
	public class Row
	{
		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "operation")]
		public string Operation { get; set; }

		[XmlAttribute(AttributeName = "login")]
		public string Login { get; set; }

		[XmlAttribute(AttributeName = "accesstype")]
		public string Accesstype { get; set; }

		[XmlAttribute(AttributeName = "date")]
		public string Date { get; set; }

		[XmlAttribute(AttributeName = "time")]
		public string Time { get; set; }
	}
}
