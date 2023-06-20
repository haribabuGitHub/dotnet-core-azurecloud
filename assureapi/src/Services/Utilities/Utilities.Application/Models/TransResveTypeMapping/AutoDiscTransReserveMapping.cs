// <copyright file="AutoDiscTransReserveMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransResveTypeMapping
{
	using Claims.Models;
	using Newtonsoft.Json;
	using Utilities.Application.Models.Common;
	using System.Collections.Generic;

	public class AutoDiscTransReserveMapping : ViewModel
	{
		public AutoDiscTransReserveMapping()
		{
			this.Embedded = new AutoDiscTransReserveMappingList();
			TransactionType = new List<ComboItems>();
			ReserveType = new List<ComboItems>();
			this.Links = new NavigationLinks();
		}

		/// <summary>
		/// Gets or sets TransactionType.
		/// </summary>

		public List<ComboItems> TransactionType { get; set; }

		/// <summary>
		/// Gets or sets ReserveType.
		/// </summary>
		public List<ComboItems> ReserveType { get; set; }

		/// <summary>
		/// Embedded.
		/// </summary>
		[JsonProperty("_embedded")]
		public AutoDiscTransReserveMappingList Embedded { get; set; }

		/// <summary>
		/// Links.
		/// </summary>
		[JsonProperty("_links")]
		public NavigationLinks Links { get; set; }
	}
}
