// <copyright file="Options.cs" company="Options">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// Options.
    /// </summary>
    public class Options
    {
        /// <summary>
        /// Gets or sets links.
        /// </summary>
        public List<Link> Links { get; set; } = new List<Link>();
    }
}