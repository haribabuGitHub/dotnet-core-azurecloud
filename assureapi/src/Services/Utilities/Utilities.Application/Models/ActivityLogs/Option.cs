// <copyright file="Option.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ActivityLogs
{
	using System.Xml.Serialization;

	[System.Serializable]
	[XmlRoot(ElementName = "option")]
	public class Option
	{
		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}
