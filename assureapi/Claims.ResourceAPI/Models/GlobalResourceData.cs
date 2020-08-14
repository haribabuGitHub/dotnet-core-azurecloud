// <copyright file="GlobalResourceData.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// GlobalResourceData model class.
    /// </summary>
    public class GlobalResourceData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalResourceData"/> class.
        /// </summary>
        public GlobalResourceData()
        {
            this.GlobalResources = new GlobalResources();
        }

        /// <summary>
        /// Gets or sets the global resources.
        /// </summary>
        /// <value>
        /// The global resources.
        /// </value>
        public GlobalResources GlobalResources { get; set; }
    }
}
