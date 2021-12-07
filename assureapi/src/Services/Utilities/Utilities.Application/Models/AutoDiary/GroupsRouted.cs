// <copyright file="GroupsRouted.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The GroupsRouted Class.
    /// </summary>
    [XmlRoot(ElementName = "GroupsRouted")]
    public class GroupsRouted
    {
        /// <summary>
		/// Gets or sets Level.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }
    }



}
