// <copyright file="NonAvailPlan.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// NonAvailPlan class.
	/// </summary>
	[XmlRoot(ElementName = "NonAvailPlan")]
	public class NonAvailPlan
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="NonAvailPlan"/> class.
        /// </summary>
        public NonAvailPlan()
        {
			Listhead = new ListheadAdjuster();
			Listrow = new List<ListrowNonAvailPlan>();
		}

        /// <summary>
        /// Gets or sets the listhead.
        /// </summary>
        /// <value>
        /// The listhead.
        /// </value>
        [XmlElement(ElementName = "listhead")]
		public ListheadAdjuster Listhead { get; set; }

        /// <summary>
        /// Gets or sets the listrow.
        /// </summary>
        /// <value>
        /// The listrow.
        /// </value>
        [XmlElement(ElementName = "listrow")]
		public List<ListrowNonAvailPlan> Listrow { get; set; }
	}
}
