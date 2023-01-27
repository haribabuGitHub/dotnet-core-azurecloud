// <copyright file="Control.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimLetterSetup
{
	using System.Collections.Generic;
	using System.Xml.Serialization;


	[XmlRoot(ElementName = "control")]
	public class Control
	{

		[XmlAttribute(AttributeName = "title")]
		public string Title { get; set; }

		[XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }

		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }

		[XmlText]
		public string Text { get; set; }

		[XmlAttribute(AttributeName = "codeid")]
		public string Codeid { get; set; }

		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }
	}
}