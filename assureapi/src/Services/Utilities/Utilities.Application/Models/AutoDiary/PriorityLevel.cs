// <copyright file="PriorityLevel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The PriorityLevel Class.
    /// </summary>
    [XmlRoot(ElementName = "PriorityLevel")]
    public class PriorityLevel
    {
        /// <summary>
        /// Gets or sets SelectedId.
        /// </summary>
        [XmlAttribute(AttributeName = "selectedid")]
        public int Selectedid { get; set; }
    }



}
