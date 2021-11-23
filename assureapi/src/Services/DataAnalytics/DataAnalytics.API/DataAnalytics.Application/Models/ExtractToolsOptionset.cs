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
        public List<AdditionalSetting> additionalSetting { get; set; }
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
        public bool visible { get; set; }
    }

    public class AdditionalSetting
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
