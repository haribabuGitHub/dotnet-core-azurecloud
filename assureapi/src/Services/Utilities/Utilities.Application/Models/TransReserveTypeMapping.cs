// <copyright file="ReserveTransSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
	using System.Xml.Serialization;
	using Utilities.Application.Models.TransResveTypeMapping;

	[XmlRoot(ElementName = "ReserveTransSetup")]
	public class ReserveTransSetup
	{
		/// <summary>
		/// Gets or sets TransactionTypes.
		/// </summary>		
		[XmlElement(ElementName = "TransactionTypes")]
		public TransactionTypes TransactionTypes { get; set; }

		/// <summary>
		/// Gets or sets ReserveTypes.
		/// </summary>
		[XmlElement(ElementName = "ReserveTypes")]
		public ReserveTypes ReserveTypes { get; set; }

		/// <summary>
		/// Gets or sets Mapping.
		/// </summary>
		[XmlElement(ElementName = "Mapping")]
		public Mapping Mapping { get; set; }
	}
}