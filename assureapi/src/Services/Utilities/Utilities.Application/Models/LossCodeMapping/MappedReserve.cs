// <copyright file="MappedReserve.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "Reserve")]
	public class MappedReserve
	{
		[XmlAttribute(AttributeName = "LossReserveID")]
		public string LossReserveID { get; set; }
		[XmlAttribute(AttributeName = "CovgLossLOBID")]
		public string CovgLossLOBID { get; set; }
		[XmlAttribute(AttributeName = "ReserveType")]
		public string ReserveType { get; set; }
		[XmlAttribute(AttributeName = "ReserveAmount")]
		public string ReserveAmount { get; set; }
	}
}
