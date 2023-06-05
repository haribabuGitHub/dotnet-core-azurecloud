// <copyright file="ExtractToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Models
{
    using System.Collections.Generic;
    /// <summary>
    ///  Contains the Extract Tools Optionset
    /// </summary>
    public class ExtractToolsOptionset
    {
        /// <summary>
        /// ExtractToolsOptionset 
        /// </summary>
        public ExtractToolsOptionset()
        {
            filterCriteria = new List<FilterCriteria>();
        }

        /// <summary>
        /// Identifier
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// FilterCriteria
        /// </summary>
        public List<FilterCriteria> filterCriteria { get; set; }

        /// <summary>
        /// DiarySettings
        /// </summary>
        public DiarySettings DiarySettings { get; set; }

        /// <summary>
        /// IgnoreSearchExecution
        /// </summary>
        public bool IgnoreSearchExecution { get; set; } = false;

    }

    public class ExtractToolOptionSetCollection
    {
        public ExtractToolOptionSetCollection() {
            OptionSetArray = new List<ExtractToolsOptionset>();
        }
        /// <summary>
        /// OptionSetArray
        /// </summary>
        public List<ExtractToolsOptionset> OptionSetArray { get; set; }
    }
}
