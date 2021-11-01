// <copyright file="ClaimTypeVsAcordFormSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// ClaimTypeVsAcordFormSetup class.
	/// </summary>
	[XmlRoot(ElementName = "ClaimTypeVsAcordFormSetup")]
	public class ClaimTypeVsAcordFormSetup
	{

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
