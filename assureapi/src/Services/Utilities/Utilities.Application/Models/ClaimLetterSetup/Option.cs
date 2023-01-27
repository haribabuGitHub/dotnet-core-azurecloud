// <copyright file="Option.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimLetterSetup
{
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "option")]
	public class Option
	{

		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}