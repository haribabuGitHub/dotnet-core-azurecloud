// <copyright file="AutoMailMerge.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// AutoMailMerge.
    /// </summary>
    public class AutoMailMerge
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMerge"/> class.
        /// </summary>
        public AutoMailMerge()
        {
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
        }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }
    }
}
