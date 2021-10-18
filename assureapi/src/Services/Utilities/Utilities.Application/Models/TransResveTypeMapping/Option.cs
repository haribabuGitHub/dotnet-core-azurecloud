// <copyright file="Option.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransResveTypeMapping
{
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "option")]
	public class Option
	{
		/// <summary>
		/// Value.
		/// </summary>
		[XmlAttribute(AttributeName = "value")]
		public int Value { get; set; }

		[XmlText]
		public string Text { get; set; }

		[XmlElement(ElementName = "MapRowId")]
		public int MapRowId { get; set; }

		[XmlElement(ElementName = "TransCodeId")]
		public int TransCodeId { get; set; }

		[XmlElement(ElementName = "TransType")]
		public string TransType { get; set; }

		[XmlElement(ElementName = "ReserveCodeid")]
		public int ReserveCodeid { get; set; }

		[XmlElement(ElementName = "ReserveType")]
		public string ReserveType { get; set; }
	}
}
