// <copyright file="Listhead.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Xml.Serialization;

	/// <summary>
	/// Listhead class.
	/// </summary>
	[XmlRoot(ElementName = "listhead")]
	public class Listhead
	{
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlElement(ElementName = "RowId")]
		public string RowId { get; set; }

        /// <summary>
        /// Gets or sets the adjuster eid.
        /// </summary>
        /// <value>
        /// The adjuster eid.
        /// </value>
        [XmlElement(ElementName = "AdjusterEID")]
		public string AdjusterEID { get; set; }

        /// <summary>
        /// Gets or sets the claim types.
        /// </summary>
        /// <value>
        /// The claim types.
        /// </value>
        [XmlElement(ElementName = "ClaimTypes")]
		public string ClaimTypes { get; set; }

        /// <summary>
        /// Gets or sets the lo bs.
        /// </summary>
        /// <value>
        /// The lo bs.
        /// </value>
        [XmlElement(ElementName = "LOBs")]
		public string LOBs { get; set; }

        /// <summary>
        /// Gets or sets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        [XmlElement(ElementName = "Departments")]
		public string Departments { get; set; }

        /// <summary>
        /// Gets or sets the jurisdictions.
        /// </summary>
        /// <value>
        /// The jurisdictions.
        /// </value>
        [XmlElement(ElementName = "Jurisdictions")]
		public string Jurisdictions { get; set; }

        /// <summary>
        /// Gets or sets the force work items.
        /// </summary>
        /// <value>
        /// The force work items.
        /// </value>
        [XmlElement(ElementName = "ForceWorkItems")]
		public ForceWorkItems ForceWorkItems { get; set; }

        /// <summary>
        /// Gets or sets the claim counter.
        /// </summary>
        /// <value>
        /// The claim counter.
        /// </value>
        [XmlElement(ElementName = "ClaimCounter")]
		public ClaimCounter ClaimCounter { get; set; }

        /// <summary>
        /// Gets or sets the skip work items.
        /// </summary>
        /// <value>
        /// The skip work items.
        /// </value>
        [XmlElement(ElementName = "SkipWorkItems")]
		public SkipWorkItems SkipWorkItems { get; set; }

        /// <summary>
        /// Gets or sets the currently available.
        /// </summary>
        /// <value>
        /// The currently available.
        /// </value>
        [XmlElement(ElementName = "CurrentlyAvailable")]
		public string CurrentlyAvailable { get; set; }
	}

}
