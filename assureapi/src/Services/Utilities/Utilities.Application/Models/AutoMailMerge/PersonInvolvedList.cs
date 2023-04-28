// <copyright file="PersonInvolvedList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
	using Claims.Models;
	using Newtonsoft.Json;

	/// <summary>
	/// PersonInvolvedList Class.
	/// </summary>
	public class PersonInvolvedList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PersonInvolvedList"/> class.
        /// </summary>
        public PersonInvolvedList()
        {
			Embedded = new PersonsInvolved();
        }
		
		[JsonProperty("_embedded")]
		public PersonsInvolved Embedded { get; set; }

		/// <summary>Gets or sets the links.</summary>
		/// <value>The links.</value>
		[JsonProperty("_links")]
		public NavigationLinks Links { get; set; }

	}
}
