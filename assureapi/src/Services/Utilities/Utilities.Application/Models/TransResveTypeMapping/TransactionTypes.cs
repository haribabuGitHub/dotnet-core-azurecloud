// <copyright file="TransactionTypes.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransResveTypeMapping
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "TransactionTypes")]
	public class TransactionTypes
	{
		/// <summary>
		/// Gets or sets Option.
		/// </summary>
		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }
	}
}
