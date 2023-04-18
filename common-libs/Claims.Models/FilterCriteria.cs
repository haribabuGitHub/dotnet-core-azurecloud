// <copyright file="FilterCriteria.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// FilterCriteria Class.
    /// </summary>
    public class FilterCriteria
    {
        /// <summary>
        /// FilterCriteria Class Constructor
        /// </summary>
        public FilterCriteria()
        {
            SearchFields = new List<OptionsetField>();
            DisplayFields = new List<OptionsetDisplayField>();
            AdditionalSettings = new List<AdditionalSettings>();
            DiarySettings = new List<DiarySettings>();
        }

        /// <summary>
        /// Gets or sets the OptionsetField Model class
        /// </summary>
        public List<OptionsetField> SearchFields { get; set; }

        /// <summary>
        /// Gets or sets the DisplayFields Model class
        /// </summary>
        public List<OptionsetDisplayField> DisplayFields { get; set; }

        /// <summary>
        /// Gets or sets the AdditionalSettings List
        /// </summary>
        public List<AdditionalSettings> AdditionalSettings { get; set; }

        /// <summary>
        /// Gets or sets the DiarySettings List
        /// </summary>
        public List<DiarySettings> DiarySettings { get; set; }
    }
}
