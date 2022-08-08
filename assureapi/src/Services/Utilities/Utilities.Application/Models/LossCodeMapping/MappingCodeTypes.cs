// <copyright file="MappedCodeTypes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Xml.Serialization;

	/// <summary>
	/// Loss code mapping data,i.e, coverages, policy claim lob, policy system loss codes.
	/// </summary>
	[XmlRoot(ElementName = "CodeTypes")]
	public class MappingCodeTypes
	{

		[XmlElement(ElementName = "option")]
		public List<PolicyOptions> Option { get; set; }
	}
}
