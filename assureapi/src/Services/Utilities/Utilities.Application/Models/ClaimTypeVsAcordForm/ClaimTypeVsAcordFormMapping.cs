// <copyright file="ClaimTypeVsAcordFormMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using Claims.Models;
	using Newtonsoft.Json;
	using System.Collections.Generic;
	using Utilities.Application.Models.Common;

	/// <summary>
	/// ClaimTypeVsAcordFormMapping Class.
	/// </summary>
	/// <seealso cref="Utilities.Application.Models.ViewModel" />
	public class ClaimTypeVsAcordFormMapping : ViewModel
    {
        public ClaimTypeVsAcordFormMapping()
        {
			this.Embedded = new ClaimTypeVsAcordFormList();
			this.Links = new NavigationLinks();
		}

        /// <summary>
        /// Gets or sets the acord form.
        /// </summary>
        /// <value>
        /// The acord form.
        /// </value>
        public List<ComboItems> AcordForm { get; set; }

		/// <summary>
		/// Gets or sets Claim Type List.
		/// </summary>
		public List<ComboItems> ClaimType { get; set; }

		/// <summary>
		/// Embedded.
		/// </summary>
		[JsonProperty("_embedded")]
		public ClaimTypeVsAcordFormList Embedded { get; set; }

		/// <summary>
		/// Links.
		/// </summary>
		[JsonProperty("_links")]
		public NavigationLinks Links { get; set; }
	}
}
