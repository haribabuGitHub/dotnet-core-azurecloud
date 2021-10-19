// <copyright file="TransReserveMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransResveTypeMapping
{
	using System.Xml.Serialization;

	public class TransReserveMapping
	{
		/// <summary>
		/// Gets or sets MapRowId.
		/// </summary>
		[XmlElement(ElementName = "MapRowId")]
		public int MapRowId { get; set; }

		/// <summary>
		/// Gets or sets TransCodeId.
		/// </summary>
		[XmlElement(ElementName = "TransCodeId")]
		public int TransCodeId { get; set; }

		/// <summary>
		/// Gets or sets TransType.
		/// </summary>
		[XmlElement(ElementName = "TransType")]
		public string TransType { get; set; }

		/// <summary>
		/// Gets or sets ReserveCodeid.
		/// </summary>
		[XmlElement(ElementName = "ReserveCodeid")]
		public int ReserveCodeid { get; set; }

		/// <summary>
		/// Gets or sets ReserveType.
		/// </summary>
		[XmlElement(ElementName = "ReserveType")]
		public string ReserveType { get; set; }
	}
}
