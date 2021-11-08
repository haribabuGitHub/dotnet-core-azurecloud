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
        /// Gets or sets the optionset Id.
        /// </summary>
        /// <value>
        /// The OptionSet Id.
        /// </value>
        public int OptionSetID { get; set; }

        /// <summary>
        /// Gets or sets the optionset name.
        /// </summary>
        /// <value>
        /// The optionset name.
        /// </value>
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets the list of optionset fields.
        /// </summary>
        /// <value>
        /// The optioset field.
        /// </value>


        public string ModuleName { get; set; }
        /// <summary>
        /// Gets or sets the OptionsetField Module Name
        /// </summary>
        public List<OptionsetField> Fields { get; set; }
    }

}
