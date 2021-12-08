// <copyright file="GroupsNotified.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The GroupsNotified Class.
    /// </summary>
    [XmlRoot(ElementName = "GroupsNotified")]
    public class GroupsNotified
    {
        /// <summary>
		/// Gets or sets Level.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }
    }



}
