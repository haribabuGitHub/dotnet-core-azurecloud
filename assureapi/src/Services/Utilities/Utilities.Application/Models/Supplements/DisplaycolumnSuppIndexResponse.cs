// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// DisplaycolumnSuppIndexResponse.
    /// </summary>
    public class DisplaycolumnSuppIndexResponse
    {
        /// <summary>
        /// Gets or sets Control.
        /// </summary>
        public List<ControlSuppIndexResponse> Control { get; set; }
    }


}
