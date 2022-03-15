// <copyright file="BesSchedular.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Xml.Serialization;

    /// <summary>
    /// EntityState.
    /// </summary>
    [XmlRoot(ElementName = "entity")]
    public class EntityStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityStatus"/> class.
        /// </summary>
        public EntityStatus()
        {
            this.State = string.Empty;
        }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "state")]
        public string State { get; set; }
    }
}
