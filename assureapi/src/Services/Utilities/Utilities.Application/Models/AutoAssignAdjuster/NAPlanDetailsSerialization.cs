// <copyright file="NAPlanDetailsSerialization.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// NAPlanDetailsSerialization class.
    /// </summary>
    [XmlRoot(ElementName = "NAPlan")]
	public class NAPlanDetailsSerialization
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="NAPlanDetailsSerialization"/> class.
        /// </summary>
        public NAPlanDetailsSerialization()
        {
            Control = new List<ControlNAPlan>();
        }

        /// <summary>
        /// Gets or sets the control.
        /// </summary>
        /// <value>
        /// The control.
        /// </value>
        [XmlElement(ElementName = "control")]
		public List<ControlNAPlan> Control { get; set; }
	}
}
