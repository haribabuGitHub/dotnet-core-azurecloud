// <copyright company="CSC" file="GridPreferences.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Grid configurations.
    /// </summary>
    public class GridPreferences
    {
        /// <summary>
        /// Gets or sets the data list
        /// </summary>
        public List<Dictionary<string, object>> List { get; set; }

        /// <summary>
        /// Gets or sets the Additional Parameters
        /// </summary>
       // public dynamic AdditionalParams { get; set; }
    }
}