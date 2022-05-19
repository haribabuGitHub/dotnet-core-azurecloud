// <copyright file="ExtractToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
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
        /// FilterCriteria
        /// </summary>
        public List<FilterCriteria> filterCriteria { get; set; }
    }
    
    
}
