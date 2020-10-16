// <copyright file="GlobalResourceData.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// GlobalResource model class.
    /// </summary>
    public class GlobalResource
    {
        /// <summary>
        /// Gets or sets the global resources.
        /// </summary>
        /// <value>
        /// The global resources.
        /// </value>
        public Dictionary<string, object> GlobalResources { get; set; }
    }
}
