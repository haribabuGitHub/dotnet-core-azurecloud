// <copyright file="Mapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransResveTypeMapping
{
	using System.Xml.Serialization;
	using System.Collections.Generic;

	[XmlRoot(ElementName = "Mapping")]
	public class Mapping
	{
		/// <summary>
		/// Gets or sets Option
		/// </summary>
		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }
	}
}
