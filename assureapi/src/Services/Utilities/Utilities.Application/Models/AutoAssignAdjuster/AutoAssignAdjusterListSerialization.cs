// <copyright file="AdjusterScreensListSerialization.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// 
    /// </summary>
    [XmlRoot(ElementName = "AdjusterScreensList")]
	public class AdjusterScreensListSerialization
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AdjusterScreensListSerialization"/> class.
        /// </summary>
        public AdjusterScreensListSerialization()
        {
			Listrow = new List<AutoAssignAdjuster>();
        }

        /// <summary>
        /// Gets or sets the listhead.
        /// </summary>
        /// <value>
        /// The listhead.
        /// </value>
        [XmlElement(ElementName = "listhead")]
		public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets the listrow.
        /// </summary>
        /// <value>
        /// The listrow.
        /// </value>
        [XmlElement(ElementName = "listrow")]
		public List<AutoAssignAdjuster> Listrow { get; set; }
	}




}
