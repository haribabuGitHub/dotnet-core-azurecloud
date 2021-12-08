// <copyright file="ExtractToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace DataAnalytics.Application.Models
{
    /// <summary>
    /// This is a Class.
    /// </summary>
    public class ExtractToolsOptionset
    {
        /// <summary>
        /// Gets or sets the OptionsetField Module Name
        /// </summary>
        public List<OptionsetField> SearchFields { get; set; }

        /// <summary>
        /// Gets or sets the OptionsetField Module Name
        /// </summary>
        public List<OptionsetDisplayField> DisplayFields { get; set; }

    }
    public class OptionsetDisplayField
    {
        public string FieldLink { get; set; }
        public bool Visible { get; set; }
    }
}
