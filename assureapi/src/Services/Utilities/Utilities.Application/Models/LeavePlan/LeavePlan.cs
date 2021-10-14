// <copyright file="LeavePlan.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.LeavePlan
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;

    [XmlRoot(ElementName = "LeavePlan")]
    public class LeavePlan
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets Label.
        /// </summary>
        public string Label { get; set; }
    }
}
