// <copyright file="Adjuster.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimLetterSetup
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "Adjuster")]
	public class Adjuster
	{

		[XmlElement(ElementName = "control")]
		public List<Control> Control { get; set; }
	}
}