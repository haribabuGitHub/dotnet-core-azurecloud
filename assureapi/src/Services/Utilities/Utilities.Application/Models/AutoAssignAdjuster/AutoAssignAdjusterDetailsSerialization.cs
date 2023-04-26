// <copyright file="AutoAssignAdjusterDetailsSerialization.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// AutoAssignAdjusterDetailsSerialization class.
	/// </summary>
	[XmlRoot(ElementName = "AdjusterScreens")]
	public class AutoAssignAdjusterDetailsSerialization
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoAssignAdjusterDetailsSerialization"/> class.
        /// </summary>
        public AutoAssignAdjusterDetailsSerialization()
        {
			Control = new List<Control>();
        }

        /// <summary>
        /// Gets or sets the non avail plan.
        /// </summary>
        /// <value>
        /// The non avail plan.
        /// </value>
        [XmlElement(ElementName = "NonAvailPlan")]
		public NonAvailPlan NonAvailPlan { get; set; }

        /// <summary>
        /// Gets or sets the control.
        /// </summary>
        /// <value>
        /// The control.
        /// </value>
        [XmlElement(ElementName = "control")]
		public List<Control> Control { get; set; }
	}
}
