// <copyright file="AutoAssignAdjuster.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Xml.Serialization;

	/// <summary>
	/// AutoAssignAdjuster class.
	/// </summary>
	[XmlRoot(ElementName = "listrow")]
	public class AutoAssignAdjuster
	{
        public AutoAssignAdjuster()
        {
            HighlightRow = false;
            HightlightProp = "highlightRow";
            HightlightCompProp = true;
        }
        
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
		public string ForceWorkItems { get; set; }

        /// <summary>
        /// Gets or sets the claim counter.
        /// </summary>
        /// <value>
        /// The claim counter.
        /// </value>
        [XmlElement(ElementName = "ClaimCounter")]
		public string ClaimCounter { get; set; }

        /// <summary>
        /// Gets or sets the skip work items.
        /// </summary>
        /// <value>
        /// The skip work items.
        /// </value>
        [XmlElement(ElementName = "SkipWorkItems")]
		public string SkipWorkItems { get; set; }

        /// <summary>
        /// Gets or sets the currently available.
        /// </summary>
        /// <value>
        /// The currently available.
        /// </value>
        [XmlElement(ElementName = "CurrentlyAvailable")]
		public string CurrentlyAvailable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [highlight row].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [highlight row]; otherwise, <c>false</c>.
        /// </value>
        public bool HighlightRow { get; set; }

        /// <summary>
        /// Gets or sets the hightlight property.
        /// </summary>
        /// <value>
        /// The hightlight property.
        /// </value>
        public string HightlightProp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [hightlight comp property].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [hightlight comp property]; otherwise, <c>false</c>.
        /// </value>
        public bool HightlightCompProp { get; set; }
    }

}
