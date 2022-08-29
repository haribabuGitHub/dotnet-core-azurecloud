// <copyright file="ReserveList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Xml.Serialization;
	using System.Collections.Generic;


	[XmlRoot(ElementName = "ReserveList")]
	public class ReserveList
	{
		[XmlElement(ElementName = "Reserve")]
		public List<MappedReserve> Reserves { get; set; }
	}
}
